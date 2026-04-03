# 📥 دليل تثبيت وتشغيل النظام

## المتطلبات الأساسية
- Python 3.8 أو أحدث
- نظام تشغيل: Windows / macOS / Linux

---

## الطريقة 1: التثبيت من GitHub (للمستخدمين)

### الخطوة 1: تنزيل المشروع
```bash
git clone https://github.com/YOUR_USERNAME/erp-pos-system.git
cd erp-pos-system
```

أو قم بتنزيل الملف ZIP من GitHub وفك الضغط عنه.

### الخطوة 2: إنشاء البيئة الافتراضية

**على Windows:**
```cmd
python -m venv venv
venv\Scripts\activate
```

**على macOS/Linux:**
```bash
python3 -m venv venv
source venv/bin/activate
```

### الخطوة 3: تثبيت المكتبات
```bash
pip install -r requirements.txt
```

### الخطوة 4: تشغيل التطبيق
```bash
python main.py
```

---

## الطريقة 2: التثبيت المباشر (بدون Git)

### على Windows:
1. حمّل Python من https://python.org
2. افتح PowerShell في مجلد المشروع
3. نفذ الأوامر التالية:
```powershell
python -m venv venv
.\venv\Scripts\activate
pip install tkinter qrcode pillow pandas reportlab openpyxl
python main.py
```

### على macOS:
```bash
brew install python
python3 -m venv venv
source venv/bin/activate
pip3 install tkinter qrcode pillow pandas reportlab openpyxl
python3 main.py
```

### على Linux (Ubuntu/Debian):
```bash
sudo apt update
sudo apt install python3 python3-pip python3-tk python3-venv
python3 -m venv venv
source venv/bin/activate
pip install qrcode pillow pandas reportlab openpyxl
python main.py
```

---

## 🔐 بيانات الدخول الافتراضية

بعد تشغيل التطبيق لأول مرة:
- **اسم المستخدم:** `admin`
- **كلمة المرور:** `admin`

⚠️ **غيّر كلمة المرور فوراً من الإعدادات!**

---

## 📁 هيكل الملفات بعد التثبيت

```
erp-pos-system/
├── main.py              # ملف التشغيل الرئيسي
├── erp_pos.db          # قاعدة البيانات (تُنشأ تلقائياً)
├── requirements.txt    # قائمة المكتبات
├── README.md          # دليل الاستخدام
├── DEPLOY_GUIDE.md    # دليل النشر لـ GitHub
├── INSTALL_GUIDE.md   # دليل التثبيت (هذا الملف)
├── .gitignore         # ملفات Git المستبعدة
└── venv/              # البيئة الافتراضية
```

---

## 🛠️ حل المشاكل الشائعة

### المشكلة: "No module named 'tkinter'"
**الحل:**
- Windows: أعد تثبيت Python مع تفعيل خيار tcl/tk
- Linux: `sudo apt install python3-tk`
- macOS: `brew install python-tk`

### المشكلة: "Permission denied" عند التشغيل
**الحل:**
```bash
chmod +x main.py
python main.py
```

### المشكلة: قاعدة البيانات لا تُنشأ
**الحل:**
احذف ملف `erp_pos.db` وأعد تشغيل التطبيق - سيتم إنشاؤه تلقائياً.

### المشكلة: اللغة العربية تظهر بشكل خاطئ
**الحل:**
تأكد من تثبيت خط Cairo أو أي خط عربي على النظام.

---

## 💾 النسخ الاحتياطي للبيانات

### طريقة 1: نسخ قاعدة البيانات يدوياً
```bash
# انسخ ملف erp_pos.db إلى مكان آمن
cp erp_pos.db backup_$(date +%Y%m%d).db
```

### طريقة 2: من داخل التطبيق
استخدم ميزة **النسخ الاحتياطي** في قسم الإعدادات.

---

## 🔄 التحديث من GitHub

إذا كان لديك نسخة قديمة وتريد التحديث:

```bash
git pull origin main
# ثم أعد تشغيل التطبيق
python main.py
```

---

## 📞 الدعم الفني

للحصول على المساعدة:
1. راجع ملف `README.md`
2. تحقق من `DEPLOY_GUIDE.md` للنشر على GitHub
3. افتح Issue على GitHub للمشروع

---

## ✅ التحقق من نجاح التثبيت

بعد التشغيل، يجب أن ترى:
- ✅ شاشة تسجيل الدخول
- ✅ إمكانية الدخول بـ admin/admin
- ✅ لوحة التحكم Dashboard
- ✅ جميع القوائم الجانبية تعمل

