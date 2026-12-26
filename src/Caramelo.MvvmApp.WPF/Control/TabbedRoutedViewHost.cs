using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reactive.Disposables;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Caramelo.MvvmApp.Navigation;
using Caramelo.MvvmApp.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReactiveUI.Reactive;

namespace Caramelo.MvvmApp.WPF;

public class TabbedRoutedViewHost : ContentControl, IActivatableView, ITabbedHostAdapter<TabItem>
{
    #region Nested Types

    private sealed class TabHeaderModel
    {
        public required TextBlock TitleBlock { get; init; }
        public required Button CloseButton { get; init; }
        public required DockPanel Root { get; init; }
    }

    #endregion Nested Types

    #region Fields

    private static readonly Geometry CloseIconGeometry = Geometry.Parse("M 0,0 L 8,8 M 8,0 L 0,8");

    public static readonly DependencyProperty RouterProperty =
        DependencyProperty.Register(
            nameof(Router),
            typeof(RoutingState),
            typeof(TabbedRoutedViewHost),
            new PropertyMetadata(null, OnRouterChanged));

    public static readonly DependencyProperty DefaultContentProperty =
        DependencyProperty.Register(
            nameof(DefaultContent),
            typeof(object),
            typeof(TabbedRoutedViewHost),
            new PropertyMetadata(null, OnDefaultContentChanged));

    public static readonly DependencyProperty CanCloseTabsProperty =
        DependencyProperty.Register(
            nameof(CanCloseTabs),
            typeof(bool),
            typeof(TabbedRoutedViewHost),
            new PropertyMetadata(true, OnCanCloseTabsChanged));

    public static readonly DependencyProperty TabStripPlacementProperty =
        DependencyProperty.Register(
            nameof(TabStripPlacement),
            typeof(Dock),
            typeof(TabbedRoutedViewHost),
            new PropertyMetadata(Dock.Top, OnTabStripPlacementChanged));

    public static readonly DependencyProperty TabHeaderMaxWidthProperty =
        DependencyProperty.Register(
            nameof(TabHeaderMaxWidth),
            typeof(double),
            typeof(TabbedRoutedViewHost),
            new PropertyMetadata(220d, OnTabHeaderMaxWidthChanged));

    private readonly TabbedHostCoordinator<TabItem> coordinator;
    private TabControl? tabControl;

    #endregion Fields

    #region Constructors

    public TabbedRoutedViewHost()
    {
        coordinator = new TabbedHostCoordinator<TabItem>(
            this,
            () => ViewLocator ?? MvvmApp.Current.Services.GetRequiredService<IViewLocator>(),
            MvvmApp.Current?.Services?.GetService<ILogger<TabbedRoutedViewHost>>());

        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        this.WhenActivated(disposables =>
        {
            coordinator.AttachRouter(Router);
            disposables(Disposable.Create(() => coordinator.DetachRouter()));
        });
    }

    #endregion Constructors

    #region Properties

    public RoutingState? Router
    {
        get => (RoutingState?)GetValue(RouterProperty);
        set => SetValue(RouterProperty, value);
    }

    public object? DefaultContent
    {
        get => GetValue(DefaultContentProperty);
        set => SetValue(DefaultContentProperty, value);
    }

    public bool CanCloseTabs
    {
        get => (bool)GetValue(CanCloseTabsProperty);
        set => SetValue(CanCloseTabsProperty, value);
    }

    public bool ShowCloseButton
    {
        get => CanCloseTabs;
        set => CanCloseTabs = value;
    }

    public Dock TabStripPlacement
    {
        get => (Dock)GetValue(TabStripPlacementProperty);
        set => SetValue(TabStripPlacementProperty, value);
    }

    public double TabHeaderMaxWidth
    {
        get => (double)GetValue(TabHeaderMaxWidthProperty);
        set => SetValue(TabHeaderMaxWidthProperty, value);
    }

    public IViewLocator? ViewLocator { get; set; }

    public IReadOnlyList<TabSession<TabItem>> Tabs => coordinator.Sessions;

    bool ITabbedHostAdapter<TabItem>.CanCloseTabs => CanCloseTabs;

    #endregion Properties

    #region Methods

