using System.Windows;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة إنشاء سند استلام جديد
/// </summary>
public partial class NewReceiptWindow : Window
{
    private readonly List<Customer> _customers;
    private Customer? _selectedCustomer;

    public NewReceiptWindow()
    {
        InitializeComponent();
        _customers = App.Database.GetAllCustomers();
        LoadBusinessTypes();
        LoadCustomers();
        GenerateQRCode();
    }

    private void LoadBusinessTypes()
    {
        cmbBusinessType.ItemsSource = Enum.GetValues(typeof(BusinessType));
        cmbBusinessType.SelectedIndex = (int)App.Settings.DefaultBusinessType;
    }

    private void LoadCustomers()
    {
        cmbCustomer.ItemsSource = _customers.Select(c => c.Name).ToList();
    }

    private void cmbCustomer_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (cmbCustomer.SelectedItem is string customerName)
        {
            _selectedCustomer = _customers.FirstOrDefault(c => c.Name == customerName);
            if (_selectedCustomer != null)
            {
                txtPhone.Text = _selectedCustomer.Phone;
                txtAddress.Text = _selectedCustomer.Address ?? "";
            }
        }
    }

    private void cmbBusinessType_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        UpdateFieldsByBusinessType();
    }

    private void UpdateFieldsByBusinessType()
    {
        if (cmbBusinessType.SelectedItem is not BusinessType businessType) return;

        // تحديث الحقول حسب نوع النشاط
        switch (businessType)
        {
            case BusinessType.Maintenance:
                lblServiceType.Content = "نوع الجهاز:";
                lblDescription.Content = "وصف العطل:";
                txtServiceType.ToolTip = "مثال: هاتف، لابتوب، ثلاجة...";
                break;

            case BusinessType.PrintingPress:
                lblServiceType.Content = "نوع الطلب:";
                lblDescription.Content = "تفاصيل الطباعة:";
                txtServiceType.ToolTip = "مثال: كروت، بروشورات، كتب...";
                break;

            case BusinessType.Deposits:
                lblServiceType.Content = "نوع الأمانة:";
                lblDescription.Content = "وصف الأمانة:";
                txtServiceType.ToolTip = "مثال: حقيبة، وثائق، مفاتيح...";
                break;

            case BusinessType.Retail:
                lblServiceType.Content = "نوع المنتج:";
                lblDescription.Content = "ملاحظات:";
                txtServiceType.ToolTip = "مثال: منتج إلكتروني، ملابس...";
                break;

            default:
                lblServiceType.Content = "نوع الخدمة:";
                lblDescription.Content = "الوصف:";
                break;
        }
    }

    private void btnAddCustomer_Click(object sender, RoutedEventArgs e)
    {
        var addCustomerWindow = new AddCustomerWindow();
        if (addCustomerWindow.ShowDialog() == true)
        {
            _customers.Add(addCustomerWindow.NewCustomer!);
            cmbCustomer.ItemsSource = _customers.Select(c => c.Name).ToList();
            cmbCustomer.SelectedItem = addCustomerWindow.NewCustomer!.Name;
        }
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // التحقق من البيانات المطلوبة
            if (_selectedCustomer == null)
            {
                MessageBox.Show("الرجاء اختيار عميل", "تنبيه", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtServiceType.Text))
            {
                MessageBox.Show("الرجاء إدخال نوع الخدمة/الجهاز", "تنبيه", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // إنشاء السند
            var receipt = new Receipt
            {
                CustomerId = _selectedCustomer.Id,
                BusinessType = (BusinessType)cmbBusinessType.SelectedItem,
                ServiceType = txtServiceType.Text,
                Description = txtDescription.Text,
                Notes = txtNotes.Text,
                EstimatedPrice = decimal.TryParse(txtEstimatedPrice.Text, out var estPrice) ? estPrice : 0,
                ExpectedDeliveryDate = dpExpectedDate.SelectedDate,
                EmployeeName = App.CurrentUser?.FullName,
                QRCode = GenerateQRCodeValue()
            };

            // حفظ السند
            var id = App.Database.SaveReceipt(receipt);
            
            // تحديث العميل
            _selectedCustomer.VisitsCount++;
            App.Database.SaveCustomer(_selectedCustomer);

            MessageBox.Show($"تم حفظ السند بنجاح\nرقم السند: {receipt.ReceiptNumber}", 
                "تم الحفظ", MessageBoxButton.OK, MessageBoxImage.Success);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في حفظ السند: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private string GenerateQRCodeValue()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        return $"SS-{timestamp}-{new Random().Next(1000, 9999)}";
    }

    private void GenerateQRCode()
    {
        // سيتم توليد QR Code عند الحفظ
        imgQRCode.Source = null;
    }

    private void btnPrint_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("سيتم طباعة السند بعد الحفظ", "تنبيه", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
