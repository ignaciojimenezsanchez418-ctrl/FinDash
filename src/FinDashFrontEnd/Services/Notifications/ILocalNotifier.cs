namespace FinDashFrontEnd.Services.Notifications;

public interface ILocalNotifier
{
    bool AreEnabled { get; }
    Task<bool> RequestPermissionAsync();
    void Show(int id, string title, string message);
}

public sealed class NoopNotifier : ILocalNotifier
{
    public bool AreEnabled => false;
    public Task<bool> RequestPermissionAsync() => Task.FromResult(false);
    public void Show(int id, string title, string message) { }
}
