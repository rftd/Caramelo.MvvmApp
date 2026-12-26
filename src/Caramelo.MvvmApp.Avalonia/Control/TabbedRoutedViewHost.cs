using System;
using System.Collections.Generic;
using System.Reactive.Disposables;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Caramelo.MvvmApp.Navigation;
using Caramelo.MvvmApp.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReactiveUI.Reactive;

namespace Caramelo.MvvmApp.Avalonia;

public class TabbedRoutedViewHost : ContentControl, IActivatableView, ITabbedHostAdapter<TabItem>
{
    #region Nested Types

    private sealed class TabHeaderModel
    {
        public required TextBlock TitleBlock { get; init; }

        public required Button CloseButton { get; init; }

        public required Grid Root { get; init; }
    }

    #endregion Nested Types

    #region Fields

    private static readonly Geometry CloseIconGeometry = Geometry.Parse("M 0,0 L 8,8 M 8,0 L 0,8");

    public static readonly StyledProperty<RoutingState?> RouterProperty =
        AvaloniaProperty.Register<TabbedRoutedViewHost, RoutingState?>(nameof(Router));

    public static readonly StyledProperty<object?> DefaultContentProperty =
        AvaloniaProperty.Register<TabbedRoutedViewHost, object?>(nameof(DefaultContent));

    public static readonly StyledProperty<bool> CanCloseTabsProperty =
        AvaloniaProperty.Register<TabbedRoutedViewHost, bool>(nameof(CanCloseTabs), defaultValue: true);

    public static readonly StyledProperty<Dock> TabStripPlacementProperty =
        AvaloniaProperty.Register<TabbedRoutedViewHost, Dock>(nameof(TabStripPlacement), defaultValue: Dock.Top);

    public static readonly StyledProperty<double> TabHeaderMaxWidthProperty =
        AvaloniaProperty.Register<TabbedRoutedViewHost, double>(nameof(TabHeaderMaxWidth), defaultValue: 220d);

    private readonly TabbedHostCoordinator<TabItem> coordinator;
    private TabControl? tabControl;

    #endregion Fields

    #region Constructors

    static TabbedRoutedViewHost()
    {
        DefaultContentProperty.Changed.AddClassHandler<TabbedRoutedViewHost>((host, _) =>
        {
            if (host.coordinator.Sessions.Count == 0)
                host.Content = host.DefaultContent;
        });

        CanCloseTabsProperty.Changed.AddClassHandler<TabbedRoutedViewHost>((host, _) =>
        {
            host.RefreshTabHeaders();
        });

        TabStripPlacementProperty.Changed.AddClassHandler<TabbedRoutedViewHost>((host, _) =>
        {
            if (host.tabControl != null)
                host.tabControl.TabStripPlacement = host.TabStripPlacement;
        });

        TabHeaderMaxWidthProperty.Changed.AddClassHandler<TabbedRoutedViewHost>((host, _) =>
        {
            host.RefreshTabHeaders();
        });
    }

