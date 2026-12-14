using System.ComponentModel;
using FinDashFrontEnd.Controls;
using FinDashFrontEnd.Theme;
using FinDashFrontEnd.ViewModels;

namespace FinDashFrontEnd.Views;

public partial class HomePage : ContentPage
{
    readonly HomeViewModel _vm;
    IDispatcherTimer? _timer, _clock;

    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    /// <summary>El fondo animado que pone el estilo de las páginas (AnimatedPage en Styles.xaml).</summary>
    InteractiveBackdrop? Backdrop => GetTemplateChild("Backdrop") as InteractiveBackdrop;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.PropertyChanged += OnViewModelChanged;

        await _vm.LoadAsync();
        await Motion.EntranceAsync(LoadedContent.Children.OfType<VisualElement>());

        // Refresco automático mientras la pantalla está visible (RF-03).
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(_vm.RefreshSeconds);
        _timer.Tick += async (_, _) =>
        {
            await _vm.LoadAsync(force: true);
            Backdrop?.Pulse(); // una onda cada vez que llegan precios nuevos
        };
        _timer.Start();

        // "Actualizado hace X min" avanza cada 15 s aunque el refresco sea cada 5 min.
        _clock = Dispatcher.CreateTimer();
        _clock.Interval = TimeSpan.FromSeconds(15);
        _clock.Tick += (_, _) => _vm.RefreshAgo();
        _clock.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
        _clock?.Stop();
        _timer = _clock = null;
        _vm.PropertyChanged -= OnViewModelChanged;
    }

    // Al terminar el "jalar para refrescar" también sale una onda.
    void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(HomeViewModel.IsRefreshing) && !_vm.IsRefreshing) Backdrop?.Pulse();
    }

    void OnScrolled(object? sender, ScrolledEventArgs e) => Backdrop?.ScrollTo(e.ScrollY);
}
