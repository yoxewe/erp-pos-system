using System.Windows;
using System.Collections.Generic;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة إدارة العملاء
/// </summary>
public partial class CustomersWindow : Window
{
    private List<Customer> _customers;

    public CustomersWindow()
    {
        InitializeComponent();
        LoadCustomers();
        SetupColumns();
    }

    private void LoadCustomers()
    {
        try
        {
            _customers = App.Database.GetAllCustomers();
            UpdateDataGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SetupColumns()
    {
        dataGridCustomers.Columns.Clear();
        
        var colName = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "الاسم",
            Binding = new System.Windows.Data.Binding("Name"),
            Width = new System.Windows.GridLength(200)
        };
        dataGridCustomers.Columns.Add(colName);

        var colPhone = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "الهاتف",
            Binding = new System.Windows.Data.Binding("Phone"),
            Width = new System.GridLength(150)
        };
        dataGridCustomers.Columns.Add(colPhone);

        var colType = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "النوع",
            Binding = new System.Windows.Data.Binding("Type"),
            Width = new System.Windows.GridLength(100)
        };
        dataGridCustomers.Columns.Add(colType);

        var colVisits = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "عدد الزيارات",
            Binding = new System.Windows.Data.Binding("VisitsCount"),
            Width = new System.Windows.GridLength(100)
        };
        dataGridCustomers.Columns.Add(colVisits);

        var colTotal = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "إجمالي الصرف",
            Binding = new System.Windows.Data.Binding("TotalSpent"),
            Width = new System.Windows.GridLength(120),
            Binding = new System.Windows.Data.Binding("TotalSpent")
            {
                StringFormat = "F2"
            }
        };
        dataGridCustomers.Columns.Add(colTotal);

        var colDate = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "تاريخ التسجيل",
            Binding = new System.Windows.Data.Binding("CreatedAt"),
            Width = new System.Windows.GridLength(130),
            Binding = new System.Windows.Data.Binding("CreatedAt")
            {
                StringFormat = "yyyy-MM-dd"
            }
        };
        dataGridCustomers.Columns.Add(colDate);
    }

    private void UpdateDataGrid()
    {
        dataGridCustomers.ItemsSource = null;
        dataGridCustomers.ItemsSource = _customers;
        
        lblCount.Content = $"عدد العملاء: {_customers.Count}";
    }

    private void btnAdd_Click(object sender, RoutedEventArgs e)
    {
        var addWindow = new AddCustomerWindow();
        if (addWindow.ShowDialog() == true)
        {
            LoadCustomers();
        }
    }

    private void btnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (dataGridCustomers.SelectedItem is not Customer selectedCustomer)
        {
            MessageBox.Show("الرجاء اختيار عميل للتعديل", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var editWindow = new EditCustomerWindow(selectedCustomer);
        if (editWindow.ShowDialog() == true)
        {
            LoadCustomers();
        }
    }

    private void btnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dataGridCustomers.SelectedItem is not Customer selectedCustomer)
        {
            MessageBox.Show("الرجاء اختيار عميل للحذف", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"هل أنت متأكد من حذف العميل \"{selectedCustomer.Name}\"؟\n\nتحذير: سيتم حذف جميع سجلات هذا العميل!",
            "تأكيد الحذف",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        // TODO: Implement delete functionality
        MessageBox.Show("ميزة الحذف قيد التطوير", "تنبيه", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void btnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        var searchText = txtSearch.Text.Trim().ToLower();
        
        if (string.IsNullOrEmpty(searchText))
        {
            UpdateDataGrid();
        }
        else
        {
            var filtered = _customers.Where(c =>
                c.Name.ToLower().Contains(searchText) ||
                c.Phone.Contains(searchText)
            ).ToList();
            
            dataGridCustomers.ItemsSource = null;
            dataGridCustomers.ItemsSource = filtered;
            lblCount.Content = $"عدد النتائج: {filtered.Count}";
        }
    }
}

// نافذة تعديل العميل (مبسطة)
public partial class EditCustomerWindow : Window
{
    private readonly Customer _customer;

    public EditCustomerWindow(Customer customer)
    {
        InitializeComponent();
        _customer = customer;
        LoadData();
    }

    private void LoadData()
    {
        Title = "✏️ تعديل بيانات العميل";
        // TODO: Load customer data into form fields
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Save changes
        DialogResult = true;
        Close();
    }

    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
