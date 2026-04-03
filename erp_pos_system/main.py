"""
ERP + POS + Maintenance + Deposits + Accounting + AI (Offline-First)
نظام شامل لإدارة الأعمال - يعمل بدون إنترنت 100%
"""

import flet as ft
from datetime import datetime, timedelta
import sqlite3
import json
import os
import hashlib
from typing import Optional, List, Dict, Any
import pandas as pd
from openpyxl import Workbook
from reportlab.lib.pagesizes import A4, landscape
from reportlab.pdfgen import canvas
from reportlab.lib.units import cm
import qrcode
from PIL import Image
import io

# ============================================
# قاعدة البيانات - Database Layer
# ============================================

class Database:
    def __init__(self, db_path: str = "erp_pos.db"):
        self.db_path = db_path
        self.conn = sqlite3.connect(db_path, check_same_thread=False)
        self.conn.row_factory = sqlite3.Row
        self.create_tables()
    
    def create_tables(self):
        """إنشاء جميع الجداول المطلوبة"""
        cursor = self.conn.cursor()
        
        # جدول الإعدادات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS app_settings (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                activity_type TEXT DEFAULT 'general',
                company_name TEXT,
                phone TEXT,
                address TEXT,
                currency TEXT DEFAULT 'SAR',
                logo_path TEXT,
                theme TEXT DEFAULT 'light',
                tax_rate REAL DEFAULT 0.15,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        """)
        
        # جدول المستخدمين
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT UNIQUE NOT NULL,
                password_hash TEXT NOT NULL,
                full_name TEXT,
                role TEXT DEFAULT 'employee',
                phone TEXT,
                email TEXT,
                avatar_path TEXT,
                is_active INTEGER DEFAULT 1,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                last_login TIMESTAMP
            )
        """)
        
        # جدول التصنيفات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS categories (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                parent_id INTEGER,
                description TEXT,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (parent_id) REFERENCES categories(id)
            )
        """)
        
        # جدول الوحدات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS units (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                symbol TEXT,
                base_unit_id INTEGER,
                conversion_rate REAL DEFAULT 1.0,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        """)
        
        # جدول العملات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS currencies (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                code TEXT UNIQUE NOT NULL,
                symbol TEXT,
                rate REAL DEFAULT 1.0,
                is_default INTEGER DEFAULT 0
            )
        """)
        
        # جدول طرق الدفع
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS payment_methods (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                code TEXT UNIQUE,
                is_active INTEGER DEFAULT 1
            )
        """)
        
        # جدول أنواع المراجع
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS reference_types (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                code TEXT UNIQUE
            )
        """)
        
        # جدول أنواع الأعمال
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS business_types (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                description TEXT
            )
        """)
        
        # جدول العملاء
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS customers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                phone TEXT,
                company TEXT,
                department TEXT,
                address TEXT,
                email TEXT,
                id_number TEXT,
                type TEXT DEFAULT 'regular',
                balance REAL DEFAULT 0.0,
                credit_limit REAL DEFAULT 0.0,
                notes TEXT,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        """)
        
        # جدول الموردين
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS suppliers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                phone TEXT,
                company TEXT,
                address TEXT,
                email TEXT,
                tax_number TEXT,
                balance REAL DEFAULT 0.0,
                notes TEXT,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        """)
        
        # جدول المنتجات (Ultra Product System)
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS products (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                scientific_name TEXT,
                sku TEXT UNIQUE,
                barcode TEXT,
                model_number TEXT,
                part_number TEXT,
                serial_number TEXT,
                imei TEXT,
                batch_number TEXT,
                brand TEXT,
                manufacturer TEXT,
                country_of_origin TEXT,
                category_id INTEGER,
                unit_id INTEGER,
                cost_price REAL DEFAULT 0.0,
                selling_price REAL DEFAULT 0.0,
                wholesale_price REAL DEFAULT 0.0,
                min_price REAL DEFAULT 0.0,
                quantity REAL DEFAULT 0.0,
                min_stock REAL DEFAULT 0.0,
                max_stock REAL DEFAULT 0.0,
                warehouse_id INTEGER DEFAULT 1,
                status TEXT DEFAULT 'active',
                product_type TEXT DEFAULT 'general',
                manufacturing_date DATE,
                production_year INTEGER,
                warranty_end_date DATE,
                expiry_date DATE,
                weight REAL,
                dimensions TEXT,
                color TEXT,
                technical_specs TEXT,
                images TEXT,
                description TEXT,
                tax_rate REAL DEFAULT 0.15,
                is_trackable INTEGER DEFAULT 0,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (category_id) REFERENCES categories(id),
                FOREIGN KEY (unit_id) REFERENCES units(id)
            )
        """)
        
        # جدول المخازن
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS warehouses (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                location TEXT,
                keeper_name TEXT,
                is_default INTEGER DEFAULT 0,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        """)
        
        # جدول حركات المخزون
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS inventory_transactions (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                transaction_type TEXT NOT NULL,
                product_id INTEGER NOT NULL,
                product_name TEXT,
                quantity REAL NOT NULL,
                unit_price REAL,
                total_amount REAL,
                reference_type TEXT,
                reference_id INTEGER,
                warehouse_id INTEGER,
                customer_id INTEGER,
                supplier_id INTEGER,
                user_id INTEGER,
                notes TEXT,
                transaction_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (product_id) REFERENCES products(id),
                FOREIGN KEY (warehouse_id) REFERENCES warehouses(id),
                FOREIGN KEY (customer_id) REFERENCES customers(id),
                FOREIGN KEY (supplier_id) REFERENCES suppliers(id),
                FOREIGN KEY (user_id) REFERENCES users(id)
            )
        """)
        
        # جدول الفواتير
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS invoices (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                invoice_no TEXT UNIQUE NOT NULL,
                type TEXT NOT NULL,
                date DATE NOT NULL,
                customer_id INTEGER,
                customer_name TEXT,
                supplier_id INTEGER,
                supplier_name TEXT,
                subtotal REAL DEFAULT 0.0,
                discount REAL DEFAULT 0.0,
                tax_amount REAL DEFAULT 0.0,
                total_amount REAL DEFAULT 0.0,
                paid_amount REAL DEFAULT 0.0,
                payment_status TEXT DEFAULT 'unpaid',
                payment_method TEXT,
                payment_type TEXT,
                notes TEXT,
                signature_customer TEXT,
                signature_supplier TEXT,
                attachments TEXT,
                qr_code TEXT,
                created_by INTEGER,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (customer_id) REFERENCES customers(id),
                FOREIGN KEY (supplier_id) REFERENCES suppliers(id),
                FOREIGN KEY (created_by) REFERENCES users(id)
            )
        """)
        
        # جدول أصناف الفواتير
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS invoice_items (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                invoice_id INTEGER NOT NULL,
                product_id INTEGER,
                product_name TEXT NOT NULL,
                sku TEXT,
                barcode TEXT,
                serial_number TEXT,
                imei TEXT,
                quantity REAL NOT NULL,
                unit_price REAL NOT NULL,
                cost_price REAL,
                discount REAL DEFAULT 0.0,
                tax_rate REAL DEFAULT 0.15,
                tax_amount REAL,
                total_amount REAL NOT NULL,
                unit TEXT,
                notes TEXT,
                FOREIGN KEY (invoice_id) REFERENCES invoices(id) ON DELETE CASCADE,
                FOREIGN KEY (product_id) REFERENCES products(id)
            )
        """)
        
        # جدول الديون
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS debts (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                person_id INTEGER NOT NULL,
                person_type TEXT NOT NULL,
                person_name TEXT NOT NULL,
                invoice_id INTEGER,
                total_amount REAL NOT NULL,
                paid_amount REAL DEFAULT 0.0,
                remaining_amount REAL NOT NULL,
                status TEXT DEFAULT 'unpaid',
                due_date DATE,
                reminder_date DATE,
                reason TEXT,
                currency TEXT,
                payment_method TEXT,
                reference_type TEXT,
                receipt_number TEXT,
                transfer_number TEXT,
                recipient_name TEXT,
                attachments TEXT,
                phone TEXT,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (person_id) REFERENCES customers(id),
                FOREIGN KEY (invoice_id) REFERENCES invoices(id)
            )
        """)
        
        # جدول المدفوعات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS payments (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                debt_id INTEGER,
                invoice_id INTEGER,
                amount REAL NOT NULL,
                payment_date DATE NOT NULL,
                payment_type TEXT NOT NULL,
                payment_method TEXT,
                reference_number TEXT,
                notes TEXT,
                created_by INTEGER,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (debt_id) REFERENCES debts(id),
                FOREIGN KEY (invoice_id) REFERENCES invoices(id),
                FOREIGN KEY (created_by) REFERENCES users(id)
            )
        """)
        
        # جدول المعاملات المالية
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS financial_transactions (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                type TEXT NOT NULL,
                amount REAL NOT NULL,
                date DATE NOT NULL,
                category TEXT,
                description TEXT,
                reference_type TEXT,
                reference_id INTEGER,
                account_type TEXT,
                debit REAL DEFAULT 0.0,
                credit REAL DEFAULT 0.0,
                balance_after REAL,
                created_by INTEGER,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (created_by) REFERENCES users(id)
            )
        """)
        
        # جدول الصيانة
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS maintenance_orders (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                order_no TEXT UNIQUE NOT NULL,
                customer_id INTEGER,
                customer_name TEXT,
                device_type TEXT,
                device_model TEXT,
                device_serial TEXT,
                problem_description TEXT,
                status TEXT DEFAULT 'pending',
                technician_id INTEGER,
                parts_used TEXT,
                labor_cost REAL DEFAULT 0.0,
                parts_cost REAL DEFAULT 0.0,
                total_cost REAL DEFAULT 0.0,
                notes TEXT,
                received_date TIMESTAMP,
                delivery_date TIMESTAMP,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (customer_id) REFERENCES customers(id),
                FOREIGN KEY (technician_id) REFERENCES users(id)
            )
        """)
        
        # جدول الأمانات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS deposits (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                deposit_no TEXT UNIQUE NOT NULL,
                customer_id INTEGER,
                customer_name TEXT,
                item_type TEXT,
                item_description TEXT,
                item_condition TEXT,
                estimated_value REAL,
                status TEXT DEFAULT 'stored',
                storage_location TEXT,
                notes TEXT,
                received_date TIMESTAMP,
                return_date TIMESTAMP,
                received_by INTEGER,
                returned_to INTEGER,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (customer_id) REFERENCES customers(id),
                FOREIGN KEY (received_by) REFERENCES users(id),
                FOREIGN KEY (returned_to) REFERENCES users(id)
            )
        """)
        
        # جدول سجل العمليات (Audit Log)
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS audit_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                user_id INTEGER,
                user_name TEXT,
                action TEXT NOT NULL,
                entity TEXT NOT NULL,
                entity_id INTEGER,
                details TEXT,
                ip_address TEXT,
                timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (user_id) REFERENCES users(id)
            )
        """)
        
        # جدول الإشعارات
        cursor.execute("""
            CREATE TABLE IF NOT EXISTS notifications (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                title TEXT NOT NULL,
                message TEXT NOT NULL,
                type TEXT,
                is_read INTEGER DEFAULT 0,
                related_entity TEXT,
                related_id INTEGER,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        """)
        
        # إدراج بيانات افتراضية
        self.insert_default_data(cursor)
        
        self.conn.commit()
    
    def insert_default_data(self, cursor):
        """إدراج بيانات افتراضية"""
        # عملات
        cursor.execute("INSERT OR IGNORE INTO currencies (name, code, symbol, is_default) VALUES (?, ?, ?, ?)",
                      ('ريال سعودي', 'SAR', 'ر.س', 1))
        cursor.execute("INSERT OR IGNORE INTO currencies (name, code, symbol) VALUES (?, ?, ?)",
                      ('دولار أمريكي', 'USD', '$'))
        
        # وحدات
        cursor.execute("INSERT OR IGNORE INTO units (name, symbol) VALUES (?, ?)", ('قطعة', 'pcs'))
        cursor.execute("INSERT OR IGNORE INTO units (name, symbol) VALUES (?, ?)", ('كرتون', 'ctn'))
        cursor.execute("INSERT OR IGNORE INTO units (name, symbol) VALUES (?, ?)", ('كيلو', 'kg'))
        
        # طرق دفع
        cursor.execute("INSERT OR IGNORE INTO payment_methods (name, code) VALUES (?, ?)", ('نقدي', 'cash'))
        cursor.execute("INSERT OR IGNORE INTO payment_methods (name, code) VALUES (?, ?)", ('تحويل بنكي', 'transfer'))
        cursor.execute("INSERT OR IGNORE INTO payment_methods (name, code) VALUES (?, ?)", ('آجل', 'credit'))
        
        # أنواع مراجع
        cursor.execute("INSERT OR IGNORE INTO reference_types (name, code) VALUES (?, ?)", ('سند قبض', 'receipt'))
        cursor.execute("INSERT OR IGNORE INTO reference_types (name, code) VALUES (?, ?)", ('سند صرف', 'payment'))
        cursor.execute("INSERT OR IGNORE INTO reference_types (name, code) VALUES (?, ?)", ('فاتورة بيع', 'invoice'))
        
        # مستخدم افتراضي
        password_hash = hashlib.sha256("admin".encode()).hexdigest()
        cursor.execute("INSERT OR IGNORE INTO users (username, password_hash, full_name, role) VALUES (?, ?, ?, ?)",
                      ('admin', password_hash, 'مدير النظام', 'admin'))
        
        # مخزن افتراضي - التحقق من عدم الوجود أولاً
        cursor.execute("SELECT COUNT(*) as count FROM warehouses WHERE name = ?", ('المخزن الرئيسي',))
        if cursor.fetchone()['count'] == 0:
            cursor.execute("INSERT INTO warehouses (name, is_default) VALUES (?, ?)", ('المخزن الرئيسي', 1))
        
        # إعدادات افتراضية
        cursor.execute("INSERT OR IGNORE INTO app_settings (company_name, currency) VALUES (?, ?)",
                      ('شركتي', 'SAR'))
    
    def execute(self, query, params=None):
        """تنفيذ استعلام"""
        cursor = self.conn.cursor()
        if params:
            cursor.execute(query, params)
        else:
            cursor.execute(query)
        self.conn.commit()
        return cursor
    
    def fetch_all(self, query, params=None):
        """جلب جميع النتائج"""
        cursor = self.conn.cursor()
        if params:
            cursor.execute(query, params)
        else:
            cursor.execute(query)
        return cursor.fetchall()
    
    def fetch_one(self, query, params=None):
        """جلب نتيجة واحدة"""
        cursor = self.conn.cursor()
        if params:
            cursor.execute(query, params)
        else:
            cursor.execute(query)
        return cursor.fetchone()
    
    def close(self):
        """إغلاق الاتصال"""
        self.conn.close()


# ============================================
# تطبيق Flet - UI Layer
# ============================================

class ERPPOSApp:
    def __init__(self):
        self.db = Database()
        self.current_user = None
        self.selected_columns = {}
    
    def build(self):
        """بناء التطبيق"""
        return ft.View(
            "/login",
            controls=[self.login_view()],
            vertical_alignment=ft.MainAxisAlignment.CENTER,
            horizontal_alignment=ft.CrossAxisAlignment.CENTER,
        )
    
    def login_view(self):
        """واجهة تسجيل الدخول"""
        username_field = ft.TextField(
            label="اسم المستخدم",
            right_label="👤",
            width=300,
            text_align=ft.TextAlign.RIGHT,
            label_style=ft.TextStyle(font_family="Cairo"),
        )
        
        password_field = ft.TextField(
            label="كلمة المرور",
            password=True,
            can_reveal_password=True,
            right_label="🔒",
            width=300,
            text_align=ft.TextAlign.RIGHT,
            label_style=ft.TextStyle(font_family="Cairo"),
        )
        
        def on_login(e):
            username = username_field.value
            password = hashlib.sha256(password_field.value.encode()).hexdigest()
            
            user = self.db.fetch_one(
                "SELECT * FROM users WHERE username = ? AND password_hash = ? AND is_active = 1",
                (username, password)
            )
            
            if user:
                self.current_user = dict(user)
                self.db.execute(
                    "UPDATE users SET last_login = CURRENT_TIMESTAMP WHERE id = ?",
                    (user['id'],)
                )
                self.log_action("login", "users", user['id'])
                page.controls.clear()
                page.add(self.main_app())
                page.update()
            else:
                username_field.error_text = "اسم المستخدم أو كلمة المرور غير صحيحة"
                page.update()
        
        login_button = ft.ElevatedButton(
            "تسجيل الدخول",
            on_click=on_login,
            width=300,
            height=50,
            style=ft.ButtonStyle(
                bgcolor=ft.colors.BLUE_600,
                color=ft.colors.WHITE,
            ),
        )
        
        return ft.Container(
            content=ft.Column(
                controls=[
                    ft.Icon(ft.icons.DASHBOARD_OUTLINED, size=80, color=ft.colors.BLUE_600),
                    ft.Text("نظام ERP & POS المتكامل", size=24, weight=ft.FontWeight.BOLD),
                    ft.Text("إدارة شاملة للأعمال - يعمل بدون إنترنت", size=14, color=ft.colors.GREY),
                    ft.Divider(),
                    username_field,
                    password_field,
                    login_button,
                ],
                horizontal_alignment=ft.CrossAxisAlignment.CENTER,
                spacing=20,
            ),
            padding=40,
            border_radius=10,
            bgcolor=ft.colors.WHITE,
            shadow=ft.BoxShadow(blur_radius=20, color=ft.colors.BLACK26),
        )
    
    def main_app(self):
        """التطبيق الرئيسي"""
        sidebar = self.create_sidebar()
        
        return ft.Row(
            controls=[
                sidebar,
                ft.VerticalDivider(width=1),
                ft.Container(
                    content=self.dashboard_view(),
                    expand=True,
                    padding=20,
                ),
            ],
            expand=True,
        )
    
    def create_sidebar(self):
        """إنشاء القائمة الجانبية"""
        menu_items = [
            (ft.icons.DASHBOARD, "لوحة التحكم", "dashboard"),
            (ft.icons.POINT_OF_SALE, "نقطة البيع", "pos"),
            (ft.icons.INVENTORY, "المخزون", "inventory"),
            (ft/icons.RECEIPT_LONG, "الفواتير", "invoices"),
            (ft.icons.PEOPLE, "العملاء", "customers"),
            (ft.icons.LOCAL_SHIPPING, "الموردين", "suppliers"),
            (ft.icons.ACCOUNT_BALANCE, "المالية", "finance"),
            (ft.icons.BUILD, "الصيانة", "maintenance"),
            (ft.icons.LOCK, "الأمانات", "deposits"),
            (ft.icons.ASSIGNMENT, "التقارير", "reports"),
            (ft.icons.SETTINGS, "الإعدادات", "settings"),
        ]
        
        def on_menu_click(e, route):
            self.navigate_to(route)
        
        controls = [
            ft.Container(
                content=ft.Column([
                    ft.Icon(ft.icons.BUSINESS, size=40, color=ft.colors.BLUE_600),
                    ft.Text("ERP & POS", weight=ft.FontWeight.BOLD),
                ], horizontal_alignment=ft.CrossAxisAlignment.CENTER),
                padding=20,
            ),
            ft.Divider(),
        ]
        
        for icon, label, route in menu_items:
            controls.append(
                ft.ListTile(
                    leading=ft.Icon(icon, color=ft.colors.BLUE_600),
                    title=ft.Text(label, font_family="Cairo"),
                    on_click=lambda e, r=route: on_menu_click(e, r),
                )
            )
        
        controls.append(ft.Divider())
        controls.append(
            ft.ListTile(
                leading=ft.Icon(ft.icons.LOGOUT, color=ft.colors.RED),
                title=ft.Text("تسجيل خروج", font_family="Cairo"),
                on_click=lambda e: self.logout(),
            )
        )
        
        return ft.Container(
            content=ft.Column(controls, scroll=ft.ScrollMode.AUTO),
            width=250,
            bgcolor=ft.colors.BLUE_50,
            padding=10,
        )
    
    def navigate_to(self, route):
        """التنقل بين الصفحات"""
        page = self.page
        
        views_map = {
            "dashboard": self.dashboard_view,
            "pos": self.pos_view,
            "inventory": self.inventory_view,
            "invoices": self.invoices_view,
            "customers": self.customers_view,
            "suppliers": self.suppliers_view,
            "finance": self.finance_view,
            "maintenance": self.maintenance_view,
            "deposits": self.deposits_view,
            "reports": self.reports_view,
            "settings": self.settings_view,
        }
        
        if route in views_map:
            page.controls.clear()
            page.add(self.main_app_with_content(views_map[route]()))
            page.update()
    
    def main_app_with_content(self, content):
        """تطبيق رئيسي مع محتوى مخصص"""
        sidebar = self.create_sidebar()
        
        return ft.Row(
            controls=[
                sidebar,
                ft.VerticalDivider(width=1),
                ft.Container(
                    content=content,
                    expand=True,
                    padding=20,
                ),
            ],
            expand=True,
        )
    
    def dashboard_view(self):
        """لوحة التحكم"""
        # إحصائيات سريعة
        today_sales = self.db.fetch_one("SELECT SUM(total_amount) as total FROM invoices WHERE type='sale' AND date(date) = date('now')")
        total_products = self.db.fetch_one("SELECT COUNT(*) as count FROM products")
        pending_maintenance = self.db.fetch_one("SELECT COUNT(*) as count FROM maintenance_orders WHERE status='pending'")
        low_stock = self.db.fetch_one("SELECT COUNT(*) as count FROM products WHERE quantity <= min_stock AND min_stock > 0")
        
        stats_cards = [
            self.create_stat_card("مبيعات اليوم", f"{today_sales['total'] or 0:.2f} ر.س", ft.colors.GREEN, ft.icons.TRENDING_UP),
            self.create_stat_card("إجمالي المنتجات", str(total_products['count']), ft.colors.BLUE, ft.icons.INVENTORY),
            self.create_stat_card("صيانة قيد الانتظار", str(pending_maintenance['count']), ft.colors.ORANGE, ft.icons.BUILD),
            self.create_stat_card("نقص المخزون", str(low_stock['count']), ft.colors.RED, ft.icons.WARNING),
        ]
        
        return ft.Column([
            ft.Text("لوحة التحكم", size=24, weight=ft.FontWeight.BOLD),
            ft.Divider(),
            ft.Row(stats_cards, wrap=True, spacing=20),
            ft.Container(
                content=ft.Text("مرحباً بك في نظام ERP & POS المتكامل", size=16),
                padding=20,
                bgcolor=ft.colors.BLUE_50,
                border_radius=10,
                margin=ft.margin.only(top=20),
            ),
        ])
    
    def create_stat_card(self, title, value, color, icon):
        """إنشاء بطاقة إحصائية"""
        return ft.Container(
            content=ft.Column([
                ft.Row([
                    ft.Icon(icon, color=color, size=30),
                    ft.Text(title, size=14, color=ft.colors.GREY_700),
                ], alignment=ft.MainAxisAlignment.SPACE_BETWEEN),
                ft.Text(value, size=28, weight=ft.FontWeight.BOLD, color=color),
            ]),
            width=200,
            padding=20,
            bgcolor=ft.colors.WHITE,
            border_radius=10,
            shadow=ft.BoxShadow(blur_radius=10, color=ft.colors.BLACK12),
        )
    
    def pos_view(self):
        """نقطة البيع"""
        # حقل البحث عن منتج
        search_field = ft.TextField(
            label="بحث بالاسم أو الباركود",
            expand=True,
            on_change=lambda e: self.search_products(e.control.value),
        )
        
        # جدول المنتجات
        self.products_table = ft.DataTable(
            columns=[
                ft.DataColumn(ft.Text("المنتج")),
                ft.DataColumn(ft.Text("السعر")),
                ft.DataColumn(ft.Text("المخزون")),
                ft.DataColumn(ft.Text("إجراء")),
            ],
            rows=[],
        )
        
        # سلة التسوق
        self.cart_list = ft.ListView(expand=True, spacing=10)
        self.cart_total = ft.Text("الإجمالي: 0.00 ر.س", size=18, weight=ft.FontWeight.BOLD)
        
        def add_to_cart(product):
            self.add_to_cart_item(product)
        
        def complete_sale(e):
            self.complete_pos_sale()
        
        return ft.Column([
            ft.Text("نقطة البيع (POS)", size=24, weight=ft.FontWeight.BOLD),
            ft.Row([search_field, ft.ElevatedButton("بحث", icon=ft.icons.SEARCH)]),
            ft.Row([
                ft.Container(content=self.products_table, expand=2, height=400),
                ft.Container(
                    content=ft.Column([
                        ft.Text("سلة التسوق", size=18, weight=ft.FontWeight.BOLD),
                        self.cart_list,
                        self.cart_total,
                        ft.ElevatedButton("إتمام البيع", icon=ft.icons.CHECK, on_click=complete_sale),
                    ]),
                    expand=1,
                    padding=20,
                    bgcolor=ft.colors.BLUE_50,
                    border_radius=10,
                ),
            ], expand=True),
        ])
    
    def inventory_view(self):
        """إدارة المخزون"""
        def add_product(e):
            self.show_add_product_dialog()
        
        return ft.Column([
            ft.Row([
                ft.Text("إدارة المخزون", size=24, weight=ft.FontWeight.BOLD),
                ft.ElevatedButton("إضافة منتج", icon=ft.icons.ADD, on_click=add_product),
            ], alignment=ft.MainAxisAlignment.SPACE_BETWEEN),
            ft.Container(
                content=self.get_products_table(),
                height=500,
            ),
        ])
    
    def get_products_table(self):
        """جدول المنتجات"""
        products = self.db.fetch_all("SELECT * FROM products ORDER BY name")
        
        rows = []
        for p in products:
            rows.append(
                ft.DataRow(cells=[
                    ft.DataCell(ft.Text(p['name'])),
                    ft.DataCell(ft.Text(f"{p['selling_price']:.2f}")),
                    ft.DataCell(ft.Text(str(p['quantity']))),
                    ft.DataCell(ft.Row([
                        ft.IconButton(ft.icons.EDIT, icon_size=20),
                        ft.IconButton(ft.icons.DELETE, icon_size=20, icon_color=ft.colors.RED),
                    ])),
                ])
            )
        
        return ft.DataTable(
            columns=[
                ft.DataColumn(ft.Text("المنتج")),
                ft.DataColumn(ft.Text("سعر البيع")),
                ft.DataColumn(ft.Text("الكمية")),
                ft.DataColumn(ft.Text("إجراءات")),
            ],
            rows=rows,
        )
    
    def show_add_product_dialog(self):
        """نافذة إضافة منتج"""
        name_field = ft.TextField(label="اسم المنتج", expand=True)
        sku_field = ft.TextField(label="SKU", expand=True)
        barcode_field = ft.TextField(label="الباركود", expand=True)
        price_field = ft.TextField(label="سعر البيع", expand=True, keyboard_type=ft.KeyboardType.NUMBER)
        cost_field = ft.TextField(label="التكلفة", expand=True, keyboard_type=ft.KeyboardType.NUMBER)
        quantity_field = ft.TextField(label="الكمية", expand=True, keyboard_type=ft.KeyboardType.NUMBER)
        
        def save_product(e):
            try:
                self.db.execute("""
                    INSERT INTO products (name, sku, barcode, selling_price, cost_price, quantity)
                    VALUES (?, ?, ?, ?, ?, ?)
                """, (name_field.value, sku_field.value, barcode_field.value,
                      float(price_field.value or 0), float(cost_field.value or 0),
                      float(quantity_field.value or 0)))
                
                self.log_action("create", "products", self.db.conn.last_insert_rowid)
                page.snack_bar = ft.SnackBar(ft.Text("تم إضافة المنتج بنجاح"))
                page.snack_bar.open = True
                page.update()
            except Exception as ex:
                page.snack_bar = ft.SnackBar(ft.Text(f"خطأ: {str(ex)}"))
                page.snack_bar.open = True
                page.update()
        
        dialog = ft.AlertDialog(
            title=ft.Text("إضافة منتج جديد"),
            content=ft.Column([
                name_field, sku_field, barcode_field,
                ft.Row([price_field, cost_field, quantity_field]),
            ], tight=True),
            actions=[
                ft.TextButton("إلغاء", on_click=lambda e: self.close_dialog()),
                ft.ElevatedButton("حفظ", on_click=save_product),
            ],
        )
        
        page.overlay.append(dialog)
        dialog.open = True
        page.update()
    
    def close_dialog(self):
        """إغلاق النافذة"""
        if page.overlay:
            page.overlay.clear()
        page.update()
    
    def add_to_cart_item(self, product):
        """إضافة منتج للسلة"""
        # تطبيق بسيط للسلة
        pass
    
    def complete_pos_sale(self):
        """إتمام عملية بيع"""
        pass
    
    def customers_view(self):
        """إدارة العملاء"""
        def add_customer(e):
            self.show_add_customer_dialog()
        
        customers = self.db.fetch_all("SELECT * FROM customers ORDER BY name")
        
        rows = []
        for c in customers:
            rows.append(
                ft.DataRow(cells=[
                    ft.DataCell(ft.Text(c['name'])),
                    ft.DataCell(ft.Text(c['phone'] or '-')),
                    ft.DataCell(ft.Text(c['company'] or '-')),
                    ft.DataCell(ft.Text(f"{c['balance']:.2f}")),
                    ft.DataCell(ft.Row([
                        ft.IconButton(ft.icons.EDIT, icon_size=20),
                        ft.IconButton(ft.icons.DELETE, icon_size=20, icon_color=ft.colors.RED),
                    ])),
                ])
            )
        
        return ft.Column([
            ft.Row([
                ft.Text("إدارة العملاء", size=24, weight=ft.FontWeight.BOLD),
                ft.ElevatedButton("إضافة عميل", icon=ft.icons.ADD, on_click=add_customer),
            ], alignment=ft.MainAxisAlignment.SPACE_BETWEEN),
            ft.DataTable(
                columns=[
                    ft.DataColumn(ft.Text("الاسم")),
                    ft.DataColumn(ft.Text("الهاتف")),
                    ft.DataColumn(ft.Text("الشركة")),
                    ft.DataColumn(ft.Text("الرصيد")),
                    ft.DataColumn(ft.Text("إجراءات")),
                ],
                rows=rows,
            ),
        ])
    
    def show_add_customer_dialog(self):
        """نافذة إضافة عميل"""
        name_field = ft.TextField(label="الاسم", expand=True)
        phone_field = ft.TextField(label="الهاتف", expand=True)
        company_field = ft.TextField(label="الشركة", expand=True)
        
        def save_customer(e):
            try:
                self.db.execute("""
                    INSERT INTO customers (name, phone, company)
                    VALUES (?, ?, ?)
                """, (name_field.value, phone_field.value, company_field.value))
                
                self.log_action("create", "customers", self.db.conn.last_insert_rowid)
                page.snack_bar = ft.SnackBar(ft.Text("تم إضافة العميل بنجاح"))
                page.snack_bar.open = True
                page.update()
            except Exception as ex:
                page.snack_bar = ft.SnackBar(ft.Text(f"خطأ: {str(ex)}"))
                page.snack_bar.open = True
                page.update()
        
        dialog = ft.AlertDialog(
            title=ft.Text("إضافة عميل جديد"),
            content=ft.Column([name_field, phone_field, company_field], tight=True),
            actions=[
                ft.TextButton("إلغاء", on_click=lambda e: self.close_dialog()),
                ft.ElevatedButton("حفظ", on_click=save_customer),
            ],
        )
        
        page.overlay.append(dialog)
        dialog.open = True
        page.update()
    
    def suppliers_view(self):
        """إدارة الموردين"""
        return ft.Column([ft.Text("إدارة الموردين", size=24)])
    
    def finance_view(self):
        """المالية"""
        return ft.Column([ft.Text("النظام المالي", size=24)])
    
    def maintenance_view(self):
        """الصيانة"""
        return ft.Column([ft.Text("إدارة الصيانة", size=24)])
    
    def deposits_view(self):
        """الأمانات"""
        return ft.Column([ft.Text("إدارة الأمانات", size=24)])
    
    def reports_view(self):
        """التقارير"""
        return ft.Column([ft.Text("التقارير", size=24)])
    
    def settings_view(self):
        """الإعدادات"""
        return ft.Column([ft.Text("الإعدادات", size=24)])
    
    def log_action(self, action, entity, entity_id):
        """تسجيل عملية في Audit Log"""
        if self.current_user:
            self.db.execute("""
                INSERT INTO audit_log (user_id, user_name, action, entity, entity_id)
                VALUES (?, ?, ?, ?, ?)
            """, (self.current_user['id'], self.current_user['full_name'],
                  action, entity, entity_id))
    
    def logout(self):
        """تسجيل الخروج"""
        self.current_user = None
        page.controls.clear()
        page.add(self.build())
        page.update()


# ============================================
# تشغيل التطبيق
# ============================================

app_instance = None

def main(page: ft.Page):
    global app_instance
    app_instance = ERPPOSApp()
    app_instance.page = page
    
    page.title = "ERP & POS System"
    page.direction = ft.TextDirection.RTL
    page.theme_mode = ft.ThemeMode.LIGHT
    page.fonts = {
        "Cairo": "Cairo-Regular.ttf",
    }
    page.theme = ft.Theme(font_family="Cairo")
    
    page.add(app_instance.build())

if __name__ == "__main__":
    ft.app(target=main, view=ft.AppView.WEB_BROWSER)
