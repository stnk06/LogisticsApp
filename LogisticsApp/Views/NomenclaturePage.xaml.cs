using System;
using System.Linq;
using System.Windows.Controls;
using LogisticsApp.ViewModels;

namespace LogisticsApp.Views;

public partial class NomenclaturePage : UserControl
{
    public NomenclaturePage()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is NomenclatureViewModel vm)
            {
                vm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NomenclatureViewModel.SearchText))
        {
            var vm = (NomenclatureViewModel)sender;
            if (string.IsNullOrWhiteSpace(vm.SearchText)) return;

            var match = vm.Products.FirstOrDefault(p =>
                (p.Name != null && p.Name.Contains(vm.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                (p.SKU != null && p.SKU.Contains(vm.SearchText, StringComparison.OrdinalIgnoreCase)));

            if (match != null)
            {
                ProductsDataGrid.ScrollIntoView(match);
                vm.SelectedProduct = match;
            }
        }
    }
}