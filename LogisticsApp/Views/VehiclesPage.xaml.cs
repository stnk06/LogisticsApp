using System;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using LogisticsApp.Models.Enums;
using LogisticsApp.ViewModels;

namespace LogisticsApp.Views;

public partial class VehiclesPage : UserControl
{
    public VehiclesPage()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is VehiclesViewModel vm)
            {
                vm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VehiclesViewModel.HighlightText))
        {
            var vm = (VehiclesViewModel)sender;
            if (string.IsNullOrWhiteSpace(vm.HighlightText)) return;

            var match = vm.Vehicles.FirstOrDefault(v =>
                (v.RegNumber != null && v.RegNumber.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                (v.Model != null && v.Model.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                (v.VIN != null && v.VIN.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)));

            if (match != null)
            {
                VehiclesDataGrid.ScrollIntoView(match);
                vm.SelectedVehicle = match;
            }
        }
    }
}

public class VehicleStatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is VehicleStatus status)
        {
            return status switch
            {
                VehicleStatus.Active => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                VehicleStatus.InService => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                VehicleStatus.Inactive => new SolidColorBrush(Color.FromRgb(158, 158, 158)),
                VehicleStatus.Decommissioned => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                _ => Brushes.Gray
            };
        }
        return Brushes.Gray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}

public class VehicleStatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is VehicleStatus status)
        {
            return status switch
            {
                VehicleStatus.Active => "На линии",
                VehicleStatus.InService => "В ремонте / ТО",
                VehicleStatus.Inactive => "В резерве",
                VehicleStatus.Decommissioned => "Списан",
                _ => status.ToString()
            };
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}