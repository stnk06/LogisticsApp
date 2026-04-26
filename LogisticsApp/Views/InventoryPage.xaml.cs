using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LogisticsApp.ViewModels;

namespace LogisticsApp.Views;

public partial class InventoryPage : UserControl
{
    public InventoryPage()
    {
        InitializeComponent();
        
        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is InventoryViewModel vm)
            {
                vm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InventoryViewModel.SearchQuery))
        {
            var vm = (InventoryViewModel)sender;
            if (string.IsNullOrWhiteSpace(vm.SearchQuery)) return;

            var match = vm.Stocks.FirstOrDefault(s => 
                s.ProductName.Contains(vm.SearchQuery, StringComparison.OrdinalIgnoreCase) || 
                s.SKU.Contains(vm.SearchQuery, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                StocksDataGrid.ScrollIntoView(match);
                vm.SelectedStockItem = match;
            }
        }
    }
}