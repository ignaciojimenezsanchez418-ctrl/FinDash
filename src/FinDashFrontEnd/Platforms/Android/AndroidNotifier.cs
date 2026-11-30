using Android.App;
using Android.Content;
using FinDashFrontEnd.Services.Notifications;

namespace FinDashFrontEnd.Services;

public sealed class AndroidNotifier : ILocalNotifier
{
    const string ChannelId = "findash_alerts";

    static Context AppContext => Microsoft.Maui.ApplicationModel.Platform.AppContext;

    static NotificationManager Manager => (NotificationManager)AppContext.GetSystemService(Context.NotificationService)!;

    public bool AreEnabled => Manager.AreNotificationsEnabled();

    public async Task<bool> RequestPermissionAsync()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            var status = await MainThread.InvokeOnMainThreadAsync(() => Permissions.RequestAsync<Permissions.PostNotifications>());
            if (status != PermissionStatus.Granted) return false;
        }
        return AreEnabled;
    }

    public void Show(int id, string title, string message)
    {
        if (!AreEnabled) return;

        if (Manager.GetNotificationChannel(ChannelId) is null)
            Manager.CreateNotificationChannel(new NotificationChannel(ChannelId, "Alertas de precio", NotificationImportance.High));

        var context = AppContext;
        var intent = context.PackageManager!.GetLaunchIntentForPackage(context.PackageName!)!;
        var pending = PendingIntent.GetActivity(context, id, intent, PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);

        var notification = new Notification.Builder(context, ChannelId)
            .SetContentTitle(title)
            .SetContentText(message)
            .SetSmallIcon(context.ApplicationInfo!.Icon)
            .SetAutoCancel(true)
            .SetContentIntent(pending)
            .Build();

        Manager.Notify(id, notification);
    }
}
