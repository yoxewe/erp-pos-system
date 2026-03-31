using System.Windows;
using System.Windows.Controls;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// النافذة الرئيسية للنظام
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        // تحديث معلومات المستخدم
        lblUserName.Content = App.CurrentUser?.FullName ?? "مستخدم";
        
        // تحميل الإحصائيات
        LoadDashboardStats();
    }

    private void LoadDashboardStats()
    {
        try
        {
            var receipts = App.Database.GetAllReceipts();
            var today = DateTime.Today;
            
            // إحصائيات اليوم
            var todayReceipts = receipts.Count(r => r.CreatedAt.Date == today);
            var pendingCount = receipts.Count(r => r.Status == ReceiptStatus.Pending);
            var readyCount = receipts.Count(r => r.Status == ReceiptStatus.Ready);
            var deliveredCount = receipts.Count(r => r.Status == ReceiptStatus.Delivered);
            
            // تحديث البطاقات
            CardTodayCount.Text = todayReceipts.ToString();
            CardPendingCount.Text = pendingCount.ToString();
            CardReadyCount.Text = readyCount.ToString();
            CardDeliveredCount.Text = deliveredCount.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في تحميل الإحصائيات: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnNewReceipt_Click(object sender, RoutedEventArgs e)
    {
        var newReceiptWindow = new NewReceiptWindow();
        if (newReceiptWindow.ShowDialog() == true)
        {
            LoadDashboardStats(); // تحديث الإحصائيات
        }
    }

    private void btnCustomers_Click(object sender, RoutedEventArgs e)
    {
        var customersWindow = new CustomersWindow();
        customersWindow.ShowDialog();
    }

    private void btnReports_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("ميزة التقارير قيد التطوير", "تنبيه", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void btnSettings_Click(object sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow();
        if (settingsWindow.ShowDialog() == true)
        {
            LoadDashboardStats();
        }
    }

    private void btnExit_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("هل أنت متأكد من الخروج من النظام؟", "تأكيد الخروج",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            Application.Current.Shutdown();
        }
    }

    private void btnSearch_Click(object sender, RoutedEventArgs e)
    {
        var searchWindow = new SearchWindow();
        searchWindow.ShowDialog();
    }
}
