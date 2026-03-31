using System.Windows;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة البحث والتتبع
/// </summary>
public partial class SearchWindow : Window
{
    private List<Models.Receipt> _allReceipts;
    private List<Models.Receipt> _filteredReceipts;

    public SearchWindow()
    {
        InitializeComponent();
        LoadReceipts();
        SetupColumns();
    }

    private void LoadReceipts()
    {
        try
        {
            _allReceipts = App.Database.GetAllReceipts();
            _filteredReceipts = _allReceipts;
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
        dataGridReceipts.Columns.Clear();
        
        // إضافة الأعمدة يدوياً
        var colReceiptNum = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "رقم السند",
            Binding = new System.Windows.Data.Binding("ReceiptNumber"),
            Width = new System.Windows.GridLength(120)
        };
        dataGridReceipts.Columns.Add(colReceiptNum);

        var colCustomer = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "العميل",
            Binding = new System.Windows.Data.Binding("Customer.Name"),
            Width = new System.Windows.GridLength(150)
        };
        dataGridReceipts.Columns.Add(colCustomer);

        var colType = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "النوع",
            Binding = new System.Windows.Data.Binding("BusinessType"),
            Width = new System.Windows.GridLength(100)
        };
        dataGridReceipts.Columns.Add(colType);

        var colStatus = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "الحالة",
            Binding = new System.Windows.Data.Binding("Status"),
            Width = new System.Windows.GridLength(100)
        };
        dataGridReceipts.Columns.Add(colStatus);

        var colDate = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "التاريخ",
            Binding = new System.Windows.Data.Binding("CreatedAt"),
            Width = new System.Windows.GridLength(120),
            Binding = new System.Windows.Data.Binding("CreatedAt") 
            { 
                StringFormat = "yyyy-MM-dd HH:mm" 
            }
        };
        dataGridReceipts.Columns.Add(colDate);

        var colPrice = new System.Windows.Controls.DataGridTextColumn
        {
            Header = "السعر",
            Binding = new System.Windows.Data.Binding("FinalPrice"),
            Width = new System.Windows.GridLength(80),
            Binding = new System.Windows.Data.Binding("FinalPrice")
            {
                StringFormat = "F2"
            }
        };
        dataGridReceipts.Columns.Add(colPrice);
    }

    private void UpdateDataGrid()
    {
        dataGridReceipts.ItemsSource = null;
        dataGridReceipts.ItemsSource = _filteredReceipts;
        
        lblCount.Content = $"عدد النتائج: {_filteredReceipts.Count}";
    }

    private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        var searchText = txtSearch.Text.Trim().ToLower();
        
        if (string.IsNullOrEmpty(searchText))
        {
            _filteredReceipts = _allReceipts;
        }
        else
        {
            _filteredReceipts = _allReceipts.Where(r =>
                r.ReceiptNumber.ToLower().Contains(searchText) ||
                (r.Customer?.Name?.ToLower().Contains(searchText) ?? false) ||
                (r.Customer?.Phone?.Contains(searchText) ?? false) ||
                r.ServiceType.ToLower().Contains(searchText) ||
                r.Description.ToLower().Contains(searchText)
            ).ToList();
        }
        
        UpdateDataGrid();
    }

    private void cmbStatusFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (cmbStatusFilter.SelectedItem == null) return;
        
        var selectedStatus = cmbStatusFilter.SelectedItem.ToString();
        
        if (selectedStatus == "الكل")
        {
            _filteredReceipts = _allReceipts;
        }
        else
        {
            Models.ReceiptStatus status;
            if (Enum.TryParse(selectedStatus.Replace(" ", ""), out status))
            {
                _filteredReceipts = _allReceipts.Where(r => r.Status == status).ToList();
            }
        }
        
        UpdateDataGrid();
    }

    private void btnRefresh_Click(object sender, RoutedEventArgs e)
    {
        LoadReceipts();
        txtSearch.Text = "";
        cmbStatusFilter.SelectedIndex = 0;
    }

    private void btnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void btnUpdateStatus_Click(object sender, RoutedEventArgs e)
    {
        if (dataGridReceipts.SelectedItem is not Models.Receipt selectedReceipt)
        {
            MessageBox.Show("الرجاء اختيار سند لتحديث حالته", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var statusWindow = new UpdateStatusWindow(selectedReceipt);
        if (statusWindow.ShowDialog() == true)
        {
            LoadReceipts(); // إعادة تحميل البيانات
        }
    }
}
