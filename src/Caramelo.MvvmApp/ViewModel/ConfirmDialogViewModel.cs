using Caramelo.MvvmApp.Dialogs;
using ReactiveUI.SourceGenerators;

namespace Caramelo.MvvmApp.ViewModel;

public sealed partial class ConfirmDialogViewModel : MvvmDialogViewModel<DialogMessageOptions, bool>
{
    #region Constructors

    public ConfirmDialogViewModel()
    {
        Title = "Confirmação";
        Message = "Deseja confirmar esta operação?";
    }

    public ConfirmDialogViewModel(IServiceProvider service) : base(service)
    {
        Message = "Confirm";
    }

    #endregion Constructors

    #region Properties

    [Reactive] 
    public partial string Message { get; set; }

    #endregion Properties

    #region Methods

    public override void Initialize(DialogMessageOptions parameter)
    {
        Title = parameter.Title;
        Message = parameter.Message;
    }

    
    [ReactiveCommand]
    private void Yes() => SetResult(true);
    
    [ReactiveCommand]
    private void No() => SetResult(false);

    #endregion Methods
}