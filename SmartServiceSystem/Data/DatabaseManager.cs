using System.Data;
using Microsoft.Data.Sqlite;
using SmartServiceSystem.Models;
using Newtonsoft.Json;

namespace SmartServiceSystem.Data;

/// <summary>
/// فئة إدارة قاعدة البيانات SQLite
/// </summary>
public class DatabaseManager : IDisposable
{
    private readonly string _connectionString;
    private SqliteConnection? _connection;

    public DatabaseManager(string dbPath = "SmartService.db")
    {
        var basePath = AppDomain.CurrentDomain.BaseDirectory;
        var fullPath = Path.Combine(basePath, dbPath);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            ForeignKeys = true
        }.ToString();
    }

    public SqliteConnection GetConnection()
    {
        if (_connection == null || _connection.State != ConnectionState.Open)
        {
            _connection = new SqliteConnection(_connectionString);
            _connection.Open();
        }
        return _connection;
    }

    /// <summary>
    /// إنشاء الجداول عند أول تشغيل
    /// </summary>
    public void InitializeDatabase()
    {
        using var conn = GetConnection();
        
        // جدول العملاء
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS Customers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Phone TEXT NOT NULL,
                Address TEXT,
                Email TEXT,
                CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                Type INTEGER DEFAULT 0,
                TotalSpent REAL DEFAULT 0,
                VisitsCount INTEGER DEFAULT 0
            )");

        // جدول سندات الاستلام
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS Receipts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ReceiptNumber TEXT UNIQUE NOT NULL,
                CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                CustomerId INTEGER NOT NULL,
                BusinessType INTEGER NOT NULL,
                Status INTEGER DEFAULT 0,
                ServiceType TEXT,
                Description TEXT,
                Notes TEXT,
                EstimatedPrice REAL DEFAULT 0,
                FinalPrice REAL DEFAULT 0,
                ExpectedDeliveryDate TEXT,
                ActualDeliveryDate TEXT,
                EmployeeName TEXT,
                CustomerSignature TEXT,
                ItemImage TEXT,
                QRCode TEXT,
                CustomFields TEXT,
                FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
            )");

        // جدول عناصر السند
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS ReceiptItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ReceiptId INTEGER NOT NULL,
                ItemName TEXT NOT NULL,
                Model TEXT,
                SerialNumber TEXT,
                DefectDescription TEXT,
                RequiredParts TEXT,
                Quantity INTEGER DEFAULT 1,
                UnitPrice REAL DEFAULT 0,
                TotalPrice REAL DEFAULT 0,
                FOREIGN KEY (ReceiptId) REFERENCES Receipts(Id)
            )");

        // جدول المستخدمين
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT UNIQUE NOT NULL,
                PasswordHash TEXT NOT NULL,
                FullName TEXT NOT NULL,
                Role INTEGER NOT NULL,
                IsActive INTEGER DEFAULT 1,
                LastLogin TEXT
            )");

        // جدول إعدادات المنشأة
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS BusinessSettings (
                Id INTEGER PRIMARY KEY DEFAULT 1,
                BusinessName TEXT NOT NULL,
                Logo TEXT,
                Phone TEXT,
                Address TEXT,
                Email TEXT,
                TaxNumber TEXT,
                CommercialRegistration TEXT,
                HeaderText TEXT,
                FooterText TEXT,
                TermsAndConditions TEXT,
                DefaultBusinessType INTEGER DEFAULT 0,
                Currency TEXT DEFAULT 'ريال',
                EnableNotifications INTEGER DEFAULT 1,
                EnableWhatsappIntegration INTEGER DEFAULT 0,
                WhatsappTemplate TEXT
            )");

        // جدول الحركات المالية
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS FinancialTransactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Date TEXT DEFAULT CURRENT_TIMESTAMP,
                Type INTEGER NOT NULL,
                Amount REAL NOT NULL,
                Description TEXT NOT NULL,
                ReceiptId INTEGER,
                Category TEXT,
                Notes TEXT,
                UserId INTEGER NOT NULL,
                FOREIGN KEY (ReceiptId) REFERENCES Receipts(Id),
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            )");

        // جدول المنتجات (المخزون)
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Barcode TEXT UNIQUE,
                Category TEXT,
                CostPrice REAL DEFAULT 0,
                SellingPrice REAL DEFAULT 0,
                Quantity INTEGER DEFAULT 0,
                MinQuantity INTEGER DEFAULT 5,
                Supplier TEXT,
                LastUpdated TEXT DEFAULT CURRENT_TIMESTAMP,
                IsActive INTEGER DEFAULT 1
            )");

        // جدول الإشعارات
        ExecuteCommand(@"
            CREATE TABLE IF NOT EXISTS Notifications (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Message TEXT NOT NULL,
                Type INTEGER NOT NULL,
                IsRead INTEGER DEFAULT 0,
                CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                ReceiptId INTEGER,
                FOREIGN KEY (ReceiptId) REFERENCES Receipts(Id)
            )");

        // إنشاء مستخدم افتراضي (admin / admin123)
        ExecuteCommand(@"
            INSERT OR IGNORE INTO Users (Username, PasswordHash, FullName, Role, IsActive)
            VALUES ('admin', 'admin123', 'مدير النظام', 0, 1)");

        // إنشاء إعدادات افتراضية
        ExecuteCommand(@"
            INSERT OR IGNORE INTO BusinessSettings (Id, BusinessName, Phone, Address)
            VALUES (1, 'اسم المنشأة', '', '')");
    }

    private void ExecuteCommand(string sql)
    {
        using var conn = GetConnection();
        using var cmd = new SqliteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    #region CRUD Operations - Customers

    public List<Customer> GetAllCustomers()
    {
        var customers = new List<Customer>();
        using var conn = GetConnection();
        using var cmd = new SqliteCommand("SELECT * FROM Customers ORDER BY Name", conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            customers.Add(new Customer
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Phone = reader.GetString(2),
                Address = reader.IsDBNull(3) ? null : reader.GetString(3),
                Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                CreatedAt = DateTime.Parse(reader.GetString(5)),
                Type = (CustomerType)reader.GetInt32(6),
                TotalSpent = reader.GetDecimal(7),
                VisitsCount = reader.GetInt32(8)
            });
        }
        return customers;
    }

    public int SaveCustomer(Customer customer)
    {
        using var conn = GetConnection();
        using var cmd = new SqliteCommand();
        cmd.Connection = conn;
        
        if (customer.Id == 0)
        {
            cmd.CommandText = @"
                INSERT INTO Customers (Name, Phone, Address, Email, Type, TotalSpent, VisitsCount)
                VALUES (@Name, @Phone, @Address, @Email, @Type, @TotalSpent, @VisitsCount);
                SELECT last_insert_rowid();";
        }
        else
        {
            cmd.CommandText = @"
                UPDATE Customers SET Name=@Name, Phone=@Phone, Address=@Address, 
                Email=@Email, Type=@Type, TotalSpent=@TotalSpent, VisitsCount=@VisitsCount
                WHERE Id=@Id";
            cmd.Parameters.AddWithValue("@Id", customer.Id);
        }
        
        cmd.Parameters.AddWithValue("@Name", customer.Name);
        cmd.Parameters.AddWithValue("@Phone", customer.Phone);
        cmd.Parameters.AddWithValue("@Address", (object?)customer.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Email", (object?)customer.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Type", (int)customer.Type);
        cmd.Parameters.AddWithValue("@TotalSpent", customer.TotalSpent);
        cmd.Parameters.AddWithValue("@VisitsCount", customer.VisitsCount);
        
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    #endregion

    #region CRUD Operations - Receipts

    public List<Receipt> GetAllReceipts()
    {
        var receipts = new List<Receipt>();
        using var conn = GetConnection();
        using var cmd = new SqliteCommand(@"
            SELECT r.*, c.Name as CustomerName, c.Phone as CustomerPhone
            FROM Receipts r
            LEFT JOIN Customers c ON r.CustomerId = c.Id
            ORDER BY r.CreatedAt DESC", conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            receipts.Add(new Receipt
            {
                Id = reader.GetInt32(0),
                ReceiptNumber = reader.GetString(1),
                CreatedAt = DateTime.Parse(reader.GetString(2)),
                CustomerId = reader.GetInt32(3),
                BusinessType = (BusinessType)reader.GetInt32(4),
                Status = (ReceiptStatus)reader.GetInt32(5),
                ServiceType = reader.IsDBNull(6) ? "" : reader.GetString(6),
                Description = reader.IsDBNull(7) ? "" : reader.GetString(7),
                Notes = reader.IsDBNull(8) ? null : reader.GetString(8),
                EstimatedPrice = reader.GetDecimal(9),
                FinalPrice = reader.GetDecimal(10),
                ExpectedDeliveryDate = reader.IsDBNull(11) ? null : DateTime.Parse(reader.GetString(11)),
                ActualDeliveryDate = reader.IsDBNull(12) ? null : DateTime.Parse(reader.GetString(12)),
                EmployeeName = reader.IsDBNull(13) ? null : reader.GetString(13),
                CustomerSignature = reader.IsDBNull(14) ? null : reader.GetString(14),
                ItemImage = reader.IsDBNull(15) ? null : reader.GetString(15),
                QRCode = reader.IsDBNull(16) ? "" : reader.GetString(16),
                CustomFields = reader.IsDBNull(17) ? null : reader.GetString(17)
            });
        }
        return receipts;
    }

    public int SaveReceipt(Receipt receipt)
    {
        using var conn = GetConnection();
        using var transaction = conn.BeginTransaction();
        
        try
        {
            using var cmd = new SqliteCommand();
            cmd.Connection = conn;
            cmd.Transaction = transaction;
            
            if (receipt.Id == 0)
            {
                // توليد رقم سند تلقائي
                receipt.ReceiptNumber = GenerateReceiptNumber();
                
                cmd.CommandText = @"
                    INSERT INTO Receipts (ReceiptNumber, CreatedAt, CustomerId, BusinessType, 
                    Status, ServiceType, Description, Notes, EstimatedPrice, FinalPrice,
                    ExpectedDeliveryDate, EmployeeName, CustomerSignature, ItemImage, QRCode, CustomFields)
                    VALUES (@ReceiptNumber, @CreatedAt, @CustomerId, @BusinessType, 
                    @Status, @ServiceType, @Description, @Notes, @EstimatedPrice, @FinalPrice,
                    @ExpectedDeliveryDate, @EmployeeName, @CustomerSignature, @ItemImage, @QRCode, @CustomFields);
                    SELECT last_insert_rowid();";
            }
            else
            {
                cmd.CommandText = @"
                    UPDATE Receipts SET 
                    CustomerId=@CustomerId, BusinessType=@BusinessType, Status=@Status,
                    ServiceType=@ServiceType, Description=@Description, Notes=@Notes,
                    EstimatedPrice=@EstimatedPrice, FinalPrice=@FinalPrice,
                    ExpectedDeliveryDate=@ExpectedDeliveryDate, ActualDeliveryDate=@ActualDeliveryDate,
                    EmployeeName=@EmployeeName, CustomerSignature=@CustomerSignature,
                    ItemImage=@ItemImage, QRCode=@QRCode, CustomFields=@CustomFields
                    WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", receipt.Id);
            }
            
            cmd.Parameters.AddWithValue("@ReceiptNumber", receipt.ReceiptNumber);
            cmd.Parameters.AddWithValue("@CreatedAt", receipt.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@CustomerId", receipt.CustomerId);
            cmd.Parameters.AddWithValue("@BusinessType", (int)receipt.BusinessType);
            cmd.Parameters.AddWithValue("@Status", (int)receipt.Status);
            cmd.Parameters.AddWithValue("@ServiceType", (object?)receipt.ServiceType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)receipt.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", (object?)receipt.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EstimatedPrice", receipt.EstimatedPrice);
            cmd.Parameters.AddWithValue("@FinalPrice", receipt.FinalPrice);
            cmd.Parameters.AddWithValue("@ExpectedDeliveryDate", (object?)receipt.ExpectedDeliveryDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ActualDeliveryDate", (object?)receipt.ActualDeliveryDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmployeeName", (object?)receipt.EmployeeName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CustomerSignature", (object?)receipt.CustomerSignature ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ItemImage", (object?)receipt.ItemImage ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@QRCode", receipt.QRCode);
            cmd.Parameters.AddWithValue("@CustomFields", (object?)receipt.CustomFields ?? DBNull.Value);
            
            receipt.Id = Convert.ToInt32(cmd.ExecuteScalar());
            transaction.Commit();
            return receipt.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private string GenerateReceiptNumber()
    {
        var date = DateTime.Now;
        var prefix = date.ToString("yyyyMMdd");
        
        using var conn = GetConnection();
        using var cmd = new SqliteCommand(
            "SELECT COUNT(*) FROM Receipts WHERE ReceiptNumber LIKE @Prefix || '%'", conn);
        cmd.Parameters.AddWithValue("@Prefix", prefix);
        var count = Convert.ToInt32(cmd.ExecuteScalar());
        
        return $"{prefix}{(count + 1):D4}";
    }

    #endregion

    #region CRUD Operations - Settings

    public BusinessSettings GetSettings()
    {
        using var conn = GetConnection();
        using var cmd = new SqliteCommand("SELECT * FROM BusinessSettings WHERE Id = 1", conn);
        using var reader = cmd.ExecuteReader();
        
        if (reader.Read())
        {
            return new BusinessSettings
            {
                Id = reader.GetInt32(0),
                BusinessName = reader.GetString(1),
                Logo = reader.IsDBNull(2) ? null : reader.GetString(2),
                Phone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Address = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                TaxNumber = reader.IsDBNull(6) ? null : reader.GetString(6),
                CommercialRegistration = reader.IsDBNull(7) ? null : reader.GetString(7),
                HeaderText = reader.IsDBNull(8) ? "" : reader.GetString(8),
                FooterText = reader.IsDBNull(9) ? "" : reader.GetString(9),
                TermsAndConditions = reader.IsDBNull(10) ? "" : reader.GetString(10),
                DefaultBusinessType = (BusinessType)reader.GetInt32(11),
                Currency = reader.IsDBNull(12) ? "ريال" : reader.GetString(12),
                EnableNotifications = reader.GetInt32(13) == 1,
                EnableWhatsappIntegration = reader.GetInt32(14) == 1,
                WhatsappTemplate = reader.IsDBNull(15) ? null : reader.GetString(15)
            };
        }
        
        return new BusinessSettings();
    }

    public void SaveSettings(BusinessSettings settings)
    {
        using var conn = GetConnection();
        using var cmd = new SqliteCommand(@"
            INSERT OR REPLACE INTO BusinessSettings 
            (Id, BusinessName, Logo, Phone, Address, Email, TaxNumber, CommercialRegistration,
            HeaderText, FooterText, TermsAndConditions, DefaultBusinessType, Currency,
            EnableNotifications, EnableWhatsappIntegration, WhatsappTemplate)
            VALUES (1, @BusinessName, @Logo, @Phone, @Address, @Email, @TaxNumber, @CommercialRegistration,
            @HeaderText, @FooterText, @TermsAndConditions, @DefaultBusinessType, @Currency,
            @EnableNotifications, @EnableWhatsappIntegration, @WhatsappTemplate)", conn);
        
        cmd.Parameters.AddWithValue("@BusinessName", settings.BusinessName);
        cmd.Parameters.AddWithValue("@Logo", (object?)settings.Logo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Phone", settings.Phone);
        cmd.Parameters.AddWithValue("@Address", settings.Address);
        cmd.Parameters.AddWithValue("@Email", (object?)settings.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@TaxNumber", (object?)settings.TaxNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CommercialRegistration", (object?)settings.CommercialRegistration ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@HeaderText", settings.HeaderText);
        cmd.Parameters.AddWithValue("@FooterText", settings.FooterText);
        cmd.Parameters.AddWithValue("@TermsAndConditions", settings.TermsAndConditions);
        cmd.Parameters.AddWithValue("@DefaultBusinessType", (int)settings.DefaultBusinessType);
        cmd.Parameters.AddWithValue("@Currency", settings.Currency);
        cmd.Parameters.AddWithValue("@EnableNotifications", settings.EnableNotifications ? 1 : 0);
        cmd.Parameters.AddWithValue("@EnableWhatsappIntegration", settings.EnableWhatsappIntegration ? 1 : 0);
        cmd.Parameters.AddWithValue("@WhatsappTemplate", (object?)settings.WhatsappTemplate ?? DBNull.Value);
        
        cmd.ExecuteNonQuery();
    }

    #endregion

    #region Backup & Restore

    public void CreateBackup(string backupPath)
    {
        File.Copy(
            new SqliteConnectionStringBuilder(_connectionString).DataSource,
            backupPath,
            overwrite: true);
    }

    public void RestoreBackup(string backupPath)
    {
        var currentPath = new SqliteConnectionStringBuilder(_connectionString).DataSource;
        _connection?.Close();
        File.Copy(backupPath, currentPath, overwrite: true);
        _connection = null;
    }

    #endregion

    public void Dispose()
    {
        _connection?.Close();
        _connection?.Dispose();
    }
}
