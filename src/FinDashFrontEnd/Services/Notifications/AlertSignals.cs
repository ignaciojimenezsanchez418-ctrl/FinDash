namespace FinDashFrontEnd.Services.Notifications;

/// <summary>Aviso dentro de la app de que llegaron alertas disparadas (la campana de Inicio se sacude).</summary>
public static class AlertSignals
{
    public static event EventHandler? Fired;

    public static void RaiseFired() =>
        MainThread.BeginInvokeOnMainThread(() => Fired?.Invoke(null, EventArgs.Empty));
}
