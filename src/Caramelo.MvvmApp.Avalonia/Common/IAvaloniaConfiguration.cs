using Avalonia;

namespace Caramelo.MvvmApp.Avalonia.Common;

internal interface IAvaloniaConfiguration
{
    void Configure(AppBuilder builder);
}