using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd.Controls;

/// <summary>
/// Efecto de "salto" para botones y filas tocables: con el mouse encima el control sube y crece
/// un poco; al presionarlo rebota. Se activa desde un estilo con
/// <c>&lt;Setter Property="c:HoverLift.IsEnabled" Value="True" /&gt;</c> o en el control con
/// <c>c:HoverLift.IsEnabled="True"</c>.
/// En el teléfono no hay mouse, así que ahí solo se nota el rebote al tocar.
/// </summary>
public static class HoverLift
{
    const double LiftY = -4, HoverScale = 1.04, PressScale = 0.94;
    const string HoverAnimation = "HoverLift";

    public static readonly BindableProperty IsEnabledProperty = BindableProperty.CreateAttached(
        "IsEnabled", typeof(bool), typeof(HoverLift), false, propertyChanged: OnIsEnabledChanged);

    static readonly BindableProperty StateProperty = BindableProperty.CreateAttached(
        "State", typeof(LiftState), typeof(HoverLift), null);

    public static bool GetIsEnabled(BindableObject view) => (bool)view.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(BindableObject view, bool value) => view.SetValue(IsEnabledProperty, value);

    sealed class LiftState
    {
        public bool Hovered;
#if WINDOWS
        public object? HookedPlatformView;
#endif
    }

    static void OnIsEnabledChanged(BindableObject bindable, object oldValue, object newValue)
    {
        // Apagarlo después de encendido casi no pasa: Hover y Bounce revisan IsEnabled y no hacen nada.
        if (newValue is not true || bindable is not View view || view.GetValue(StateProperty) is LiftState) return;

        view.SetValue(StateProperty, new LiftState());
        view.HandlerChanged += (_, _) => HookPointer(view);
        HookPointer(view);

        // Un Button avisa con Pressed; los demás controles (filas, tarjetas) con un toque.
        if (view is Button button) button.Pressed += (_, _) => Bounce(view);
        else
        {
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => Bounce(view);
            view.GestureRecognizers.Add(tap);
        }
    }

    /// <summary>
    /// En Windows se escucha el mouse directo en el control nativo, incluso cuando el control ya
    /// "usó" el evento (handledEventsToo): un Button de WinUI se queda con los eventos del mouse
    /// y un PointerGestureRecognizer de MAUI nunca se entera.
    /// </summary>
    static void HookPointer(View view)
    {
#if WINDOWS
        if (view.GetValue(StateProperty) is not LiftState state) return;
        if (view.Handler?.PlatformView is not Microsoft.UI.Xaml.UIElement element || ReferenceEquals(state.HookedPlatformView, element)) return;
        state.HookedPlatformView = element;

        element.AddHandler(Microsoft.UI.Xaml.UIElement.PointerEnteredEvent,
            new Microsoft.UI.Xaml.Input.PointerEventHandler((_, _) => Hover(view, true)), true);
        element.AddHandler(Microsoft.UI.Xaml.UIElement.PointerExitedEvent,
            new Microsoft.UI.Xaml.Input.PointerEventHandler((_, _) => Hover(view, false)), true);

        // Un panel sin fondo no recibe el mouse en sus espacios vacíos: se le pone fondo transparente.
        if (element is Microsoft.UI.Xaml.Controls.Panel { Background: null } panel)
            panel.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
#endif
    }

    static void Hover(View view, bool hovered)
    {
        if (!GetIsEnabled(view) || view.GetValue(StateProperty) is not LiftState state) return;
        state.Hovered = hovered;
        if (Motion.Reduced) return;
        // Solo se detiene la animación propia: CancelAnimations() también cortaba la entrada de la
        // tarjeta (FadeTo) y la dejaba opaca o invisible al volver a Inicio con el mouse encima.
        view.AbortAnimation(HoverAnimation);
        double fromY = view.TranslationY, toY = hovered ? LiftY : 0;
        double fromScale = view.Scale, toScale = hovered ? HoverScale : 1;
        new Animation(t =>
        {
            view.TranslationY = fromY + (toY - fromY) * t;
            view.Scale = fromScale + (toScale - fromScale) * t;
        }).Commit(view, HoverAnimation, length: 220, easing: hovered ? Easing.SpringOut : Easing.CubicOut);
    }

    static async void Bounce(View view)
    {
        if (!GetIsEnabled(view)) return;
        Motion.Tap(); // vibración corta en el teléfono
        if (Motion.Reduced) return;
        var rest = view.GetValue(StateProperty) is LiftState { Hovered: true } ? HoverScale : 1;
        await view.ScaleToAsync(PressScale, 70, Easing.CubicOut);
        await view.ScaleToAsync(rest, 260, Easing.SpringOut);
    }
}
