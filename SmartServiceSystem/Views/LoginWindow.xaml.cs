using System.Windows;
using System.Windows.Input;
using SmartServiceSystem.Data;
using SmartServiceSystem.Models;

namespace SmartServiceSystem.Views;

/// <summary>
/// نافذة تسجيل الدخول
/// </summary>
public partial class LoginWindow : Window
{
    private readonly DatabaseManager _db;

    public LoginWindow()
    {
        InitializeComponent();
        _db = App.Database;
        
        // تعيين القيم الافتراضية للتجربة
        txtUsername.Text = "admin";
        txtPassword.Password = "admin123";
    }

    private async void btnLogin_Click(object sender, RoutedEventArgs e)
    {
        var username = txtUsername.Text.Trim();
        var password = txtPassword.Password;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور", "تنبيه", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        btnLogin.IsEnabled = false;
        lblStatus.Content = "جاري التحقق...";

        try
        {
            // محاكاة التحقق (في النسخة الكاملة يتم من قاعدة البيانات)
            await Task.Delay(500);

            if (username == "admin" && password == "admin123")
            {
                App.CurrentUser = new User
                {
                    Id = 1,
                    Username = username,
                    FullName = "مدير النظام",
                    Role = UserRole.Admin
                };

                DialogResult = true;
                Close();
            }
            else
            {
                lblStatus.Content = "اسم المستخدم أو كلمة المرور غير صحيحة";
                lblStatus.Foreground = Brushes.Red;
                btnLogin.IsEnabled = true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ: {ex.Message}", "خطأ", 
                MessageBoxButton.OK, MessageBoxImage.Error);
            btnLogin.IsEnabled = true;
        }
    }

    private void txtPassword_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            btnLogin_Click(sender, e);
        }
    }
}
