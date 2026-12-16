using System;
using System.IO;
using System.Text.Json;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using Renci.SshNet;

namespace VaultBridge.Client.Services;

public class CredentialService
{
    private const string CredentialTarget = "VaultBridge.SambaScan";

    private const uint CredentialTypeGeneric = 1;
    private const uint CredentialPersistLocalMachine = 2;

    private const int ErrorNotFound = 1168;

    // Save SSH credentials in Windows Credential Manager.
    public void SaveSshCredential(string username, string password)
    {
        EnsureWindows();

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");

        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be empty.");

        byte[] passwordBytes = Encoding.Unicode.GetBytes(password);

        if (passwordBytes.Length > 2560)
            throw new ArgumentException("Password is too long.");

        IntPtr passwordPointer = Marshal.AllocHGlobal(passwordBytes.Length);

        try
        {
            Marshal.Copy(
                passwordBytes,
                0,
                passwordPointer,
                passwordBytes.Length
            );

            var credential = new NativeCredential
            {
                Type = CredentialTypeGeneric,
                TargetName = CredentialTarget,
                Comment = "VaultBridge SSH credentials",
                CredentialBlobSize = (uint)passwordBytes.Length,
                CredentialBlob = passwordPointer,
                Persist = CredentialPersistLocalMachine,
                AttributeCount = 0,
                Attributes = IntPtr.Zero,
                TargetAlias = null,
                UserName = username
            };

            if (!CredWrite(ref credential, 0))
            {
                throw new Win32Exception(
                    Marshal.GetLastWin32Error(),
                    "Unable to save SSH credentials."
                );
            }
        }
        finally
        {
            Marshal.FreeHGlobal(passwordPointer);
        }
    }

    // Retrieve SSH credentials from Windows Credential Manager.
    public StoredCredential? GetSshCredential()
    {
        EnsureWindows();

        if (!CredRead(
            CredentialTarget,
            CredentialTypeGeneric,
            0,
            out IntPtr credentialPointer))
        {
            int error = Marshal.GetLastWin32Error();

            if (error == ErrorNotFound)
                return null;

            throw new Win32Exception(
                error,
                "Unable to retrieve SSH credentials."
            );
        }

        try
        {
            var credential =
                Marshal.PtrToStructure<NativeCredential>(
                    credentialPointer
                );

            if (credential.CredentialBlob == IntPtr.Zero ||
                credential.CredentialBlobSize == 0)
            {
                throw new Exception(
                    "Stored SSH password is empty."
                );
            }

            if (credential.CredentialBlobSize > 2560)
            {
                throw new Exception("Stored credential exceeds the allowed size.");
            }

            byte[] passwordBytes = new byte[(int)credential.CredentialBlobSize];

            Marshal.Copy(
                credential.CredentialBlob,
                passwordBytes,
                0,
                passwordBytes.Length
            );

            string password =
               Encoding.Unicode.GetString(passwordBytes).TrimEnd('\0');

            return new StoredCredential(
                credential.UserName ?? "",
                password
            );
        }
        finally
        {
            CredFree(credentialPointer);
        }
    }

    // Delete stored SSH credentials.
    public bool DeleteSshCredential()
    {
        EnsureWindows();

        if (CredDelete(
            CredentialTarget,
            CredentialTypeGeneric,
            0))
        {
            return true;
        }

        int error = Marshal.GetLastWin32Error();

        if (error == ErrorNotFound)
            return false;

        throw new Win32Exception(
            error,
            "Unable to delete SSH credentials."
        );
    }

    private static void EnsureWindows()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException(
                "Windows Credential Manager is only available on Windows."
            );
        }
    }

    private readonly string credentialUsername = "appuser";
    private readonly string credentialPassword = "new2day";
    public SftpClient ConnectToSftp()
    {
        string configPath = Path.Combine(
            AppContext.BaseDirectory,
            "appsettings.json"
        );

        if (!File.Exists(configPath))
        {
            throw new FileNotFoundException(
                "SSH configuration file was not found.",
                configPath
            );
        }

        string json = File.ReadAllText(configPath);

        var settings = JsonSerializer.Deserialize<AppSettings>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        );

        var sshConfig = settings?.SambaScan
            ?? throw new InvalidOperationException(
                "SSH server configuration is missing."
            );

        if (string.IsNullOrWhiteSpace(sshConfig.SshHost))
        {
            throw new InvalidOperationException(
                "SSH hostname is not configured."
            );
        }

        var sftp = new SftpClient(
            sshConfig.SshHost,
            sshConfig.SshPort,
            credentialUsername,
            credentialPassword
        );

        sftp.ConnectionInfo.Timeout = TimeSpan.FromSeconds(15);

        try
        {
            sftp.Connect();
            return sftp;
        }
        catch
        {
            sftp.Dispose();
            throw;
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NativeCredential
    {
        public uint Flags;
        public uint Type;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string TargetName;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string? Comment;

        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;

        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string? TargetAlias;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string? UserName;
    }

    [DllImport(
        "Advapi32.dll",
        EntryPoint = "CredWriteW",
        CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern bool CredWrite(
        ref NativeCredential credential,
        uint flags
    );

    [DllImport(
        "Advapi32.dll",
        EntryPoint = "CredReadW",
        CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern bool CredRead(
        string target,
        uint type,
        uint flags,
        out IntPtr credential
    );

    [DllImport(
        "Advapi32.dll",
        EntryPoint = "CredDeleteW",
        CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern bool CredDelete(
        string target,
        uint type,
        uint flags
    );

    [DllImport("Advapi32.dll")]
    private static extern void CredFree(IntPtr buffer);
}

public sealed record StoredCredential(
    string Username,
    string Password
);
