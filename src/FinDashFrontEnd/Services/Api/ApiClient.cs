using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FinDashFrontEnd.Services.Api;

public sealed class ApiException(string message, HttpStatusCode? status = null) : Exception(message)
{
    public HttpStatusCode? Status { get; } = status;
}

public sealed class ApiClient(HttpClient http, IAuthService auth)
{
    const string NetworkError = "No se pudo conectar con el servidor. Revise su conexión.";
    const string GenericError = "No se pudo completar la solicitud. Intente de nuevo.";

    public static JsonSerializerOptions Json { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task<T> GetAsync<T>(string path)
    {
        using var response = await ExecuteAsync(HttpMethod.Get, path, null);
        return await ReadAsync<T>(response);
    }

    public async Task SendAsync(HttpMethod method, string path, object? body = null)
    {
        using var response = await ExecuteAsync(method, path, body);
    }

    async Task<HttpResponseMessage> ExecuteAsync(HttpMethod method, string path, object? body)
    {
        using var request = new HttpRequestMessage(method, path);
        var token = await SecureStorage.Default.GetAsync(ApiAuthService.TokenKey);
        if (!string.IsNullOrEmpty(token)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) request.Content = JsonContent.Create(body, body.GetType(), options: Json);

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ApiException(NetworkError);
        }

        if (response.IsSuccessStatusCode) return response;

        // Token vencido o inválido: se cierra la sesión y la app vuelve al login. Solo si el token
        // rechazado sigue siendo el guardado (no uno viejo de antes de volver a iniciar sesión).
        if (response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrEmpty(token)
            && await SecureStorage.Default.GetAsync(ApiAuthService.TokenKey) == token)
            auth.EndExpiredSession();

        using (response)
        {
            throw new ApiException(await ErrorAsync(response), response.StatusCode);
        }
    }

    static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        try
        {
            return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        catch (JsonException)
        {
            throw new ApiException(GenericError, response.StatusCode);
        }
    }

    static async Task<string> ErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized) return "Su sesión expiró. Inicie sesión de nuevo.";
        if (response.StatusCode == HttpStatusCode.TooManyRequests) return "Demasiadas solicitudes. Espere un minuto.";
        try
        {
            return (await response.Content.ReadFromJsonAsync<Problem>(Json))?.Detail ?? GenericError;
        }
        catch (Exception)
        {
            return GenericError;
        }
    }

    sealed record Problem(string? Detail);
}

public static class LocalCache
{
    public static void Save<T>(string key, T value) =>
        Preferences.Default.Set(key, JsonSerializer.Serialize(value, ApiClient.Json));

    public static T? Load<T>(string key)
    {
        var json = Preferences.Default.Get(key, string.Empty);
        if (json.Length == 0) return default;
        try
        {
            return JsonSerializer.Deserialize<T>(json, ApiClient.Json);
        }
        catch (JsonException)
        {
            return default;
        }
    }
}
