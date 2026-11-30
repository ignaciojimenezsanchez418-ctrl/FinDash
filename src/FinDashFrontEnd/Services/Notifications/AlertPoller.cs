namespace FinDashFrontEnd.Services.Notifications;

public sealed class AlertPoller(IAuthService auth, IAlertService alerts, ILocalNotifier notifier, ISettingsService settings)
{
    bool _started;
    bool _permissionAsked;

    public void Start()
    {
        if (_started) return;
        _started = true;
        _ = Task.Run(LoopAsync);
    }

    async Task LoopAsync()
    {
        while (true)
        {
            if (!auth.IsSignedIn)
            {
                await Task.Delay(TimeSpan.FromSeconds(5));
                continue;
            }

            try
            {
                if (!_permissionAsked)
                {
                    _permissionAsked = true;
                    await notifier.RequestPermissionAsync();
                }
                await alerts.GetFiredAsync();
            }
            catch (Exception)
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(Math.Max(15, settings.RefreshSeconds)));
        }
    }
}
