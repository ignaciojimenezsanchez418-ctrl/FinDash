using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinDashFrontEnd.Helpers;
using FinDashFrontEnd.Models;
using FinDashFrontEnd.Services;
using FinDashFrontEnd.Theme;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;

namespace FinDashFrontEnd.ViewModels;

public sealed class TransactionRowViewModel
{
    public required string Symbol { get; init; }
    public required string Title { get; init; }
    public required string Subtitle { get; init; }
    public required string AmountText { get; init; }
    public bool IsBuy { get; init; }
    public bool ShowDivider { get; init; }
    public required ICommand OpenCommand { get; init; }
}

/// <summary>Una fila de la leyenda de la dona: color, nombre, monto y porcentaje.</summary>
public sealed class AllocationRowViewModel
{
    public required string Name { get; init; }
    public required string ValueText { get; init; }
    public required string PctText { get; init; }
    public required Color Color { get; init; }
}

public partial class PortfolioViewModel(IMarketService market, IPortfolioService portfolio, ISettingsService settings) : ViewModelBase
{
    // Máximo de porciones con nombre; desde la sexta posición se agrupan en "Otros".
    const int MaxSlices = 5;
    static readonly string[] SliceColorKeys = ["Series1Color", "Series2Color", "Series3Color", "Series4Color", "Series5Color"];

    public IList<string> TabOptions { get; } = ["Posiciones", "Movimientos"];

    public ObservableCollection<AssetRowViewModel> Holdings { get; } = [];
    public ObservableCollection<TransactionRowViewModel> Transactions { get; } = [];
    public ObservableCollection<AllocationRowViewModel> Allocation { get; } = [];

    [ObservableProperty] private ISeries[] allocationSeries = [];
    [ObservableProperty] private bool showAllocation;
    [ObservableProperty] private string allocationCountText = string.Empty;
    [ObservableProperty] private string allocationDescription = string.Empty;

    [ObservableProperty] private string valueText = string.Empty;
    [ObservableProperty] private string valueSecondaryText = string.Empty;
    [ObservableProperty] private string investedText = string.Empty;
    [ObservableProperty] private string pnlText = string.Empty;
    [ObservableProperty] private bool pnlPositive = true;

    [ObservableProperty] private int tabIndex;
    [ObservableProperty] private bool showHoldings = true;
    [ObservableProperty] private bool showTransactions;
    [ObservableProperty] private bool isEmpty;
    [ObservableProperty] private bool hasData;
    [ObservableProperty] private bool isRefreshing;
    [ObservableProperty] private bool isOffline;
    [ObservableProperty] private string offlineText = string.Empty;

    partial void OnTabIndexChanged(int value) => UpdateTabs();

    void UpdateTabs()
    {
        ShowHoldings = HasData && TabIndex == 0;
        ShowTransactions = HasData && TabIndex == 1;
        // Con un solo activo la dona sería un anillo entero: no aporta nada.
        ShowAllocation = ShowHoldings && Allocation.Count >= 2;
    }

    /// <summary>Dona de distribución (US-503): qué parte del valor actual está en cada activo.</summary>
    void BuildAllocation(PortfolioSummary summary, Currency cur, decimal fx)
    {
        Allocation.Clear();
        AllocationSeries = [];

        var holdings = summary.Holdings.Where(h => h.ValueCrc > 0).OrderByDescending(h => h.ValueCrc).ToList();
        var total = holdings.Sum(h => h.ValueCrc);
        if (holdings.Count == 0 || total <= 0) return;

        // Hasta 5 porciones con nombre; si hay más, las 4 mayores y el resto en "Otros".
        var named = holdings.Count <= MaxSlices ? holdings : holdings.Take(MaxSlices - 1).ToList();
        var slices = named
            .Select((h, i) => (Name: h.Asset.IsFx ? "Dólares" : h.Asset.Name, Crc: h.ValueCrc, ColorKey: SliceColorKeys[i]))
            .ToList();
        if (holdings.Count > MaxSlices)
            slices.Add(("Otros", holdings.Skip(MaxSlices - 1).Sum(h => h.ValueCrc), "SeriesOtherColor"));

        foreach (var s in slices)
        {
            Allocation.Add(new AllocationRowViewModel
            {
                Name = s.Name,
                ValueText = Fmt.Money(s.Crc, cur, fx),
                PctText = Share(s.Crc, total),
                Color = ThemeManager.Get(s.ColorKey),
            });
        }

        // El borde del color de la tarjeta deja una separación de 2 px entre porciones.
        var gap = ThemeManager.GetSk("SurfaceColor");
        AllocationSeries = slices
            .Select(s => (ISeries)new PieSeries<double>
            {
                Name = s.Name,
                Values = [(double)s.Crc],
                InnerRadius = 60,
                CornerRadius = 4,
                HoverPushout = 0,
                Fill = new SolidColorPaint(ThemeManager.GetSk(s.ColorKey)),
                Stroke = new SolidColorPaint(gap, 2),
            })
            .ToArray();

        AllocationCountText = holdings.Count.ToString(CultureInfo.InvariantCulture);
        AllocationDescription = "Distribución del portafolio: "
            + string.Join(", ", Allocation.Select(a => $"{a.Name} {a.PctText}"));
    }

