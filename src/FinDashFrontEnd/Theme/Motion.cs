namespace FinDashFrontEnd.Theme;

/// <summary>
/// Animaciones de la app en un solo lugar: la opción "Reducir animaciones" de Ajustes, la
/// vibración al tocar y la entrada de las tarjetas. Los controles revisan <see cref="Reduced"/>
/// antes de animar, así que al apagarla la app queda quieta.
/// </summary>
public static class Motion
{
    const string ReducedKey = "ReduceMotion";

    /// <summary>Cambia cuando el usuario prende o apaga "Reducir animaciones".</summary>
    public static event EventHandler? Changed;

    public static bool Reduced
    {
        get => Preferences.Default.Get(ReducedKey, false);
        set
        {
            if (value == Reduced) return;
            Preferences.Default.Set(ReducedKey, value);
            Changed?.Invoke(null, EventArgs.Empty);
        }
    }

    /// <summary>Vibración corta al tocar (Android). En Windows no hay motor de vibración.</summary>
    public static void Tap()
    {
        if (Reduced) return;
        try
        {
            if (HapticFeedback.Default.IsSupported) HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch (Exception)
        {
            // Sin permiso o sin vibrador: tocar el botón debe seguir funcionando.
        }
    }

    /// <summary>Las tarjetas entran una tras otra, subiendo y apareciendo.</summary>
    public static async Task EntranceAsync(IEnumerable<VisualElement> cards)
    {
        var list = cards.ToList();
        if (Reduced)
        {
            foreach (var card in list) { card.Opacity = 1; card.TranslationY = 0; }
            return;
        }
        foreach (var card in list)
        {
            card.Opacity = 0;
            card.TranslationY = 24;
        }
        await Task.WhenAll(list.Select(async (card, i) =>
        {
            await Task.Delay(i * 70);
            await Task.WhenAll(
                card.FadeToAsync(1, 320, Easing.CubicOut),
                card.TranslateToAsync(0, 0, 420, Easing.SpringOut));
            // Si algo cortó la animación a medias, la tarjeta igual queda completamente visible.
            card.Opacity = 1;
        }));
    }
}
