using System.Windows;
using System.Windows.Controls;
using Caramelo.MvvmApp.Dialogs;

namespace Caramelo.MvvmApp.WPF.Common;

public interface IDialogWindowResolver
{
    Window CreateWindow(Control control, DialogOptions options);
}