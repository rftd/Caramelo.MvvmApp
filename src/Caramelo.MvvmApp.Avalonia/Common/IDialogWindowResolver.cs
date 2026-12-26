using Avalonia.Controls;
using Caramelo.MvvmApp.Dialogs;

namespace Caramelo.MvvmApp.Avalonia.Common;

public interface IDialogWindowResolver
{
    Window CreateWindow(Control control, DialogOptions options);
}