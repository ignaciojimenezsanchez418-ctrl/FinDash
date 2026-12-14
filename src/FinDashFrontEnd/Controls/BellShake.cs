using FinDashFrontEnd.Services.Notifications;
using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd.Controls;

/// <summary>
/// Sacude el control (la campana de Inicio) cuando llegan alertas disparadas.
/// Se activa con <c>c:BellShake.IsEnabled="True"</c>.
/// </summary>
public static class BellShake
{
    public static readonly BindableProperty IsEnabledProperty = BindableProperty.CreateAttached(
        "IsEnabled", typeof(bool), typeof(BellShake), false, propertyChanged: OnIsEnabledChanged);

    public static bool GetIsEnabled(BindableObject view) => (bool)view.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(BindableObject view, bool value) => view.SetValue(IsEnabledProperty, value);

    static void OnIsEnabledChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (newValue is not true || bindable is not VisualElement view) return;
        // Se escucha solo mientras está en pantalla: el evento es estático y no debe retener la página.
        EventHandler onFired = (_, _) => _ = ShakeAsync(view);
        view.Loaded += (_, _) => AlertSignals.Fired += onFired;
        view.Unloaded += (_, _) => AlertSignals.Fired -= onFired;
    }

    public static async Task ShakeAsync(VisualElement view)
    {
        if (Motion.Reduced || !GetIsEnabled(view)) return;
        view.AnchorY = 0.15; // gira desde arriba, como una campana colgada
        foreach (var angle in new[] { 18.0, -16, 12, -9, 5, -2, 0 })
            await view.RotateToAsync(angle, 70, Easing.SinInOut);
    }
}
