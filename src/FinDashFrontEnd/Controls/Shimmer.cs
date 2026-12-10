using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd.Controls;

/// <summary>
/// Brillo que recorre los bloques grises de carga (estilo Skeleton) de izquierda a derecha.
/// Se activa con <c>&lt;Setter Property="c:Shimmer.IsEnabled" Value="True" /&gt;</c>.
/// Solo corre mientras el bloque está en pantalla y visible.
/// </summary>
public static class Shimmer
{
    const string AnimationName = "Shimmer";
    const uint CycleMs = 1300;

    public static readonly BindableProperty IsEnabledProperty = BindableProperty.CreateAttached(
        "IsEnabled", typeof(bool), typeof(Shimmer), false, propertyChanged: OnIsEnabledChanged);

    public static bool GetIsEnabled(BindableObject view) => (bool)view.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(BindableObject view, bool value) => view.SetValue(IsEnabledProperty, value);

    static void OnIsEnabledChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (newValue is not true || bindable is not VisualElement view) return;
        view.Loaded += (_, _) => Run(view);
        view.Unloaded += (_, _) => view.AbortAnimation(AnimationName);
        if (view.IsLoaded) Run(view);
    }

    static void Run(VisualElement view)
    {
        view.AbortAnimation(AnimationName);
        new Animation(t => Paint(view, t), -0.3, 1.3)
            .Commit(view, AnimationName, length: CycleMs, repeat: () => GetIsEnabled(view) && view.IsLoaded);
    }

    static void Paint(VisualElement view, double t)
    {
        if (!view.IsVisible) return;
        var baseColor = ThemeManager.Get("Surface2Color");
        if (Motion.Reduced)
        {
            view.Background = new SolidColorBrush(baseColor);
            return;
        }

        // La franja es el color base un poco más cerca del color del texto: así se nota en los dos
        // temas (un poco más oscura en modo claro, un poco más clara en modo oscuro).
        var glow = ThemeManager.Mix(baseColor, ThemeManager.Get("TextColor"), 0.08f);
        var at = (float)t;
        view.Background = new LinearGradientBrush(
        [
            new GradientStop(baseColor, at - 0.3f),
            new GradientStop(glow, at),
            new GradientStop(baseColor, at + 0.3f),
        ], new Point(0, 0.5), new Point(1, 0.5));
    }
}
