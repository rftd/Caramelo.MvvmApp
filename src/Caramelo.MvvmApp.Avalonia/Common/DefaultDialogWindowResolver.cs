using Avalonia.Controls;
using Caramelo.MvvmApp.Dialogs;

namespace Caramelo.MvvmApp.Avalonia.Common;

public class DefaultDialogWindowResolver : IDialogWindowResolver
{
    public Window CreateWindow(Control control, DialogOptions options)
    {
        var hasExplicitSize = options.Width.HasValue || options.Height.HasValue;
        var window = new Window
        {
            Content = new DockPanel
            {
                LastChildFill = true,
                Children = { control }
            },
            SizeToContent = hasExplicitSize ? SizeToContent.Manual : SizeToContent.WidthAndHeight,
            CanResize = options.CanResize
        };

        if (options.Width.HasValue) window.Width = options.Width.Value;
        if (options.Height.HasValue) window.Height = options.Height.Value;
        if (options.MinWidth.HasValue) window.MinWidth = options.MinWidth.Value;
        if (options.MinHeight.HasValue) window.MinHeight = options.MinHeight.Value;

        return window;
    }
}