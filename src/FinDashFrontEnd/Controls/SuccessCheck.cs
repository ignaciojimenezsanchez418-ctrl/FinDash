using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd.Controls;

/// <summary>
/// Palomita verde que aparece con rebote al guardar (transacción, alerta). Cada pantalla trae una
/// escondida en su plantilla (AnimatedPage en Styles.xaml); <see cref="ShowAsync"/> usa la de la
/// pantalla abierta más reciente, que es la del formulario que se está guardando.
/// </summary>
public sealed class SuccessCheck : Grid
{
    static readonly List<SuccessCheck> OnScreen = [];

    readonly Border _circle;

    public SuccessCheck()
    {
        IsVisible = false;
        InputTransparent = true;
        SetDynamicResource(BackgroundColorProperty, "BgColor");

        var icon = new Label
        {
            Text = Icons.Check,
            FontFamily = "Icons",
            FontSize = 52,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
        };
        icon.SetDynamicResource(Label.TextColorProperty, "OnPrimaryColor");

        _circle = new Border
        {
            WidthRequest = 96,
            HeightRequest = 96,
            StrokeThickness = 0,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 48 },
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Content = icon,
        };
        _circle.SetDynamicResource(BackgroundColorProperty, "GainColor");
        Children.Add(_circle);
        SemanticProperties.SetDescription(this, "Guardado");

        Loaded += (_, _) => OnScreen.Add(this);
        Unloaded += (_, _) => OnScreen.Remove(this);
    }

    /// <summary>Muestra la palomita sobre la pantalla actual y espera a que termine (~0,8 s).</summary>
    public static async Task ShowAsync()
    {
        Motion.Tap();
        if (OnScreen.Count == 0) return;
        var check = OnScreen[^1];
        check.Opacity = 0;
        check.IsVisible = true;
        if (Motion.Reduced)
        {
            check.Opacity = 0.95;
            await Task.Delay(400);
        }
        else
        {
            check._circle.Scale = 0.2;
            check._circle.Rotation = -30;
            await Task.WhenAll(
                check.FadeToAsync(0.95, 150, Easing.CubicOut),
                check._circle.ScaleToAsync(1, 450, Easing.SpringOut),
                check._circle.RotateToAsync(0, 450, Easing.SpringOut));
            await Task.Delay(350);
        }
        check.IsVisible = false;
    }
}
