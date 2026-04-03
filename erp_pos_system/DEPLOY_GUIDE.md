# 📤 دليل النشر إلى GitHub

## الخطوة 1: إنشاء مستودع على GitHub
1. افتح https://github.com
2. سجل الدخول لحسابك
3. انقر على **+** في الزاوية العلوية → **New repository**
4. اكتب اسم المستودع: `erp-pos-system`
5. اختر **Public** أو **Private**
6. ⚠️ **لا تُفعّل** إضافة README أو .gitignore
7. انقر **Create repository**

## الخطوة 2: نسخ رابط المستودع
بعد الإنشاء، ستظهر صفحة بها رابط يشبه:
```
https://github.com/YOUR_USERNAME/erp-pos-system.git
```

## الخطوة 3: ربط المستودع المحلي بـ GitHub

افتح التيرمينال ونفذ:

```bash
cd /workspace/erp_pos_system

# إزالة أي remote قديم
git remote remove origin 2>/dev/null || true

# إضافة الرابط الجديد (استبدل YOUR_USERNAME باسم المستخدم الخاص بك)
git remote add origin https://github.com/YOUR_USERNAME/erp-pos-system.git

# التأكد من أن الفرع الرئيسي هو main
git branch -M main

# الدفع إلى GitHub
git push -u origin main
```

## الخطوة 4: حل مشكلة المصادقة

إذا طُلب منك اسم المستخدم وكلمة المرور:

### الطريقة أ: استخدام Personal Access Token (موصى به)
1. اذهب إلى: https://github.com/settings/tokens
2. انقر **Generate new token (classic)**
3. اسم التوكن: `ERP-POS-Token`
4. الصلاحيات: ضع علامة على **repo** فقط
5. انقر **Generate token**
6. **انسخ التوكن** (يبدأ بـ `ghp_...`) - لن يظهر مرة أخرى!

عندما يطلب Git كلمة المرور، **الصق التوكن** بدلاً من كلمة المرور.

### الطريقة ب: استخدام SSH (أكثر أماناً)
```bash
# توليد مفتاح SSH
ssh-keygen -t ed25519 -C "your_email@example.com"

# عرض المفتاح العام
cat ~/.ssh/id_ed25519.pub

# انسخ المحتوى وأضفه في: https://github.com/settings/keys

# غيّر رابط المستودع إلى SSH
git remote set-url origin git@github.com:YOUR_USERNAME/erp-pos-system.git

# ادفع الآن
git push -u origin main
```

## الخطوة 5: التحقق من النجاح

بعد الدفع الناجح، ستظهر رسالة مثل:
```
Enumerating objects: 10, done.
Counting objects: 100% (10/10), done.
To https://github.com/YOUR_USERNAME/erp-pos-system.git
 * [new branch]      main -> main
Branch 'main' set up to track remote branch 'main' from 'origin'.
```

افتح رابط المستودع على GitHub وتأكد من ظهور الملفات!

---

## 🔧 حل المشاكل الشائعة

### المشكلة: "refusing to merge unrelated histories"
```bash
git pull origin main --allow-unrelated-histories
git push -u origin main
```

### المشكلة: "permission denied"
```bash
# تأكد من استخدام Token وليس كلمة المرور
# أو استخدم SSH بدلاً من HTTPS
```

### المشكلة: "branch is protected"
```bash
# اذهب إلى إعدادات المستودع على GitHub
# Settings → Branches → Remove protection rules
# أو ادفع لفرع آخر:
git checkout -b development
git push -u origin development
```

---

## 📦 تنزيل المشروع من GitHub (للآخرين)

أي شخص يريد تنزيل المشروع:

```bash
git clone https://github.com/YOUR_USERNAME/erp-pos-system.git
cd erp-pos-system
python -m venv venv
source venv/bin/activate  # Linux/Mac
# أو
venv\Scripts\activate     # Windows

pip install -r requirements.txt
python main.py
```

---

## ⚠️ ملاحظات مهمة

1. **قاعدة البيانات** (`erp_pos.db`) موجودة في `.gitignore` - لن تُرفع إلى GitHub
2. **ملفات البيئة الافتراضية** (`venv/`) أيضاً مستبعدة
3. كل مطور سينشئ قاعدة بيانات جديدة محلياً عند أول تشغيل
4. لحفظ البيانات المهمة، استخدم ميزة **النسخ الاحتياطي** في النظام

---

## 🎯 النتيجة المتوقعة

بعد اتباع الخطوات، سيكون لديك:
- ✅ مستودع على GitHub يحتوي على كود المصدر
- ✅ يمكن للآخرين استنساخه وتشغيله
- ✅ يمكنك التحديث والدفع بسهولة
- ✅ نسخة احتياطية سحابية من الكود

