using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using FinDashFrontEnd.Models;

namespace FinDashFrontEnd.Services.Api;

/// <summary>
/// Registro e inicio de sesión contra la API (US-107). El token se guarda en SecureStorage (D13)
/// para que los demás clientes de la API lo usen.
/// </summary>
public sealed class ApiAuthService(HttpClient http) : IAuthService
{
    public const string TokenKey = "findash_token";
    const string EmailKey = "findash_email";
    const string ExpiresKey = "findash_expires";

    // Campo y no propiedad: EndExpiredSession lo cambia con Interlocked porque AlertPoller
    // llama a la API desde otro hilo.
    string? _email;

    public bool IsSignedIn => Email is not null;
    public string? Email => Volatile.Read(ref _email);

    public event EventHandler? SessionExpired;

    public Task<OperationResult> LoginAsync(string email, string password) =>
        SignInAsync("api/auth/login", email, password);

    public Task<OperationResult> RegisterAsync(string email, string password) =>
        SignInAsync("api/auth/register", email, password);

    public Task LogoutAsync()
    {
        Volatile.Write(ref _email, null);
        ClearStorage();
        return Task.CompletedTask;
    }

    public async Task<bool> RestoreSessionAsync()
    {
        try
        {
            var token = await SecureStorage.Default.GetAsync(TokenKey);
            var email = await SecureStorage.Default.GetAsync(EmailKey);
            var expires = await SecureStorage.Default.GetAsync(ExpiresKey);
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(email)
                && DateTimeOffset.TryParse(expires, CultureInfo.InvariantCulture, DateTimeStyles.None, out var expiresAt)
                && expiresAt > DateTimeOffset.UtcNow.AddMinutes(1))
            {
                Volatile.Write(ref _email, email);
                return true;
            }
        }
        catch (Exception)
        {
            // SecureStorage puede fallar si Android cambió las llaves del Keystore: se pide login.
        }
        ClearStorage();
        return false;
    }

    public void EndExpiredSession()
    {
        // Varias llamadas pueden recibir 401 a la vez; solo la primera avisa.
        if (Interlocked.Exchange(ref _email, null) is null) return;
        ClearStorage();
        SessionExpired?.Invoke(this, EventArgs.Empty);
    }

    static void ClearStorage()
    {
        SecureStorage.Default.Remove(TokenKey);
        SecureStorage.Default.Remove(EmailKey);
        SecureStorage.Default.Remove(ExpiresKey);
    }

    async Task<OperationResult> SignInAsync(string path, string email, string password)
    {
        try
        {
            using var response = await http.PostAsJsonAsync(path, new { email = email.Trim(), password });
            if (!response.IsSuccessStatusCode) return OperationResult.Fail(await ErrorAsync(response));

            var auth = (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
            await SecureStorage.Default.SetAsync(TokenKey, auth.Token);
            await SecureStorage.Default.SetAsync(EmailKey, auth.Email);
            await SecureStorage.Default.SetAsync(ExpiresKey, auth.ExpiresAt.ToString("O", CultureInfo.InvariantCulture));
            Volatile.Write(ref _email, auth.Email);
            return OperationResult.Success;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return OperationResult.Fail("No se pudo conectar con el servidor. Revise su conexión.");
        }
    }

    /// <summary>La API manda el mensaje para el usuario en "detail" (ProblemDetails, contrato §1).</summary>
    static async Task<string> ErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.TooManyRequests) return "Demasiados intentos. Espere un minuto.";
        try
        {
            return (await response.Content.ReadFromJsonAsync<Problem>())?.Detail ?? GenericError;
        }
        catch (Exception)
        {
            return GenericError; // cuerpo vacío o que no es JSON
        }
    }

    const string GenericError = "No se pudo completar la solicitud. Intente de nuevo.";

    sealed record AuthResponse(string Token, string Email, DateTimeOffset ExpiresAt);

    sealed record Problem(string? Detail);
}
