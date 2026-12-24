using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class BillingView
{
    private BillingViewModel? _viewModel;

    public BillingView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
        Loaded += (_, _) => FocusMenuSearch();
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.MenuSearchFocusRequested -= OnMenuSearchFocusRequested;
        }

        _viewModel = e.NewValue as BillingViewModel;
        if (_viewModel is not null)
        {
            _viewModel.MenuSearchFocusRequested += OnMenuSearchFocusRequested;
        }
    }

    private void OnMenuSearchFocusRequested() => FocusMenuSearch();

    private void FocusMenuSearch()
    {
        if (!IsVisible)
        {
            return;
        }

        Dispatcher.BeginInvoke(() =>
        {
            if (!IsLoaded)
            {
                return;
            }

            MenuSearchBox.Focus();
            Keyboard.Focus(MenuSearchBox);
            MenuSearchBox.CaretIndex = MenuSearchBox.Text?.Length ?? 0;
        }, DispatcherPriority.Input);
    }
}