    public TabbedRoutedViewHost()
    {
        coordinator = new TabbedHostCoordinator<TabItem>(
            this,
            () => ViewLocator ?? MvvmApp.Current?.Services.GetRequiredService<IViewLocator>()
                ?? throw new InvalidOperationException("IViewLocator não registrado."),
            MvvmApp.Current?.Services?.GetService<ILogger<TabbedRoutedViewHost>>());

        if (Design.IsDesignMode)
        {
            Content = DefaultContent ?? new Border
            {
                Padding = new Thickness(16),
                Child = new TextBlock
                {
                    Text = "TabbedRoutedViewHost (Design Preview)",
                    Opacity = 0.55,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            return;
        }

        this.WhenActivated(disposables =>
        {
            var routerSubscription = this.WhenAnyValue(x => x.Router)
                .Subscribe(router => coordinator.AttachRouter(router));

            disposables(routerSubscription);
            disposables(Disposable.Create(() => coordinator.DetachRouter()));
        });
    }

    #endregion Constructors

    #region Properties

    public RoutingState? Router
    {
        get => GetValue(RouterProperty);
        set => SetValue(RouterProperty, value);
    }

    public object? DefaultContent
    {
        get => GetValue(DefaultContentProperty);
        set => SetValue(DefaultContentProperty, value);
    }

    public bool CanCloseTabs
    {
        get => GetValue(CanCloseTabsProperty);
        set => SetValue(CanCloseTabsProperty, value);
    }

    public bool ShowCloseButton
    {
        get => CanCloseTabs;
        set => CanCloseTabs = value;
    }

    public Dock TabStripPlacement
    {
        get => GetValue(TabStripPlacementProperty);
        set => SetValue(TabStripPlacementProperty, value);
    }

    public double TabHeaderMaxWidth
    {
        get => GetValue(TabHeaderMaxWidthProperty);
        set => SetValue(TabHeaderMaxWidthProperty, value);
    }

    public IViewLocator? ViewLocator { get; set; }

    public IReadOnlyList<TabSession<TabItem>> Tabs => coordinator.Sessions;

    bool ITabbedHostAdapter<TabItem>.CanCloseTabs => CanCloseTabs;

    #endregion Properties

    #region Methods

    public void CloseTab(TabItem tabItem) => coordinator.CloseTab(tabItem);

    public Task<bool> CloseTabAsync(TabItem tabItem) => coordinator.CloseTabAsync(tabItem);

    private void RefreshTabHeaders()
    {
        foreach (var session in coordinator.Sessions)
        {
            if (session.TabItem.Tag is TabHeaderModel model)
            {
                model.CloseButton.IsVisible = session.CanClose && CanCloseTabs;
                model.TitleBlock.MaxWidth = TabHeaderMaxWidth;
            }
        }
    }

    private TabControl GetOrCreateTabControl()
    {
        if (tabControl == null)
        {
            tabControl = new TabControl
            {
                TabStripPlacement = TabStripPlacement,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch
            };
            tabControl.Classes.Add("caramelo-tab-control");
            ApplyTabStyles(tabControl);
        }
        return tabControl;
    }

    private static void ApplyTabStyles(TabControl control)
    {
        var baseCloseStyle = new Style(x => x.OfType<Button>().Class("caramelo-tab-close"))
        {
            Setters =
            {
                new Setter(OpacityProperty, 0.50),
                new Setter(BackgroundProperty, Brushes.Transparent)
            }
        };

        var selectedTabCloseStyle = new Style(x => x.OfType<TabItem>().Class(":selected").Descendant().OfType<Button>().Class("caramelo-tab-close"))
        {
            Setters =
            {
                new Setter(OpacityProperty, 0.78)
            }
        };

        var hoverTabCloseStyle = new Style(x => x.OfType<TabItem>().Class(":pointerover").Descendant().OfType<Button>().Class("caramelo-tab-close"))
        {
            Setters =
            {
                new Setter(OpacityProperty, 0.85)
            }
        };

        var hoverCloseStyle = new Style(x => x.OfType<Button>().Class("caramelo-tab-close").Class(":pointerover"))
        {
            Setters =
            {
                new Setter(OpacityProperty, 1.0),
                new Setter(BackgroundProperty, new SolidColorBrush(Color.FromArgb(40, 239, 68, 68))),
                new Setter(ForegroundProperty, new SolidColorBrush(Color.FromRgb(239, 68, 68)))
            }
        };

        var pressedCloseStyle = new Style(x => x.OfType<Button>().Class("caramelo-tab-close").Class(":pressed"))
        {
            Setters =
            {
                new Setter(OpacityProperty, 1.0),
                new Setter(BackgroundProperty, new SolidColorBrush(Color.FromArgb(68, 220, 38, 38))),
                new Setter(ForegroundProperty, new SolidColorBrush(Color.FromRgb(220, 38, 38)))
            }
        };

        control.Styles.Add(baseCloseStyle);
        control.Styles.Add(selectedTabCloseStyle);
        control.Styles.Add(hoverTabCloseStyle);
        control.Styles.Add(hoverCloseStyle);
        control.Styles.Add(pressedCloseStyle);
    }

    private static IControlTemplate CreateCloseButtonTemplate() =>
        new FuncControlTemplate<Button>((btn, _) =>
            new Border
            {
                CornerRadius = btn.CornerRadius,
                [!Border.BackgroundProperty] = new TemplateBinding(BackgroundProperty),
                Child = new ContentPresenter
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    [!ContentPresenter.ContentProperty] = new TemplateBinding(ContentProperty)
                }
            });

    private (object Header, TabHeaderModel Model) BuildTabHeader(TabItem tabItem, IMvvmViewModel viewModel, bool canClose)
    {
        var root = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*, Auto"),
            ColumnSpacing = 8,
            VerticalAlignment = VerticalAlignment.Center
        };
        root.Classes.Add("caramelo-tab-header");

        var titleBlock = new TextBlock
        {
            Text = viewModel.Title,
            MaxWidth = TabHeaderMaxWidth,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        };
        ToolTip.SetTip(titleBlock, viewModel.Title);

        var closeButton = new Button
        {
            Width = 20,
            Height = 20,
            MinWidth = 20,
            MinHeight = 20,
            Padding = new Thickness(0),
            CornerRadius = new CornerRadius(5),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Focusable = false,
            IsVisible = canClose && CanCloseTabs,
            Cursor = new Cursor(StandardCursorType.Hand),
            Template = CreateCloseButtonTemplate()
        };
        closeButton.Classes.Add("caramelo-tab-close");

        var closeIcon = new Path
        {
            Data = CloseIconGeometry,
            Width = 8,
            Height = 8,
            Stretch = Stretch.Uniform,
            StrokeThickness = 1.5,
            StrokeLineCap = PenLineCap.Round,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false
        };
        closeIcon.Bind(Shape.StrokeProperty, new Binding(nameof(Foreground)) { Source = closeButton });
        closeButton.Content = closeIcon;

        ToolTip.SetTip(closeButton, "Fechar aba");

        closeButton.Click += async (_, e) =>
        {
            e.Handled = true;
            await CloseTabAsync(tabItem);
        };

        root.Children.Add(titleBlock);
        Grid.SetColumn(closeButton, 1);
        root.Children.Add(closeButton);

        var model = new TabHeaderModel
        {
            TitleBlock = titleBlock,
            CloseButton = closeButton,
            Root = root
        };

        return (root, model);
    }