    static string Share(decimal part, decimal total) =>
        (part / total * 100).ToString("0.0", Fmt.Nfi) + " %";

    public async Task LoadAsync(bool force = false)
    {
        try
        {
            var snapshot = await market.GetSnapshotAsync(force);
            var summary = await portfolio.GetSummaryAsync();
            var txs = await portfolio.GetTransactionsAsync();
            var cur = settings.BaseCurrency;
            var other = cur == Currency.CRC ? Currency.USD : Currency.CRC;
            var fx = summary.FxRate;

            ValueText = Fmt.Money(summary.ValueCrc, cur, fx);
            ValueSecondaryText = $"≈ {Fmt.Money(summary.ValueCrc, other, fx)} {other}";
            InvestedText = Fmt.Money(summary.InvestedCrc, cur, fx);
            PnlText = $"{Fmt.Arrow(summary.PnlCrc)} {Fmt.Money(summary.PnlCrc, cur, fx, signed: true)} · {Fmt.Pct(summary.PnlPct)}";
            PnlPositive = summary.PnlCrc >= 0;
            IsOffline = snapshot.IsOffline;
            OfflineText = $"Sin conexión · datos de {Fmt.Ago(snapshot.UpdatedAt)}";

            Holdings.Clear();
            for (var i = 0; i < summary.Holdings.Count; i++)
            {
                var h = summary.Holdings[i];
                var id = h.Asset.Id;
                Holdings.Add(new AssetRowViewModel
                {
                    Symbol = h.Asset.Symbol,
                    Name = h.Asset.IsFx ? "Dólares" : h.Asset.Name,
                    Subtitle = Fmt.Qty(h.Quantity, h.Asset),
                    ValueText = Fmt.Money(h.ValueCrc, cur, fx),
                    ChangeText = $"{Fmt.Arrow(h.PnlCrc)} {Fmt.Pct(h.PnlPct)}",
                    IsPositive = h.PnlCrc >= 0,
                    ShowDivider = i > 0,
                    OpenCommand = new AsyncRelayCommand(() => GoToAsync($"asset?id={id}")),
                });
            }
            BuildAllocation(summary, cur, fx);

            Transactions.Clear();
            for (var i = 0; i < txs.Count; i++)
            {
                var t = txs[i];
                var asset = market.GetAsset(t.AssetId);
                if (asset is null) continue;
                var total = t.Quantity * t.UnitPrice + (t.Type == TxType.Buy ? t.Fee : -t.Fee);
                var id = t.AssetId;
                Transactions.Add(new TransactionRowViewModel
                {
                    Symbol = asset.Symbol,
                    Title = $"{(t.Type == TxType.Buy ? "Compra" : "Venta")} · {asset.ShortName}",
                    Subtitle = $"{Fmt.Date(t.Date)} · {Fmt.Qty(t.Quantity, asset)}",
                    AmountText = Fmt.Amount(t.Type == TxType.Buy ? -total : total, t.PriceCurrency, signed: true),
                    IsBuy = t.Type == TxType.Buy,
                    ShowDivider = i > 0,
                    OpenCommand = new AsyncRelayCommand(() => GoToAsync($"asset?id={id}")),
                });
            }

            HasData = txs.Count > 0;
            IsEmpty = !HasData;
            UpdateTabs();
            ErrorMessage = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = "No se pudo cargar el portafolio. " + ex.Message;
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private Task RefreshAsync() => LoadAsync(force: true);

    [RelayCommand]
    private Task AddTransactionAsync() => GoToAsync("transaction");
}