    private static void OnRouterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TabbedRoutedViewHost host)
        {
            host.coordinator.AttachRouter(e.NewValue as RoutingState);
        }
    }

    private static void OnDefaultContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TabbedRoutedViewHost host && host.coordinator.Sessions.Count == 0)
        {
            host.Content = e.NewValue;
        }
    }

    private static void OnCanCloseTabsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TabbedRoutedViewHost host)
        {
            host.RefreshTabHeaders();
        }
    }

    private static void OnTabStripPlacementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TabbedRoutedViewHost host && host.tabControl != null)
        {
            host.tabControl.TabStripPlacement = host.TabStripPlacement;
        }
    }

    private static void OnTabHeaderMaxWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TabbedRoutedViewHost host)
        {
            host.RefreshTabHeaders();
        }
    }

    public void CloseTab(TabItem tabItem) => coordinator.CloseTab(tabItem);

    public Task<bool> CloseTabAsync(TabItem tabItem) => coordinator.CloseTabAsync(tabItem);

    private void RefreshTabHeaders()
    {
        foreach (var session in coordinator.Sessions)
        {
            if (session.TabItem.Tag is TabHeaderModel model)
            {
                model.CloseButton.Visibility = (session.CanClose && CanCloseTabs)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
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
        }
        return tabControl;
    }

    private (object Header, TabHeaderModel Model) BuildTabHeader(TabItem tabItem, IMvvmViewModel viewModel, bool canClose)
    {
        var root = new DockPanel
        {
            LastChildFill = true,
            VerticalAlignment = VerticalAlignment.Center
        };

        var closeButton = new Button
        {
            Width = 20,
            Height = 20,
            Padding = new Thickness(0),
            Margin = new Thickness(8, 0, 0, 0),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            VerticalAlignment = VerticalAlignment.Center,
            Opacity = 0.65,
            Focusable = false,
            Cursor = Cursors.Hand,
            ToolTip = "Fechar aba",
            Visibility = (canClose && CanCloseTabs) ? Visibility.Visible : Visibility.Collapsed
        };

        var closeIcon = new Path
        {
            Data = CloseIconGeometry,
            Width = 8,
            Height = 8,
            Stretch = Stretch.Uniform,
            StrokeThickness = 1.5,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false
        };
        closeIcon.SetBinding(Shape.StrokeProperty, new Binding(nameof(Foreground)) { Source = closeButton });
        closeButton.Content = closeIcon;

        var template = new ControlTemplate(typeof(Button));
        var border = new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));

        var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
        presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        border.AppendChild(presenter);
        template.VisualTree = border;

        var hoverTrigger = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
        hoverTrigger.Setters.Add(new Setter(Button.OpacityProperty, 1.0));
        hoverTrigger.Setters.Add(new Setter(Button.BackgroundProperty, new SolidColorBrush(Color.FromArgb(40, 239, 68, 68))));
        hoverTrigger.Setters.Add(new Setter(Button.ForegroundProperty, new SolidColorBrush(Color.FromRgb(239, 68, 68))));
        template.Triggers.Add(hoverTrigger);

        var pressedTrigger = new Trigger { Property = Button.IsPressedProperty, Value = true };
        pressedTrigger.Setters.Add(new Setter(Button.OpacityProperty, 1.0));
        pressedTrigger.Setters.Add(new Setter(Button.BackgroundProperty, new SolidColorBrush(Color.FromArgb(68, 220, 38, 38))));
        pressedTrigger.Setters.Add(new Setter(Button.ForegroundProperty, new SolidColorBrush(Color.FromRgb(220, 38, 38))));
        template.Triggers.Add(pressedTrigger);

        closeButton.Template = template;

        closeButton.Click += async (_, e) =>
        {
            e.Handled = true;
            await CloseTabAsync(tabItem);
        };

        DockPanel.SetDock(closeButton, Dock.Right);
        root.Children.Add(closeButton);

        var titleBlock = new TextBlock
        {
            Text = viewModel.Title,
            MaxWidth = TabHeaderMaxWidth,
            TextTrimming = TextTrimming.CharacterEllipsis,
            ToolTip = viewModel.Title,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(titleBlock, Dock.Left);
        root.Children.Add(titleBlock);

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

        var (header, model) = BuildTabHeader(tabItem, viewModel, canClose);
        tabItem.Header = header;
        tabItem.Tag = model;

        tabItem.MouseUp += async (_, e) =>
        {
            if (e.ChangedButton == MouseButton.Middle && model.CloseButton.Visibility == Visibility.Visible)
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
            model.TitleBlock.ToolTip = viewModel.Title;
            model.CloseButton.Visibility = (canClose && CanCloseTabs)
                ? Visibility.Visible
                : Visibility.Collapsed;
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
        if (tabControl != null)
        {
            tabControl.SelectedItem = tabItem;
        }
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
