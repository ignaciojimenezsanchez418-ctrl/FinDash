using System.Net;
using FinDashFrontEnd.Models;

namespace FinDashFrontEnd.Services.Api;

public sealed class ApiMarketService(ApiClient api, ISettingsService settings) : IMarketService
{
    const string AssetsKey = "cache_assets";
    const string SnapshotKey = "cache_snapshot";
    const string WatchlistKey = "cache_watchlist";

    List<Asset> _assets = LocalCache.Load<List<Asset>>(AssetsKey) ?? [];
    bool _catalogLoaded;

    public IReadOnlyList<Asset> Assets => _assets;

    public Asset? GetAsset(string id) => _assets.FirstOrDefault(a => a.Id == id);

    public async Task<MarketSnapshot> GetSnapshotAsync(bool forceRefresh = false)
    {
        if (settings.SimulateOffline)
            return CachedSnapshot() ?? throw new ApiException("Sin conexión y sin datos guardados.");

        try
        {
            await EnsureCatalogAsync();
            var snapshot = await api.GetAsync<MarketSnapshot>("api/market/snapshot");
            LocalCache.Save(SnapshotKey, snapshot);
            return snapshot;
        }
        catch (ApiException ex) when (ex.Status != HttpStatusCode.Unauthorized && CachedSnapshot() is { } cached)
        {
            return cached;
        }
    }

    public async Task<IReadOnlyList<Asset>> SearchAsync(string query)
    {
        var q = query.Trim();
        if (q.Length == 0)
        {
            await EnsureCatalogAsync();
            return _assets;
        }
        return await api.GetAsync<List<Asset>>($"api/assets/search?q={Uri.EscapeDataString(q)}");
    }

    public async Task<IReadOnlyList<PricePoint>> GetHistoryAsync(string assetId, ChartRange range) =>
        await api.GetAsync<List<PricePoint>>($"api/market/history/{Uri.EscapeDataString(assetId)}?range={range}");

    public async Task<IReadOnlyList<string>> GetWatchlistAsync()
    {
        if (settings.SimulateOffline) return LocalCache.Load<List<string>>(WatchlistKey) ?? [];

        try
        {
            var list = await api.GetAsync<List<string>>("api/watchlist");
            LocalCache.Save(WatchlistKey, list);
            return list;
        }
        catch (ApiException ex) when (ex.Status != HttpStatusCode.Unauthorized && LocalCache.Load<List<string>>(WatchlistKey) is { } cached)
        {
            return cached;
        }
    }

    public Task AddToWatchlistAsync(string assetId) =>
        api.SendAsync(HttpMethod.Put, $"api/watchlist/{Uri.EscapeDataString(assetId)}");

    public Task RemoveFromWatchlistAsync(string assetId) =>
        api.SendAsync(HttpMethod.Delete, $"api/watchlist/{Uri.EscapeDataString(assetId)}");

    async Task EnsureCatalogAsync()
    {
        if (_catalogLoaded && _assets.Count > 0) return;
        _assets = await api.GetAsync<List<Asset>>("api/assets");
        LocalCache.Save(AssetsKey, _assets);
        _catalogLoaded = true;
    }

    MarketSnapshot? CachedSnapshot() =>
        LocalCache.Load<MarketSnapshot>(SnapshotKey) is { } s ? s with { IsOffline = true } : null;
}