    TabItem ITabbedHostAdapter<TabItem>.CreateTabItem(IMvvmViewModel viewModel, IViewFor viewInstance, bool canClose)
    {
        var tabItem = new TabItem
        {
            Content = viewInstance
        };
        tabItem.Classes.Add("caramelo-tab-item");

        var (header, model) = BuildTabHeader(tabItem, viewModel, canClose);
        tabItem.Header = header;
        tabItem.Tag = model;

        tabItem.PointerReleased += async (_, e) =>
        {
            if (e.InitialPressMouseButton == MouseButton.Middle && model.CloseButton.IsVisible)
            {
                e.Handled = true;
                await CloseTabAsync(tabItem);
            }
        };

        return tabItem;
    }

    void ITabbedHostAdapter<TabItem>.UpdateTabItem(TabItem tabItem, IMvvmViewModel viewModel, IViewFor viewInstance, bool canClose)
    {
        if (tabItem.Tag is TabHeaderModel model)
        {
            model.TitleBlock.Text = viewModel.Title;
            model.TitleBlock.MaxWidth = TabHeaderMaxWidth;
            ToolTip.SetTip(model.TitleBlock, viewModel.Title);
            model.CloseButton.IsVisible = canClose && CanCloseTabs;
        }
        else
        {
            tabItem.Header = viewModel.Title;
        }
        tabItem.Content = viewInstance;
    }

    void ITabbedHostAdapter<TabItem>.AddTabItem(TabItem tabItem)
    {
        var control = GetOrCreateTabControl();
        control.Items.Add(tabItem);
    }

    void ITabbedHostAdapter<TabItem>.RemoveTabItem(TabItem tabItem)
    {
        tabControl?.Items.Remove(tabItem);
    }

    void ITabbedHostAdapter<TabItem>.ClearTabItems()
    {
        tabControl?.Items.Clear();
    }

    TabItem? ITabbedHostAdapter<TabItem>.GetSelectedTabItem()
    {
        return tabControl?.SelectedItem as TabItem;
    }

    void ITabbedHostAdapter<TabItem>.SetSelectedTabItem(TabItem? tabItem)
    {
        tabControl?.SelectedItem = tabItem;
    }

    void ITabbedHostAdapter<TabItem>.ShowTabs()
    {
        var control = GetOrCreateTabControl();
        if (!ReferenceEquals(Content, control))
        {
            Content = control;
        }
    }

    void ITabbedHostAdapter<TabItem>.ShowDefaultContent()
    {
        Content = DefaultContent;
    }

    #endregion Methods
}