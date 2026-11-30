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

    public void Show(int id, string title, string message, string? assetId = null)
    {
        if (!AreEnabled) return;

        if (Manager.GetNotificationChannel(ChannelId) is null)
            Manager.CreateNotificationChannel(new NotificationChannel(ChannelId, "Alertas de precio", NotificationImportance.High));

        // Intent explícito a MainActivity y no el de "abrir la app" del lanzador: con ese, si la
        // app ya está abierta Android solo la trae al frente y no entrega el activo (US-404).
        // SingleTop + ClearTop reutilizan la pantalla abierta y llaman a OnNewIntent.
        var context = AppContext;
        var intent = new Intent(context, typeof(MainActivity))
            .AddFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);
        if (!string.IsNullOrEmpty(assetId)) intent.PutExtra(NotificationRouter.AssetIdExtra, assetId);

        // El requestCode (id) distinto por notificación evita que una reemplace el activo de otra.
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
