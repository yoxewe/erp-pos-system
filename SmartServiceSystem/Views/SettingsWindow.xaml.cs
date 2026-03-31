using System.Windows;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة الإعدادات
/// </summary>
public partial class SettingsWindow : Window
{
    private BusinessSettings _settings;

    public SettingsWindow()
    {
        InitializeComponent();
        _settings = App.Settings;
        LoadSettings();
        LoadBusinessTypes();
    }

    private void LoadSettings()
    {
        txtBusinessName.Text = _settings.BusinessName;
        txtPhone.Text = _settings.Phone;
        txtAddress.Text = _settings.Address;
        txtEmail.Text = _settings.Email ?? "";
        txtTaxNumber.Text = _settings.TaxNumber ?? "";
        txtCR.Text = _settings.CommercialRegistration ?? "";
        txtHeaderText.Text = _settings.HeaderText;
        txtFooterText.Text = _settings.FooterText;
        txtTerms.Text = _settings.TermsAndConditions;
        txtCurrency.Text = _settings.Currency;
        chkNotifications.IsChecked = _settings.EnableNotifications;
        chkWhatsapp.IsChecked = _settings.EnableWhatsappIntegration;
        txtWhatsappTemplate.Text = _settings.WhatsappTemplate ?? "";
        
        cmbDefaultType.SelectedIndex = (int)_settings.DefaultBusinessType;
    }

    private void LoadBusinessTypes()
    {
        cmbDefaultType.ItemsSource = Enum.GetValues(typeof(BusinessType));
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // تحديث الإعدادات
            _settings.BusinessName = txtBusinessName.Text;
            _settings.Phone = txtPhone.Text;
            _settings.Address = txtAddress.Text;
            _settings.Email = txtEmail.Text;
            _settings.TaxNumber = txtTaxNumber.Text;
            _settings.CommercialRegistration = txtCR.Text;
            _settings.HeaderText = txtHeaderText.Text;
            _settings.FooterText = txtFooterText.Text;
            _settings.TermsAndConditions = txtTerms.Text;
            _settings.Currency = txtCurrency.Text;
            _settings.EnableNotifications = chkNotifications.IsChecked ?? false;
            _settings.EnableWhatsappIntegration = chkWhatsapp.IsChecked ?? false;
            _settings.WhatsappTemplate = txtWhatsappTemplate.Text;
            _settings.DefaultBusinessType = (BusinessType)cmbDefaultType.SelectedItem;

            // حفظ في قاعدة البيانات
            App.Database.SaveSettings(_settings);
            App.Settings = _settings;

            MessageBox.Show("تم حفظ الإعدادات بنجاح", "تم", 
                MessageBoxButton.OK, MessageBoxImage.Success);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في حفظ الإعدادات: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void btnBackup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "SQLite Database|*.db|All Files|*.*",
                FileName = $"Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"
            };

            if (dialog.ShowDialog() == true)
            {
                App.Database.CreateBackup(dialog.FileName);
                MessageBox.Show($"تم إنشاء نسخة احتياطية بنجاح\n{dialog.FileName}", 
                    "تم", MessageBoxButton.OK, MessageBoxImage.Success);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في إنشاء النسخة الاحتياطية: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnRestore_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "تحذير: سيتم استبدال قاعدة البيانات الحالية بالنسخة المحددة.\nهل أنت متأكد؟",
            "تأكيد الاسترجاع",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "SQLite Database|*.db|All Files|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                App.Database.RestoreBackup(dialog.FileName);
                MessageBox.Show("تم استرجاع النسخة الاحتياطية بنجاح.\nسيتم إعادة تشغيل التطبيق.", 
                    "تم", MessageBoxButton.OK, MessageBoxImage.Success);
                
                // إعادة التشغيل
                System.Diagnostics.Process.Start(
                    System.Diagnostics.Process.GetCurrentProcess().MainModule!.FileName!);
                Application.Current.Shutdown();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في استرجاع النسخة الاحتياطية: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
