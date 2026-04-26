using System;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using LogisticsApp.ViewModels;

namespace LogisticsApp.Views;

public partial class OrdersPage : UserControl
{
    public OrdersPage()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is OrdersViewModel vm)
            {
                vm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(OrdersViewModel.HighlightText))
        {
            var vm = (OrdersViewModel)sender;
            if (string.IsNullOrWhiteSpace(vm.HighlightText)) return;

            var match = vm.Orders.FirstOrDefault(o =>
                (o.CustomerName != null && o.CustomerName.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                o.OrderID.ToString().Contains(vm.HighlightText));

            if (match != null)
            {
                OrdersDataGrid.ScrollIntoView(match);
                vm.SelectedOrder = match;
            }
        }
    }
}

public class OrderStatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string status = value as string ?? "New";
        return status switch
        {
            "New" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
            "Planned" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
            "Delivered" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
            "Canceled" => new SolidColorBrush(Color.FromRgb(158, 158, 158)),
            _ => Brushes.Gray
        };
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}

public class OrderStatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string status = value as string ?? "";
        return status switch
        {
            "New" => "Новый",
            "Planned" => "В плане",
            "Delivered" => "Доставлен",
            "Canceled" => "Отменен",
            _ => status
        };
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}