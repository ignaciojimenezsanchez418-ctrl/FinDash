using FinDashFrontEnd.Theme;
using FinDashFrontEnd.ViewModels;

namespace FinDashFrontEnd.Views;

public partial class PortfolioPage : ContentPage
{
    readonly PortfolioViewModel _vm;

    public PortfolioPage(PortfolioViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
        await Task.WhenAll(
            Motion.EntranceAsync(Cards.Children.OfType<VisualElement>()),
            SpinDonutAsync());
    }

    /// <summary>La dona entra girando y creciendo mientras LiveCharts llena las porciones.</summary>
    async Task SpinDonutAsync()
    {
        if (Motion.Reduced) return;
        Donut.Rotation = -120;
        Donut.Scale = 0.6;
        Donut.Opacity = 0;
        await Task.WhenAll(
            Donut.RotateToAsync(0, 900, Easing.CubicOut),
            Donut.ScaleToAsync(1, 900, Easing.SpringOut),
            Donut.FadeToAsync(1, 400, Easing.CubicOut));
    }
}
