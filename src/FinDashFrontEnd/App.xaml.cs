using FinDashFrontEnd.Services;
using FinDashFrontEnd.Services.Notifications;
using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd;

public partial class App : Application
{
    readonly IAuthService _auth;

    public App(ISettingsService settings, IAuthService auth, AlertPoller alertPoller)
    {
        InitializeComponent();
        _auth = auth;
        _auth.SessionExpired += OnSessionExpired;
        alertPoller.Start();
        UserAppTheme = settings.Theme;
#if DEBUG
        // Atajo de desarrollo: FINDASH_THEME=Light o Dark fuerza el tema.
        if (Enum.TryParse<AppTheme>(Environment.GetEnvironmentVariable("FINDASH_THEME"), out var forced))
            UserAppTheme = forced;
#endif
        ThemeManager.Initialize(this);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var shell = new AppShell();
        shell.Loaded += OnShellLoaded;
        // Si se tocó una notificación antes de tener sesión, el detalle del activo se abre en
        // cuanto la app llega a Inicio (tras restaurar la sesión o iniciar sesión) (US-404).
        shell.Navigated += (_, _) => _ = NotificationRouter.TryOpenPendingAsync();
        var window = new Window(shell) { Title = "FinDash CR" };
#if WINDOWS
        // En Windows se abre con tamaño de teléfono para revisar la UI. Con menos de 480 de ancho
        // las 4 pestañas no caben arriba y Windows esconde una en el menú "..." (More).
        window.Width = 480;
        window.Height = 880;
#endif
        return window;
    }

    /// <summary>Si hay una sesión guardada y vigente, entra directo a Inicio sin pedir login.</summary>
    async void OnShellLoaded(object? sender, EventArgs e)
    {
        var shell = (Shell)sender!;
        shell.Loaded -= OnShellLoaded;
#if DEBUG
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FINDASH_START_ROUTE"))) return;
#endif
        try
        {
            if (await _auth.RestoreSessionAsync()) await shell.GoToAsync("//main/home");
        }
        catch (Exception)
        {
            // Si algo falla se queda en el login, que es la pantalla inicial.
        }
    }

    /// <summary>La API rechazó el token: vuelve al login y explica por qué.</summary>
    void OnSessionExpired(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (Shell.Current is not { } shell) return;
            await shell.GoToAsync("//login");
            await shell.DisplayAlertAsync("Sesión vencida", "Su sesión expiró. Inicie sesión de nuevo.", "Aceptar");
        });
}
