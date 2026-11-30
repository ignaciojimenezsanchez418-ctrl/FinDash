namespace FinDashFrontEnd.Services.Notifications;

/// <summary>
/// Al tocar una notificación de alerta, abre el detalle de ese activo (US-404).
/// Si la app todavía no tiene sesión (arranque en frío, sesión vencida), el activo queda
/// pendiente y se abre en cuanto la app llega a las pestañas principales.
/// </summary>
public static class NotificationRouter
{
    /// <summary>Extra del Intent de Android con el id del activo de la alerta.</summary>
    public const string AssetIdExtra = "findash_asset_id";

    static string? _pendingAssetId;

    /// <summary>Lo llama MainActivity al recibir el toque de una notificación.</summary>
    public static void Open(string assetId)
    {
        _pendingAssetId = assetId;
        MainThread.BeginInvokeOnMainThread(async () => await TryOpenPendingAsync());
    }

    /// <summary>
    /// Abre el activo pendiente si ya hay sesión. Se llama también en cada navegación de Shell,
    /// así el detalle se abre justo después de restaurar la sesión o de iniciar sesión.
    /// </summary>
    public static async Task TryOpenPendingAsync()
    {
        if (_pendingAssetId is not { } assetId || Shell.Current is not { } shell) return;

        // En //login no hay sesión: se espera a que el usuario entre.
        var location = shell.CurrentState?.Location?.OriginalString ?? string.Empty;
        if (!location.StartsWith("//main", StringComparison.Ordinal)) return;

        _pendingAssetId = null;
        try
        {
            // Vuelve a Inicio y abre el detalle encima, aunque hubiera un formulario abierto.
            await shell.GoToAsync($"//main/home/asset?id={Uri.EscapeDataString(assetId)}");
        }
        catch (Exception)
        {
            // Si la navegación falla, la app sigue donde estaba.
        }
    }
}
