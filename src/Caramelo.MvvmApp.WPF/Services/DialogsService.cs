using System.Reactive;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Caramelo.MvvmApp.Dialogs;
using Caramelo.MvvmApp.Services;
using Caramelo.MvvmApp.ViewModel;
using Caramelo.MvvmApp.WPF.Common;
using Caramelo.MvvmApp.WPF.Extensions;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Reactive;

namespace Caramelo.MvvmApp.WPF.Services;

public sealed class DialogsService : IDialogService
{
    #region Fields

    private readonly IServiceProvider service;

    #endregion Fields

    #region Constructors

    public DialogsService(IServiceProvider service)
    {
        this.service = service;
    }

    #endregion Constructors

    #region Methods

    public Task ShowAsync(string title, string message)
    {
        return ShowAsync<MessageDialogViewModel, Unit, DialogMessageOptions>(new DialogMessageOptions
            { Title = title, Message = message });
    }

    public Task InfoAsync(string message)
    {
        return ShowAsync<MessageDialogViewModel, Unit, DialogMessageOptions>(new DialogMessageOptions
            { Title = "Informação", Message = message });
    }

    public Task WarnAsync(string message)
    {
        return ShowAsync<MessageDialogViewModel, Unit, DialogMessageOptions>(new DialogMessageOptions
            { Title = "Aviso", Message = message });
    }

    public Task ErrorAsync(string message)
    {
        return ShowAsync<MessageDialogViewModel, Unit, DialogMessageOptions>(new DialogMessageOptions
            { Title = "Erro", Message = message });
    }

    public Task<string> InputAsync(string title, string message)
    {
        return ShowAsync<InputDialogViewModel, string, DialogMessageOptions>(new DialogMessageOptions
            { Title = title, Message = message });
    }

    public Task<bool> ConfirmAsync(string title, string message)
    {
        return ShowAsync<ConfirmDialogViewModel, bool, DialogMessageOptions>(new DialogMessageOptions
            { Title = title, Message = message });
    }

    public Task<TResult> ShowAsync<TViewModel, TResult>(DialogOptions options)
        where TViewModel : MvvmDialogViewModel<DialogOptions, TResult>
        where TResult : notnull
    {
        return ShowAsync<TViewModel, TResult, DialogOptions>(options);
    }

    public Task<TResult> ShowAsync<TViewModel, TResult>() where TViewModel : MvvmDialogViewModel<DialogOptions, TResult>
        where TResult : notnull
    {
        return ShowAsync<TViewModel, TResult, DialogOptions>(new DialogOptions());
    }

    public Task ShowAsync<TViewModel>(DialogOptions options) where TViewModel : MvvmDialogViewModel<DialogOptions, Unit>
    {
        return ShowAsync<TViewModel, Unit, DialogOptions>(options);
    }

    public Task ShowAsync<TViewModel>() where TViewModel : MvvmDialogViewModel<DialogOptions, Unit>
    {
        return ShowAsync<TViewModel, Unit, DialogOptions>(new DialogOptions());
    }

    public Task<TResult> ShowAsync<TViewModel, TResult, TParameter>(TParameter parameter)
        where TViewModel : MvvmDialogViewModel<TParameter, TResult>
        where TParameter : DialogOptions
        where TResult : notnull
    {
        var dialogWindowResolver = service.GetRequiredService<IDialogWindowResolver>();
        var model = service.GetRequiredService<TViewModel>();
        var viewLocator = service.GetRequiredService<IViewLocator>();
        var viewFor = viewLocator.ResolveView(model);
        if (viewFor == null) throw new ApplicationException("View Não cadastrada.");

        viewFor.ViewModel = model;
        var window = viewFor switch
        {
            UserControl mvvmUserControl => dialogWindowResolver.CreateWindow(mvvmUserControl, parameter),
            Window view => view,
            _ => throw new ApplicationException("View Não Suportada.")
        };

        model.ViewCreated();
        model.Initialize(parameter);
        using var closeSubscription = model.WhenAnyValueUnsafe(x => x.CanClose)
            .Where(canClose => canClose)
            .Subscribe(_ => window.Close());

        ConfigureWindow<TViewModel, TParameter, TResult>(window, model, parameter);
        try
        {
            window.ShowDialog();
            return Task.FromResult(model.DialogResult);
        }
        catch (Exception)
        {
            return Task.FromResult<TResult>(default!);
        }
        finally
        {
            model.ViewDestroy();
        }
    }

    private static void ConfigureWindow<TViewModel, TParameter, TResult>(Window window, TViewModel viewModel,
        TParameter parameter)
        where TViewModel : MvvmDialogViewModel<TParameter, TResult>
        where TParameter : DialogOptions
        where TResult : notnull
    {
        try
        {
            var owner = Application.Current.Windows.OfType<Window>().LastOrDefault(w => w.IsActive)
                        ?? Application.Current.MainWindow;
            window.Owner = owner;
            window.Icon ??= owner?.Icon ?? Application.Current.MainWindow?.Icon;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            window.SetBinding(Window.TitleProperty, new Binding("Title") { Source = viewModel });
            window.Closing += (_, args) =>
            {
                if (!parameter.AllowCancelOnClose && !viewModel.CanClose)
                    args.Cancel = true;
            };
            window.SourceInitialized += (_, _) =>
            {
                if (!parameter.CanMinimize)
                    window.HideMinimize();

                if (!parameter.CanMaximize)
                    window.HideMaximize();
            };
        }
        catch (Exception)
        {
            //
        }
    }

    #endregion Methods
}