using Caramelo.MvvmApp.Navigation;
using Caramelo.MvvmApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ReactiveUI.Reactive;
using ReactiveUI.SourceGenerators;

namespace Caramelo.MvvmApp.ViewModel;

public abstract partial class MvvmViewModel : ReactiveObject, IMvvmViewModel, IRoutableViewModel, IActivatableViewModel
{
    #region Fields

    [Reactive] private bool isBusy;
    [Reactive] private string title = string.Empty;

    #endregion Fields

    #region Constructors

    protected MvvmViewModel()
    {
        Service = null!;
        Navigation = null!;
        Dialogs = null!;
        Log = NullLogger.Instance;
        IsBusy = false;
    }

    protected MvvmViewModel(IServiceProvider service)
    {
        Service = service;
        Navigation = Service.GetRequiredService<INavigationService>();
        Log = Service.GetRequiredService<ILoggerFactory>().CreateLogger(GetType());
        Dialogs = Service.GetRequiredService<IDialogService>();
        IsBusy = false;
    }

    #endregion Constructors

    #region Properties

    string? IRoutableViewModel.UrlPathSegment => GetType().Name;

    IScreen IRoutableViewModel.HostScreen { get; } = null!;

    ViewModelActivator IActivatableViewModel.Activator { get; } = new();

    protected INavigationService Navigation { get; }

    public IServiceProvider Service { get; }

    public IDialogService Dialogs { get; }

    public ILogger Log { get; }

    #endregion Properties

    #region Methods

    public virtual Task<bool> CanNavigateAsync(NavigationMode mode, IMvvmViewModel? viewModel) => Task.FromResult(true);

    public virtual void ViewCreated()
    {
    }

    public virtual void ViewAppearing()
    {
    }

    public virtual void ViewAppeared()
    {
    }

    public virtual void ViewDisappearing()
    {
    }

    public virtual void ViewDisappeared()
    {
    }

    public virtual void ViewDestroy(bool viewFinishing = true)
    {
    }

    #endregion Methods
}

public abstract class MvvmViewModel<TParameter> : MvvmViewModel, IMvvmViewModelParameter where TParameter : notnull
{
    protected MvvmViewModel()
    {
    }

    protected MvvmViewModel(IServiceProvider service) : base(service)
    {
    }

    void IMvvmViewModelParameter.Initialize(object parameter)
    {
        Initialize((TParameter)parameter);
    }

    public abstract void Initialize(TParameter parameter);
}

public abstract class MvvmResultViewModel<TResult> : MvvmViewModel, IMvvmViewModelResult where TResult : notnull
{
    protected MvvmResultViewModel()
    {
    }

    protected MvvmResultViewModel(IServiceProvider service) : base(service)
    {
    }
}

public abstract class MvvmViewModel<TParameter, TResult> : MvvmResultViewModel<TResult>, IMvvmViewModelParameterResult
    where TParameter : notnull
    where TResult : notnull
{
    protected MvvmViewModel()
    {
    }

    protected MvvmViewModel(IServiceProvider service) : base(service)
    {
    }

    void IMvvmViewModelParameter.Initialize(object parameter)
    {
        Initialize((TParameter)parameter);
    }

    public abstract void Initialize(TParameter parameter);
}