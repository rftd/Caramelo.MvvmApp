using ActiproSoftware.UI.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Caramelo.MvvmApp.Avalonia.Common;
using Caramelo.MvvmApp.Avalonia.Demo.Controls;
using Caramelo.MvvmApp.Dialogs;

namespace Caramelo.MvvmApp.Avalonia.Demo.Common;

public sealed class DialogWindowResolver : IDialogWindowResolver
{
    public Window CreateWindow(Control control, DialogOptions options)
    {
        var caption = new DefaultCaption { Subtitle = "Caramelo.MvvmApp" };
        var titleBar = new WindowTitleBar
        {
            Content = null,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(0),
            LeftContent = caption,
            IsMaximizeButtonAllowed = options.CanMaximize,
            IsMinimizeButtonAllowed = options.CanMinimize,
            IsCloseButtonAllowed = options.AllowCancelOnClose
        };

        DockPanel.SetDock(titleBar, Dock.Top);

        var hasExplicitSize = options.Width.HasValue || options.Height.HasValue;
        var window = new Window
        {
            Content = new DockPanel
            {
                LastChildFill = true,
                Children = { titleBar, control }
            },
            SizeToContent = hasExplicitSize ? SizeToContent.Manual : SizeToContent.WidthAndHeight,
            CanResize = options.CanResize
        };

        if (options.Width.HasValue) window.Width = options.Width.Value;
        if (options.Height.HasValue) window.Height = options.Height.Value;
        if (options.MinWidth.HasValue) window.MinWidth = options.MinWidth.Value;
        if (options.MinHeight.HasValue) window.MinHeight = options.MinHeight.Value;

        WindowChromeHelper.ApplyWindowChrome(window, titleBar);
        caption.Bind(DefaultCaption.TitleProperty, new Binding("Title") { Source = window });
        return window;
    }
}
