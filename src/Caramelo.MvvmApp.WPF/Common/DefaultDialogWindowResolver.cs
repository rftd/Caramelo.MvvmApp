using System.Windows;
using System.Windows.Controls;
using Caramelo.MvvmApp.Dialogs;

namespace Caramelo.MvvmApp.WPF.Common;

public class DefaultDialogWindowResolver : IDialogWindowResolver
{
    public Window CreateWindow(Control dialog, DialogOptions options)
    {
        var hasExplicitSize = options.Width.HasValue || options.Height.HasValue;
        var window = new Window
        {
            Content = new DockPanel
            {
                LastChildFill = true,
                Children = { dialog }
            },
            SizeToContent = hasExplicitSize ? SizeToContent.Manual : SizeToContent.WidthAndHeight,
            ResizeMode = options.CanResize ? ResizeMode.CanResize : ResizeMode.NoResize
        };

        if (options.Width.HasValue) window.Width = options.Width.Value;
        if (options.Height.HasValue) window.Height = options.Height.Value;
        if (options.MinWidth.HasValue) window.MinWidth = options.MinWidth.Value;
        if (options.MinHeight.HasValue) window.MinHeight = options.MinHeight.Value;

        return window;
    }
}