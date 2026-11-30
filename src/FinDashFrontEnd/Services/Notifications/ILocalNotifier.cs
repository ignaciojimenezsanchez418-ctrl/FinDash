namespace FinDashFrontEnd.Services.Notifications;

public interface ILocalNotifier
{
    bool AreEnabled { get; }
    Task<bool> RequestPermissionAsync();

    /// <summary>Muestra la notificación. Al tocarla se abre el detalle de assetId (US-404).</summary>
    void Show(int id, string title, string message, string? assetId = null);
}

public sealed class NoopNotifier : ILocalNotifier
{
    public bool AreEnabled => false;
    public Task<bool> RequestPermissionAsync() => Task.FromResult(false);
    public void Show(int id, string title, string message, string? assetId = null) { }
}
