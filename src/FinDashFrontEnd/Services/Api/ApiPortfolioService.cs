using System.Net;
using FinDashFrontEnd.Models;

namespace FinDashFrontEnd.Services.Api;

public sealed class ApiPortfolioService(ApiClient api, IAuthService auth, ISettingsService settings) : IPortfolioService
{
    string SummaryKey => $"cache_summary_{auth.Email}";

    public async Task<PortfolioSummary> GetSummaryAsync()
    {
        if (settings.SimulateOffline)
            return LocalCache.Load<PortfolioSummary>(SummaryKey) ?? throw new ApiException("Sin conexión y sin datos guardados.");

        try
        {
            var summary = await api.GetAsync<PortfolioSummary>("api/portfolio/summary");
            LocalCache.Save(SummaryKey, summary);
            return summary;
        }
        catch (ApiException ex) when (ex.Status != HttpStatusCode.Unauthorized && LocalCache.Load<PortfolioSummary>(SummaryKey) is { } cached)
        {
            return cached;
        }
    }

    public async Task<IReadOnlyList<Transaction>> GetTransactionsAsync() =>
        await api.GetAsync<List<Transaction>>("api/portfolio/transactions");

    public Task<decimal> GetQuantityAsync(string assetId) =>
        api.GetAsync<decimal>($"api/portfolio/quantity/{Uri.EscapeDataString(assetId)}");

    public async Task<OperationResult> AddTransactionAsync(Transaction tx)
    {
        if (settings.SimulateOffline) return OperationResult.Fail("Sin conexión. Intente de nuevo cuando vuelva el internet.");

        try
        {
            await api.SendAsync(HttpMethod.Post, "api/portfolio/transactions", tx);
            return OperationResult.Success;
        }
        catch (ApiException ex)
        {
            return OperationResult.Fail(ex.Message);
        }
    }
}
