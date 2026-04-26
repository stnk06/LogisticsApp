using System;
using System.Linq;
using System.Windows.Controls;
using LogisticsApp.ViewModels;

namespace LogisticsApp.Views;

public partial class WaybillsPage : UserControl
{
    public WaybillsPage()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is WaybillsViewModel vm)
            {
                vm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(WaybillsViewModel.HighlightText))
        {
            var vm = (WaybillsViewModel)sender;
            if (string.IsNullOrWhiteSpace(vm.HighlightText)) return;

            var match = vm.Waybills.FirstOrDefault(w =>
                (w.VehicleRegNumber != null && w.VehicleRegNumber.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                (w.DriverFullName != null && w.DriverFullName.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                w.WaybillID.ToString().Contains(vm.HighlightText));

            if (match != null)
            {
                WaybillsDataGrid.ScrollIntoView(match);
                vm.SelectedWaybill = match;
            }
        }
    }
}