using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd.Controls;

/// <summary>
/// Destello de la fila de un activo cuando cambia su precio: verde suave si subió, rojo suave si
/// bajó, y se desvanece en menos de un segundo. Uso: <c>c:PriceFlash.Direction="{Binding Flash}"</c>
/// (1 sube, -1 baja, 0 nada).
/// </summary>
public static class PriceFlash
{
    const string AnimationName = "PriceFlash";

    public static readonly BindableProperty DirectionProperty = BindableProperty.CreateAttached(
        "Direction", typeof(int), typeof(PriceFlash), 0, propertyChanged: OnDirectionChanged);

    public static int GetDirection(BindableObject view) => (int)view.GetValue(DirectionProperty);
    public static void SetDirection(BindableObject view, int value) => view.SetValue(DirectionProperty, value);

    static void OnDirectionChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (newValue is not int direction || direction == 0 || bindable is not VisualElement view) return;

        // La fila se crea en cada refresco: el valor llega antes de que esté en pantalla.
        if (view.IsLoaded) Flash(view, direction);
        else
        {
            EventHandler? onLoaded = null;
            onLoaded = (_, _) =>
            {
                view.Loaded -= onLoaded;
                Flash(view, direction);
            };
            view.Loaded += onLoaded;
        }
    }

    static void Flash(VisualElement view, int direction)
    {
        if (Motion.Reduced) return;
        var color = ThemeManager.Get(direction > 0 ? "GainSoftColor" : "LossSoftColor");
        view.AbortAnimation(AnimationName);
        new Animation(t => view.BackgroundColor = color.WithAlpha((float)(1 - t)), 0, 1)
            .Commit(view, AnimationName, length: 900, easing: Easing.CubicIn,
                finished: (_, _) => view.BackgroundColor = Colors.Transparent);
    }
}
