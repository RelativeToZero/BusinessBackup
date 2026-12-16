using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using VaultBridge.Client.ViewModels.Panels;

namespace VaultBridge.Client.Views.Panels;

public partial class ServiceScheduleView : UserControl
{
    public ServiceScheduleView()
    {
        InitializeComponent();

        AttachedToVisualTree += (_, _) =>
        {
            if (DataContext is not ServiceScheduleViewModel vm)
                return;

            if (!vm.FocusFilesRequested)
                return;

            Dispatcher.UIThread.Post(() =>
            {
                ScrollToFiles(vm);
            }, DispatcherPriority.Loaded);
        };
    }

    private void ScrollToFiles(ServiceScheduleViewModel vm)
    {
        var position = AdditionalFilesSection.TranslatePoint(
            new Point(0, 0),
            ScheduleScrollViewer);

        if (position is null)
            return;

        ScheduleScrollViewer.Offset = new Vector(
            ScheduleScrollViewer.Offset.X,
            Math.Max(0, position.Value.Y));

        vm.FocusFilesRequested = false;
    }
}
