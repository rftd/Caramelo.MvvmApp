using System.Reactive;
using Caramelo.MvvmApp.Dialogs;
using ReactiveUI.Reactive;
using ReactiveUI.SourceGenerators;

namespace Caramelo.MvvmApp.ViewModel;

public sealed partial class MessageDialogViewModel : MvvmDialogViewModel<DialogMessageOptions, Unit>
{
    #region Fields

    [Reactive] private string message = string.Empty;

    #endregion Fields

    #region Constructors

    public MessageDialogViewModel()
    {
        Title = "Informação";
        Message = "Prévia da mensagem de diálogo.";
        OkCommand = ReactiveCommand.Create(OnOkButtonPressed);
    }

    public MessageDialogViewModel(IServiceProvider service) : base(service)
    {
        OkCommand = ReactiveCommand.Create(OnOkButtonPressed);
    }

    #endregion Constructors

    #region Properties

    public ReactiveCommand<Unit, Unit> OkCommand { get; }

    #endregion Properties

    #region Methods

    public override void Initialize(DialogMessageOptions parameter)
    {
        Title = parameter.Title;
        Message = parameter.Message;
    }

    private void OnOkButtonPressed() => SetResult(Unit.Default);

    #endregion Methods
}