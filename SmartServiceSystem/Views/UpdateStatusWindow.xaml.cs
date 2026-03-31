using System.Windows;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة تحديث حالة السند
/// </summary>
public partial class UpdateStatusWindow : Window
{
    private readonly Receipt _receipt;

    public UpdateStatusWindow(Receipt receipt)
    {
        InitializeComponent();
        _receipt = receipt;
        
        lblReceiptNumber.Content = $"رقم السند: {receipt.ReceiptNumber}";
        lblCustomer.Content = $"العميل: {receipt.Customer?.Name ?? "غير محدد"}";
        lblCurrentStatus.Content = $"الحالة الحالية: {GetStatusArabic(receipt.Status)}";
        
        LoadStatuses();
    }

    private string GetStatusArabic(ReceiptStatus status)
    {
        return status switch
        {
            ReceiptStatus.Pending => "قيد التنفيذ",
            ReceiptStatus.Ready => "جاهز للتسليم",
            ReceiptStatus.Delivered => "تم التسليم",
            ReceiptStatus.OnHold => "معلق",
            _ => status.ToString()
        };
    }

    private void LoadStatuses()
    {
        cmbNewStatus.ItemsSource = new[]
        {
            "قيد التنفيذ",
            "جاهز للتسليم",
            "تم التسليم",
            "معلق"
        };

        // تحديد الحالة الحالية
        var currentStatusArabic = GetStatusArabic(_receipt.Status);
        cmbNewStatus.SelectedItem = currentStatusArabic;
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (cmbNewStatus.SelectedItem == null)
            {
                MessageBox.Show("الرجاء اختيار حالة جديدة", "تنبيه", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedStatus = cmbNewStatus.SelectedItem.ToString();
            
            // تحويل النص إلى enum
            var newStatus = selectedStatus switch
            {
                "قيد التنفيذ" => ReceiptStatus.Pending,
                "جاهز للتسليم" => ReceiptStatus.Ready,
                "تم التسليم" => ReceiptStatus.Delivered,
                "معلق" => ReceiptStatus.OnHold,
                _ => ReceiptStatus.Pending
            };

            _receipt.Status = newStatus;
            
            // إذا كانت الحالة "تم التسليم"، نضع تاريخ التسليم الفعلي
            if (newStatus == ReceiptStatus.Delivered)
            {
                _receipt.ActualDeliveryDate = DateTime.Now;
                
                // تسجيل الحركة المالية
                if (_receipt.FinalPrice > 0)
                {
                    var transaction = new FinancialTransaction
                    {
                        Date = DateTime.Now,
                        Type = TransactionType.Income,
                        Amount = _receipt.FinalPrice,
                        Description = $"إيراد من السند {_receipt.ReceiptNumber}",
                        ReceiptId = _receipt.Id,
                        Category = "صيانة/خدمة",
                        UserId = App.CurrentUser?.Id ?? 1
                    };
                    
                    // حفظ الحركة (سيتم تنفيذه في النسخة الكاملة)
                }
            }

            // تحديث السند في قاعدة البيانات
            App.Database.SaveReceipt(_receipt);

            MessageBox.Show("تم تحديث الحالة بنجاح", "تم", 
                MessageBoxButton.OK, MessageBoxImage.Success);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في تحديث الحالة: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void btnSendWhatsapp_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_receipt.Customer?.Phone))
        {
            MessageBox.Show("رقم الهاتف غير متوفر", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var message = $"مرحباً {_receipt.Customer?.Name}%0A";
        message += $"حالة طلبك رقم {_receipt.ReceiptNumber}: {GetStatusArabic(_receipt.Status)}%0A";
        message += $"للمزيد من التفاصيل يرجى التواصل معنا";

        // فتح واتساب (في النسخة الكاملة)
        var url = $"https://wa.me/{_receipt.Customer.Phone}?text={message}";
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }
}
