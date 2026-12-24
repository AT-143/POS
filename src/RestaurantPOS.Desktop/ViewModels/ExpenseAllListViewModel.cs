using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class ExpenseAllListViewModel : ViewModelBase
{
    public const int PageSize = 20;

    private readonly ILocalExpenseStore _store;
    private readonly IBranchExpenseClient _branchExpense;
    private readonly ICloudExpenseClient _cloudExpense;
    private readonly IApiSession _session;
    private readonly DesktopOptions _options;

    public ExpenseAllListViewModel(
        ILocalExpenseStore store,
        IBranchExpenseClient branchExpense,
        ICloudExpenseClient cloudExpense,
        IApiSession session,
        IOptions<DesktopOptions> options)
    {
        _store = store;
        _branchExpense = branchExpense;
        _cloudExpense = cloudExpense;
        _session = session;
        _options = options.Value;
        _ = LoadPageAsync();
    }

    public ObservableCollection<ExpenseListItem> Items { get; } = [];

    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _totalPages = 1;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private string _pageSummary = string.Empty;

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    partial void OnCurrentPageChanged(int value) => _ = LoadPageAsync();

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
        await LoadPageAsync().ConfigureAwait(true);
    }

    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private void GoToPreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void GoToNextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
        }
    }

    private bool CanGoPrevious() => CurrentPage > 1;

    private bool CanGoNext() => CurrentPage < TotalPages;

    private async Task LoadPageAsync()
    {
        TotalCount = await _store.CountAllAsync().ConfigureAwait(true);
        TotalPages = Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

        if (CurrentPage > TotalPages)
        {
            CurrentPage = TotalPages;
            return;
        }

        if (CurrentPage < 1)
        {
            CurrentPage = 1;
            return;
        }

        var rows = await _store.ListPagedAsync(CurrentPage - 1, PageSize).ConfigureAwait(true);
        Items.Clear();
        foreach (var row in rows)
        {
            Items.Add(ExpenseListItem.FromRecord(row));
        }

        IsEmpty = TotalCount == 0;
        PageSummary = TotalCount == 0
            ? "No expenses saved on this PC yet."
            : $"Page {CurrentPage} of {TotalPages} · {TotalCount} total · 20 per page";

        GoToPreviousPageCommand.NotifyCanExecuteChanged();
        GoToNextPageCommand.NotifyCanExecuteChanged();
    }
}