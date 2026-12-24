using System.Windows;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class ExpenseAllListWindow : Window
{
    public ExpenseAllListWindow(ExpenseAllListViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}