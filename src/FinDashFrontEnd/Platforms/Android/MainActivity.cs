using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using FinDashFrontEnd.Services.Notifications;

namespace FinDashFrontEnd
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        // App cerrada: la notificación la abre desde cero (US-404).
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            OpenAssetFromNotification(Intent);
        }

        // App abierta o en segundo plano: llega a la pantalla que ya existe (US-404).
        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            OpenAssetFromNotification(intent);
        }

        static void OpenAssetFromNotification(Intent? intent)
        {
            var assetId = intent?.GetStringExtra(NotificationRouter.AssetIdExtra);
            if (string.IsNullOrEmpty(assetId)) return;
            // Se quita para que no se vuelva a abrir si Android recrea la pantalla.
            intent!.RemoveExtra(NotificationRouter.AssetIdExtra);
            NotificationRouter.Open(assetId);
        }
    }
}
