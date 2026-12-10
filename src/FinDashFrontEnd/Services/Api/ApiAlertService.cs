using System.Net;
using FinDashFrontEnd.Helpers;
using FinDashFrontEnd.Models;
using FinDashFrontEnd.Services.Notifications;

namespace FinDashFrontEnd.Services.Api;

public sealed class ApiAlertService(ApiClient api, IMarketService market, ILocalNotifier notifier, ISettingsService settings) : IAlertService
{
    readonly SemaphoreSlim _firedLock = new(1, 1);

    public async Task<IReadOnlyList<PriceAlert>> GetAlertsAsync() =>
        await api.GetAsync<List<PriceAlert>>("api/alerts");

    public async Task<IReadOnlyList<AlertEvent>> GetFiredAsync()
    {
        await _firedLock.WaitAsync();
        try
        {
            var events = await api.GetAsync<List<FiredEvent>>("api/alerts/events");
            var pending = events.Where(e => e.DeliveredAt is null).ToList();
            if (pending.Count > 0)
            {
                foreach (var e in pending) Notify(e);
                AlertSignals.RaiseFired();
                await api.SendAsync(HttpMethod.Post, "api/alerts/events/delivered", new DeliveredInput(pending.Select(e => e.Id).ToList()));
            }
            return events.Select(e => e.ToModel()).ToList();
        }
        finally
        {
            _firedLock.Release();
        }
    }

    public async Task<PriceAlert?> GetAsync(Guid id)
    {
        try
        {
            return await api.GetAsync<PriceAlert>($"api/alerts/{id}");
        }
        catch (ApiException ex) when (ex.Status == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<OperationResult> SaveAsync(PriceAlert alert)
    {
        if (settings.SimulateOffline) return OperationResult.Fail("Sin conexión. Intente de nuevo cuando vuelva el internet.");

        try
        {
            await api.SendAsync(HttpMethod.Put, $"api/alerts/{alert.Id}", alert);
            return OperationResult.Success;
        }
        catch (ApiException ex)
        {
            return OperationResult.Fail(ex.Message);
        }
    }

    public Task DeleteAsync(Guid id) => api.SendAsync(HttpMethod.Delete, $"api/alerts/{id}");

    public async Task SetActiveAsync(Guid id, bool active)
    {
        try
        {
            await api.SendAsync(HttpMethod.Patch, $"api/alerts/{id}/active", new ActiveInput(active));
        }
        catch (ApiException)
        {
        }
    }

    void Notify(FiredEvent e)
    {
        var name = market.GetAsset(e.AssetId)?.ShortName ?? e.AssetId;
        var verb = e.Condition == AlertCondition.Above ? "subió de" : "bajó de";
        notifier.Show(e.Id.GetHashCode(), $"{name} {verb} {Fmt.Price(e.Threshold, e.Currency)}", $"Precio actual: {Fmt.Price(e.PriceAtTrigger, e.Currency)}", e.AssetId);
    }

    sealed record FiredEvent(
        Guid Id,
        Guid AlertId,
        string AssetId,
        AlertCondition Condition,
        decimal Threshold,
        Currency Currency,
        decimal PriceAtTrigger,
        DateTimeOffset TriggeredAt,
        DateTimeOffset? DeliveredAt)
    {
        public AlertEvent ToModel() => new(Id, AlertId, AssetId, Condition, Threshold, Currency, PriceAtTrigger, TriggeredAt);
    }

    sealed record DeliveredInput(IReadOnlyList<Guid> Ids);

    sealed record ActiveInput(bool IsActive);
}
