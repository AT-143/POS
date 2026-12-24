using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class ExpenseTrackerViewModel : ViewModelBase
{
    private readonly ILocalExpenseStore _store;
    private readonly IBranchExpenseClient _branchExpense;
    private readonly ICloudExpenseClient _cloudExpense;
    private readonly ICloudExpenseSyncService _cloudExpenseSync;
    private readonly IApiSession _session;
    private readonly DesktopOptions _options;

    public ExpenseTrackerViewModel(
        ILocalExpenseStore store,
        IBranchExpenseClient branchExpense,
        ICloudExpenseClient cloudExpense,
        ICloudExpenseSyncService cloudExpenseSync,
        IApiSession session,
        IOptions<DesktopOptions> options)
    {
        _store = store;
        _branchExpense = branchExpense;
        _cloudExpense = cloudExpense;
        _cloudExpenseSync = cloudExpenseSync;
        _session = session;
        _options = options.Value;
        Categories = RestaurantExpenseCategories.All;
        SelectedCategory = Categories[0];
        _ = RefreshAsync();
    }

    public IReadOnlyList<string> Categories { get; }

    public ObservableCollection<ExpenseListItem> Entries { get; } = [];

    public ObservableCollection<CategoryTotalItem> CategoryTotals { get; } = [];

    [ObservableProperty]
    private ExpensePeriodTab _selectedPeriodTab = ExpensePeriodTab.Daily;

    [ObservableProperty]
    private DateTime? _anchorDate = DateTime.Today;

    [ObservableProperty]
    private string _selectedCategory = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private string _newAmountText = string.Empty;

    [ObservableProperty]
    private string _newVendor = string.Empty;

    [ObservableProperty]
    private DateTime? _newExpenseDate = DateTime.Today;

    [ObservableProperty]
    private string _periodLabel = string.Empty;

    [ObservableProperty]
    private decimal _periodTotal;

    [ObservableProperty]
    private int _entryCount;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public string PeriodEntriesTitle => SelectedPeriodTab switch
    {
        ExpensePeriodTab.Weekly => "Expenses in this week",
        ExpensePeriodTab.Monthly => "Expenses in this month",
        _ => "Expenses on this day",
    };

    public string ExpenseDateFieldLabel => SelectedPeriodTab switch
    {
        ExpensePeriodTab.Weekly => "Expense date (in this week)",
        ExpensePeriodTab.Monthly => "Expense date (in this month)",
        _ => "Expense date",
    };

    partial void OnSelectedPeriodTabChanged(ExpensePeriodTab value)
    {
        OnPropertyChanged(nameof(PeriodEntriesTitle));
        OnPropertyChanged(nameof(ExpenseDateFieldLabel));
        AlignNewExpenseDateToView();
        _ = RefreshAsync();
    }

    partial void OnAnchorDateChanged(DateTime? value)
    {
        AlignNewExpenseDateToView();
        _ = RefreshAsync();
    }

    private void AlignNewExpenseDateToView()
    {
        NewExpenseDate = AnchorDate ?? DateTime.Today;
    }

    private ExpensePeriodRange GetCurrentRange() => SelectedPeriodTab switch
    {
        ExpensePeriodTab.Weekly => ExpensePeriodRangeCalculator.ForWeekly(AnchorDate),
        ExpensePeriodTab.Monthly => ExpensePeriodRangeCalculator.ForMonthly(AnchorDate),
        _ => ExpensePeriodRangeCalculator.ForDaily(AnchorDate),
    };

    [RelayCommand]
    private void SetPeriodTab(string tab)
    {
        if (Enum.TryParse<ExpensePeriodTab>(tab, out var parsed))
        {
            SelectedPeriodTab = parsed;
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        var range = GetCurrentRange();
        PeriodLabel = range.Label;

        var rows = await _store.ListBetweenLocalDatesAsync(range.StartLocalDate, range.EndLocalDateInclusive).ConfigureAwait(true);
        BindEntries(rows);

        try
        {
            await PushUnsyncedAsync().ConfigureAwait(true);
        }
        catch
        {
            if (EntryCount > 0)
            {
                StatusMessage = $"{EntryCount} expense(s) on this PC · sync paused (restart APIs if needed).";
            }
        }
    }

    private void BindEntries(IReadOnlyList<ExpenseRecord> rows)
    {
        Entries.Clear();
        CategoryTotals.Clear();
        foreach (var group in rows.GroupBy(row => row.Category).OrderByDescending(g => g.Sum(r => r.Amount)))
        {
            CategoryTotals.Add(new CategoryTotalItem(group.Key, group.Sum(r => r.Amount)));
        }

        foreach (var row in rows)
        {
            Entries.Add(ExpenseListItem.FromRecord(row));
        }

        PeriodTotal = rows.Sum(row => row.Amount);
        EntryCount = rows.Count;
        StatusMessage = EntryCount == 0
            ? PeriodEntriesTitle switch
            {
                "Expenses in this week" => "No expenses this week — add one below (use a date in the week shown).",
                "Expenses in this month" => "No expenses this month — add one below (use a date in the month shown).",
                _ => "No expenses on this day — add one below.",
            }
            : $"{EntryCount} in {PeriodLabel.ToLowerInvariant()} · Neon sync when cloud is online.";
    }

    [RelayCommand]
    private async Task AddExpenseAsync()
    {
        if (!decimal.TryParse(NewAmountText, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount)
            && !decimal.TryParse(NewAmountText, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
        {
            StatusMessage = "Enter a valid amount.";
            return;
        }

        if (amount <= 0)
        {
            StatusMessage = "Amount must be greater than zero.";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewDescription))
        {
            StatusMessage = "Add a short description (e.g. 20kg onions).";
            return;
        }

        var category = string.IsNullOrWhiteSpace(SelectedCategory) ? "Other" : SelectedCategory.Trim();
        var localDate = NewExpenseDate ?? DateTime.Today;
        var range = GetCurrentRange();
        var expenseLocalDate = DateOnly.FromDateTime(localDate.Date);
        if (!ExpensePeriodRangeCalculator.ContainsLocalDate(range, expenseLocalDate))
        {
            StatusMessage = SelectedPeriodTab switch
            {
                ExpensePeriodTab.Weekly =>
                    $"Pick an expense date between {range.StartLocalDate:dd MMM} and {range.EndLocalDateInclusive:dd MMM yyyy} for this week.",
                ExpensePeriodTab.Monthly =>
                    $"Pick an expense date in {range.StartLocalDate:MMMM yyyy} for this month.",
                _ => $"Pick {range.StartLocalDate:dd MMM yyyy} (or change view date) for daily tracking.",
            };
            return;
        }

        var expenseUtc = ExpensePeriodRangeCalculator.ToLocalCalendarMidnight(localDate);

        var record = new ExpenseRecord
        {
            Id = Guid.NewGuid(),
            Category = category,
            Description = NewDescription.Trim(),
            Amount = Math.Round(amount, 2),
            ExpenseDateUtc = expenseUtc,
            Vendor = string.IsNullOrWhiteSpace(NewVendor) ? null : NewVendor.Trim(),
        };

        await _store.AddAsync(record).ConfigureAwait(true);

        var syncedCloud = false;
        var syncedBranch = false;
        if (_session.IsAuthenticated)
        {
            if (_options.UseCloudMenuAndBills)
            {
                syncedCloud = await _cloudExpense.PushAsync(record).ConfigureAwait(true);
                if (syncedCloud)
                {
                    await _store.MarkSyncedToCloudAsync(record.Id).ConfigureAwait(true);
                }
            }

            syncedBranch = await _branchExpense.PushAsync(record).ConfigureAwait(true);
            if (syncedBranch)
            {
                await _store.MarkSyncedToBranchAsync(record.Id).ConfigureAwait(true);
            }
        }

        NewDescription = string.Empty;
        NewAmountText = string.Empty;
        NewVendor = string.Empty;
        StatusMessage = BuildSaveStatus(syncedCloud, syncedBranch, record.Amount);
        await RefreshAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task DeleteExpenseAsync(ExpenseListItem? item)
    {
        if (item is null)
        {
            return;
        }

        await _store.DeleteAsync(item.Id).ConfigureAwait(true);
        if (_session.IsAuthenticated)
        {
            if (_options.UseCloudMenuAndBills)
            {
                await _cloudExpense.DeleteAsync(item.Id).ConfigureAwait(true);
            }

            await _branchExpense.DeleteAsync(item.Id).ConfigureAwait(true);
        }

        StatusMessage = "Expense removed.";
        await RefreshAsync().ConfigureAwait(true);
    }

    private async Task PushUnsyncedAsync()
    {
        if (!_session.IsAuthenticated)
        {
            return;
        }

        if (_options.UseCloudMenuAndBills)
        {
            await _cloudExpenseSync.PushUnsyncedAsync().ConfigureAwait(true);
        }

        var pendingBranch = await _store.ListUnsyncedToBranchAsync(20).ConfigureAwait(true);
        foreach (var record in pendingBranch)
        {
            if (await _branchExpense.PushAsync(record).ConfigureAwait(true))
            {
                await _store.MarkSyncedToBranchAsync(record.Id).ConfigureAwait(true);
            }
        }
    }

    private static string BuildSaveStatus(bool syncedCloud, bool syncedBranch, decimal amount)
    {
        return (syncedCloud, syncedBranch) switch
        {
            (true, true) => $"Saved locally + Neon + branch — ₹{amount:N2}.",
            (true, false) => $"Saved locally + Neon — ₹{amount:N2}. Branch sync when port 5030 is up.",
            (false, true) => $"Saved locally + branch — ₹{amount:N2}. Neon sync when cloud is reachable.",
            _ => $"Saved on this PC — ₹{amount:N2}. Syncs when signed in and online.",
        };
    }
}

public sealed record CategoryTotalItem(string Category, decimal Total);