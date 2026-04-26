using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using LogisticsApp.Models;
using LogisticsApp.ViewModels;

namespace LogisticsApp.Views;

public partial class CustomersPage : UserControl
{
    public CustomersPage()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is CustomersViewModel vm)
            {
                vm.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CustomersViewModel.HighlightText))
        {
            var vm = (CustomersViewModel)sender;
            if (string.IsNullOrWhiteSpace(vm.HighlightText)) return;

            var match = vm.Customers.FirstOrDefault(c =>
                (c.Name != null && c.Name.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                (c.INN != null && c.INN.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                (c.Address != null && c.Address.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)) ||
                (c.KPP != null && c.KPP.Contains(vm.HighlightText, StringComparison.OrdinalIgnoreCase)));

            if (match != null)
            {
                CustomersDataGrid.ScrollIntoView(match);
                vm.SelectedCustomer = match;
            }
        }
    }
}

public class CustomerTypeToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is CustomerType type)
        {
            return type switch
            {
                CustomerType.LegalEntity => "Юр. лицо",
                CustomerType.Entrepreneur => "ИП",
                CustomerType.PhysicalPerson => "Физ. лицо",
                _ => "Неизвестно"
            };
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}

public class ContactWarningConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values == null || values.Length < 3) return Visibility.Visible;

        string phone = values[0] as string ?? string.Empty;
        string email = values[1] as string ?? string.Empty;
        string contactPerson = values[2] as string ?? string.Empty;

        bool isPhoneValid = !string.IsNullOrWhiteSpace(phone) && phone.Length >= 5;
        bool isEmailValid = !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");
        bool isContactPersonValid = !string.IsNullOrWhiteSpace(contactPerson);

        if ((!isPhoneValid && !isEmailValid) || !isContactPersonValid)
        {
            return Visibility.Visible;
        }

        return Visibility.Collapsed;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}