using System;
using ActiproSoftware.UI.Avalonia.Controls;
using ActiproSoftware.UI.Avalonia.Themes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace Caramelo.MvvmApp.Avalonia.Demo.Common;

internal static class WindowChromeHelper
{
    public static void ApplyWindowChrome(Window window, WindowTitleBar titleBar)
    {
        if (!OperatingSystem.IsLinux())
            return;

        titleBar.CanConfigureWindowClientArea = false;
        window.WindowDecorations = WindowDecorations.None;
        window[!Window.BorderBrushProperty] = new DynamicResourceExtension(ThemeResourceKind.Container2BorderBrush.ToResourceKey());

        void SyncBorder() => window.BorderThickness = window.WindowState is WindowState.Maximized or WindowState.FullScreen
            ? new Thickness(0)
            : new Thickness(1);

        SyncBorder();
        window.PropertyChanged += (_, e) =>
        {
            if (e.Property == Window.WindowStateProperty)
                SyncBorder();
        };
    }
}
