using Avalonia.Controls;
using Caramelo.MvvmApp.ViewModel;
using ReactiveUI.Reactive;

namespace Caramelo.MvvmApp.Avalonia;

public class MvvmWindow<TViewModel> : Window, IViewFor<TViewModel> 
    where TViewModel : ReactiveObject, IMvvmViewModel
{
    #region Fields

    private bool unloaded;
    private bool allowClose;
    private bool closingInProgress;

    #endregion Fields

    #region Constructors

    public MvvmWindow()
    {
        Loaded += (_, _) =>
        {
            if (Design.IsDesignMode) return;
            ViewModel?.ViewAppearing();
            ViewModel?.ViewAppeared();
        };

        Closing += async (_, e) =>
        {
            if (Design.IsDesignMode || allowClose || e.IsProgrammatic
                || e.CloseReason is WindowCloseReason.ApplicationShutdown or WindowCloseReason.OSShutdown
                || ViewModel is not AppViewModel appViewModel)
                return;

            if (closingInProgress)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = true;
            closingInProgress = true;
            try
            {
                if (await appViewModel.CanCloseAsync())
                {
                    allowClose = true;
                    Close();
                }
            }
            finally
            {
                closingInProgress = false;
            }
        };

        Unloaded += (_, _) =>
        {
            if (Design.IsDesignMode || unloaded) return;

            ViewModel?.ViewDisappearing();
            ViewModel?.ViewDisappeared();
            ViewModel?.ViewDestroy();
            unloaded = true;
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
        set => ViewModel = (TViewModel?) value!;
    }

    #endregion Properties
}