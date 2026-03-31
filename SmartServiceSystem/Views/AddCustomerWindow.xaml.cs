using System.Windows;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة إضافة عميل جديد
/// </summary>
public partial class AddCustomerWindow : Window
{
    public Customer? NewCustomer { get; private set; }

    public AddCustomerWindow()
    {
        InitializeComponent();
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("الرجاء إدخال اسم العميل", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            MessageBox.Show("الرجاء إدخال رقم الهاتف", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        NewCustomer = new Customer
        {
            Name = txtName.Text,
            Phone = txtPhone.Text,
            Address = txtAddress.Text,
            Email = txtEmail.Text,
            Type = (CustomerType)cmbType.SelectedItem,
            CreatedAt = DateTime.Now
        };

        // حفظ في قاعدة البيانات
        var id = App.Database.SaveCustomer(NewCustomer);
        NewCustomer.Id = id;

        MessageBox.Show("تم إضافة العميل بنجاح", "تم", 
            MessageBoxButton.OK, MessageBoxImage.Success);

        DialogResult = true;
        Close();
    }

    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void NumberValidation(object sender, System.Windows.Input.TextCompositionEventArgs e)
    {
        e.Handled = !int.TryParse(e.Text, out _);
    }
}
