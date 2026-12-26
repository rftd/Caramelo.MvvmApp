using Avalonia.Controls;
using Caramelo.MvvmApp.ViewModel;
using ReactiveUI.Reactive;

namespace Caramelo.MvvmApp.Avalonia;

public abstract class MvvmUserControl<TViewModel> : UserControl, IViewFor<TViewModel> 
    where TViewModel : ReactiveObject, IMvvmViewModel
{
    #region Constructors

    protected MvvmUserControl()
    {
        Loaded += (_, _) =>
        {
            if (Design.IsDesignMode) return;
            ViewModel?.ViewAppearing();
            ViewModel?.ViewAppeared();
        };

        Unloaded += (_, _) =>
        {
            if (Design.IsDesignMode) return;
            ViewModel?.ViewDisappearing();
            ViewModel?.ViewDisappeared();
        };
    }

    #endregion Constructors

    #region Properties

    /// <inheritdoc />
    public TViewModel? ViewModel
    {
        get => DataContext as TViewModel;
        set => DataContext = value;
    }

    /// <inheritdoc />
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    #endregion Properties
}