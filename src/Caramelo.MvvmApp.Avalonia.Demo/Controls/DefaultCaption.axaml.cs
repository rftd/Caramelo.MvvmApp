using Avalonia;
using Avalonia.Controls;

namespace Caramelo.MvvmApp.Avalonia.Demo.Controls;

public partial class DefaultCaption : UserControl
{
    public static readonly StyledProperty<string> SubtitleProperty =
        AvaloniaProperty.Register<DefaultCaption, string>(nameof(Subtitle), defaultValue: "Caramelo.MvvmApp");

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<DefaultCaption, string>(nameof(Title), defaultValue: string.Empty);

    public DefaultCaption()
    {
        InitializeComponent();
        PropertyChanged += (_, e) =>
        {
            if (e.Property == SubtitleProperty)
                CaptionSubtitle.Text = Subtitle;
            else if (e.Property == TitleProperty)
                CaptionHeader.Text = Title;
        };
    }

    public string Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
}
