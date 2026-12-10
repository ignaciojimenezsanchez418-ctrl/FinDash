using SkiaSharp;

namespace FinDashFrontEnd.Theme;

/// <summary>
/// Copia la versión clara u oscura de cada color de Colors.xaml a su llave semántica
/// (por ejemplo "PrimaryLight" o "PrimaryDark" -> "PrimaryColor"). Las vistas usan
/// {DynamicResource PrimaryColor}, así que cambian solas cuando cambia el tema.
/// </summary>
public static class ThemeManager
{
    static readonly string[] Keys =
    [
        "Bg", "Surface", "Surface2", "Border", "Text", "TextMuted",
        "Primary", "OnPrimary", "PrimarySoft",
        "Gain", "GainSoft", "Loss", "LossSoft", "Warn", "WarnSoft",
        "Series1", "Series2", "Series3", "Series4", "Series5", "SeriesOther",
    ];

    public static event EventHandler? ThemeApplied;

    public static void Initialize(Application app)
    {
        Apply(app);
        // RequestedThemeChanged es un evento débil de MAUI: guarda el manejador con una referencia
        // débil a su objeto. Una lambda que captura variables vive en un objeto que nadie más
        // referencia, el GC lo recolecta y el evento deja de llegar sin error. Un método estático
        // no tiene objeto, así que nunca se pierde.
        app.RequestedThemeChanged += OnRequestedThemeChanged;
    }

    static void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        var app = sender as Application ?? Application.Current;
        if (app is not null) Apply(app);
    }

    public static void Apply(Application app)
    {
        var suffix = app.RequestedTheme == AppTheme.Dark ? "Dark" : "Light";
        foreach (var key in Keys)
        {
            if (app.Resources.TryGetValue(key + suffix, out var value))
                app.Resources[key + "Color"] = value;
        }

        // Tarjeta destacada (HeroCard en Styles.xaml): degradado diagonal del color principal al de
        // las tarjetas, con borde del color principal. Se arma aquí porque depende del tema.
        var primary = Get("PrimaryColor");
        var surface = Get("SurfaceColor");
        app.Resources["HeroBrush"] = new LinearGradientBrush(
        [
            new GradientStop(Mix(surface, primary, 0.22f), 0),
            new GradientStop(Mix(surface, primary, 0.06f), 0.6f),
            new GradientStop(surface, 1),
        ], new Point(0, 0), new Point(1, 1));
        app.Resources["HeroStrokeColor"] = primary.WithAlpha(0.45f);

        ThemeApplied?.Invoke(null, EventArgs.Empty);
    }

    /// <summary>Color semántico del tema activo, por ejemplo Get("PrimaryColor").</summary>
    public static Color Get(string key) =>
        Application.Current?.Resources.TryGetValue(key, out var v) == true && v is Color c ? c : Colors.Gray;

    /// <summary>Mezcla opaca: amount = 0 da from, 1 da to.</summary>
    public static Color Mix(Color from, Color to, float amount) => Color.FromRgba(
        from.Red + (to.Red - from.Red) * amount,
        from.Green + (to.Green - from.Green) * amount,
        from.Blue + (to.Blue - from.Blue) * amount,
        1f);

    /// <summary>Mismo color convertido para SkiaSharp (gráficas de LiveCharts).</summary>
    public static SKColor GetSk(string key)
    {
        var c = Get(key);
        return new SKColor((byte)(c.Red * 255), (byte)(c.Green * 255), (byte)(c.Blue * 255), (byte)(c.Alpha * 255));
    }
}
