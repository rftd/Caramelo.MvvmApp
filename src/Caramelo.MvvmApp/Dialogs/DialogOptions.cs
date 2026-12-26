using Caramelo.MvvmApp.ViewModel;

namespace Caramelo.MvvmApp.Dialogs;

public class DialogOptions
{
    public IMvvmViewModel? Owner { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool CanMinimize { get; set; }

    public bool CanMaximize { get; set; }

    public bool CanResize { get; set; }

    public double? Width { get; set; }

    public double? Height { get; set; }

    public double? MinWidth { get; set; }

    public double? MinHeight { get; set; }

    public bool AllowCancelOnClose { get; set; }
}