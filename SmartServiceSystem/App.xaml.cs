using System.Windows;
using SmartServiceSystem.Data;
using SmartServiceSystem.Views;

namespace SmartServiceSystem;

/// <summary>
/// نقطة دخول التطبيق الرئيسية
/// </summary>
public partial class App : Application
{
    public static DatabaseManager Database { get; private set; } = null!;
    public static Models.BusinessSettings Settings { get; private set; } = null!;
    public static Models.User? CurrentUser { get; set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // تهيئة قاعدة البيانات
        Database = new DatabaseManager();
        Database.InitializeDatabase();
        
        // تحميل الإعدادات
        Settings = Database.GetSettings();
        
        // تعيين الثقافة للعربية
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("ar-SA");
        System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("ar-SA");

        // إظهار شاشة تسجيل الدخول
        var loginWindow = new LoginWindow();
        if (loginWindow.ShowDialog() == true)
        {
            // إظهار النافذة الرئيسية
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
        else
        {
            Shutdown();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Database?.Dispose();
        base.OnExit(e);
    }
}
