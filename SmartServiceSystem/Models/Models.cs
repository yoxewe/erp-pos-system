namespace SmartServiceSystem.Models;

/// <summary>
/// أنواع النشاطات المدعومة في النظام
/// </summary>
public enum BusinessType
{
    Maintenance,      // صيانة
    PrintingPress,    // مطبعة
    Deposits,         // أمانات
    Retail,           // متجر
    Custom            // مخصص
}

/// <summary>
/// حالة السند
/// </summary>
public enum ReceiptStatus
{
    Pending,          // قيد التنفيذ
    Ready,            // جاهز
    Delivered,        // تم التسليم
    OnHold            // معلق بانتظار قطع/موافقة
}

/// <summary>
/// بيانات العميل
/// </summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public CustomerType Type { get; set; } = CustomerType.Regular;
    public decimal TotalSpent { get; set; }
    public int VisitsCount { get; set; }
}

public enum CustomerType
{
    Regular,
    VIP,
    Corporate
}

/// <summary>
/// سند الاستلام الأساسي
/// </summary>
public class Receipt
{
    public int Id { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public BusinessType BusinessType { get; set; }
    public ReceiptStatus Status { get; set; } = ReceiptStatus.Pending;
    public string ServiceType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal EstimatedPrice { get; set; }
    public decimal FinalPrice { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    public string? EmployeeName { get; set; }
    public string? CustomerSignature { get; set; }
    public string? ItemImage { get; set; }
    public string QRCode { get; set; } = string.Empty;
    
    // حقول مخصصة (JSON)
    public string? CustomFields { get; set; }
    
    // للربط مع المخزون
    public List<ReceiptItem>? Items { get; set; }
}

/// <summary>
/// عناصر السند (للصيانة أو المطبعة)
/// </summary>
public class ReceiptItem
{
    public int Id { get; set; }
    public int ReceiptId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string? DefectDescription { get; set; }
    public string? RequiredParts { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

/// <summary>
/// المستخدم وصلاحياته
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime LastLogin { get; set; }
}

public enum UserRole
{
    Admin,
    Manager,
    Employee,
    Accountant
}

/// <summary>
/// إعدادات المنشأة
/// </summary>
public class BusinessSettings
{
    public int Id { get; set; } = 1;
    public string BusinessName { get; set; } = "اسم المنشأة";
    public string? Logo { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? TaxNumber { get; set; }
    public string? CommercialRegistration { get; set; }
    public string HeaderText { get; set; } = string.Empty;
    public string FooterText { get; set; } = string.Empty;
    public string TermsAndConditions { get; set; } = string.Empty;
    public BusinessType DefaultBusinessType { get; set; }
    public string Currency { get; set; } = "ريال";
    public bool EnableNotifications { get; set; } = true;
    public bool EnableWhatsappIntegration { get; set; } = false;
    public string? WhatsappTemplate { get; set; }
}

/// <summary>
/// حركة مالية
/// </summary>
public class FinancialTransaction
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? ReceiptId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int UserId { get; set; }
}

public enum TransactionType
{
    Income,     // إيراد
    Expense,    // مصروف
    Transfer    // تحويل
}

/// <summary>
/// منتج في المخزون
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; } = 5;
    public string? Supplier { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// إشعار وتنبيه
/// </summary>
public class Notification
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? ReceiptId { get; set; }
}

public enum NotificationType
{
    Info,
    Warning,
    Success,
    Error,
    Reminder
}
