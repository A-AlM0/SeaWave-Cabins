<p align="center">
  <img src="wwwroot/images/logo.png" alt="SeaWave Cabins Logo" width="220" />
</p>

<h1 align="center">🌊 SeaWave Cabins | كبائن موج البحر</h1>

<p align="center">
  <b>منصة ذكية ومتكاملة لإدارة وحجز الكبائن والشاليهات البحرية</b><br>
  <b>A Modern & Smart Beach Cabins Booking and Management System</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-blue?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/Entity%20Framework-Core%2010-6C287E?style=for-the-badge&logo=nuget&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC292B?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Bootstrap-5%20RTL%20%2F%20LTR-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" alt="Bootstrap" />
  <img src="https://img.shields.io/badge/Languages-Arabic%20%7C%20English-2ea44f?style=for-the-badge" alt="Localization" />
</p>

---

## 📖 نبذة عن المشروع (About The Project)

**SeaWave Cabins (كبائن موج البحر)** هو تطبيق ويب متكامل مبني باستخدام أحدث تقنيات مايكروسوفت **ASP.NET Core 10 MVC**. يتيح التطبيق للمستخدمين والزوار استكشاف وحجز الكبائن والشاليهات الساحلية بكل سهولة، بالإضافة إلى لوحة تحكم إدارية احترافية وشاملة لإدارة الكبائن، الحجوزات، الإيرادات والمستخدمين.

يدعم النظام التوطين وتعدد اللغات بشكل كامل (**العربية والإنجليزية**) مع ضبط تلقائي للاتجاه (**RTL & LTR**)، ومصمم بواجهة عصرية مستوحاة من أجواء الشواطئ وأمواج البحر.

---

## ✨ المميزات الرئيسية (Key Features)

### 🏖️ للمستخدمين والضيوف (For Guests & Customers)
- **تصفح الكبائن:** استعراض الكبائن المتاحة، تفاصيلها، طاقتها الاستيعابية، أسعارها باليوم، ومعرض الصور.
- **مواقع الكبائن على الخريطة:** إمكانية الانتقال المباشر إلى موقع الكابينة الجغرافي عبر خرائط Google.
- **نظام حجز ذكي:** اختيار تواريخ الوصول والمغادرة مع احتساب تلقائي للتكلفة الإجمالية بناءً على عدد الأيام.
- **منع تداخل الحجوزات:** خوارزمية ذكية تمنع حجز الكابينة في نفس التواريخ المحجوزة مسبقاً.
- **إدارة الحجوزات الشخصية:** صفحة خاصة للمستخدم لعرض حجوزاته السابقة والحالية ومتابعة حالتها (مؤكد / ملغي).
- **تجربة ثنائية اللغة:** التبديل الفوري بين اللغة العربية والإنجليزية مع حفظ التفضيل عبر الكوكيز.

### 🛡️ للوحة الإدارة (For Administrators)
- **لوحة معلومات وإحصائيات (Dashboard):**
  - إجمالي الكبائن المتاحة والمشغولة.
  - عدد الحجوزات المؤكدة.
  - إجمالي الإيرادات المالية (Revenue).
  - إجمالي المستخدمين المسجلين.
- **إدارة الكبائن (Cabins Management):**
  - إضافة، تعديل، حذف، وعرض تفاصيل الكبائن.
  - رفع وتحديث صور الكبائن.
  - تفعيل أو تعطيل توفر الكابينة بنقرة زر.
- **إدارة الحجوزات (Bookings Management):**
  - استعراض جميع حجوزات العملاء وتفاصيلها.
  - تأكيد أو إلغاء الحجز أو حذفه بشكل فوري عبر AJAX دون إعادة تحميل الصفحة.
  - التحقق التلقائي من عدم تداخل الحجوزات عند تأكيد أي حجز.
- **إدارة المستخدمين والصلاحيات (User & Role Management):**
  - استعراض قائمة المستخدمين والتحكم في صلاحياتهم وأدوارهم (`Admin` أو `Customer`).

---

## 🛠️ التقنيات المستخدمة (Tech Stack)

| التقنية | الاستخدام |
| :--- | :--- |
| **ASP.NET Core 10 (MVC)** | إطار العمل الأساسي للواجهات والخلفية البرمجية |
| **C# 14 / .NET 10** | لغة البرمجة الرئيسية |
| **Entity Framework Core 10** | أداة تخطيط الكائنات العلائقية (ORM) وإدارة قواعد البيانات |
| **Microsoft SQL Server** | قاعدة البيانات العلائقية الرئيسية |
| **ASP.NET Core Identity** | نظام المصادقة، التشفير، وإدارة الصلاحيات والأدوار |
| **Bootstrap 5 (RTL & LTR)** | بناء وتنسيق الواجهات التفاعلية المتجاوبة مع كافة الشاشات |
| **Bootstrap Icons & SVG Waves** | الأيقونات الجمالية وتصاميم الأمواج البحرية المتناسقة |
| **ASP.NET Localization (.resx)** | الترجمة المتكاملة بين اللغتين العربية والإنجليزية |

---

## 📂 هيكلة المشروع (Project Structure)

```text
SmartBeachCabins/
├── Areas/
│   └── Admin/                    # لوحة تحكم الإدارة (Admin Area)
│       ├── Controllers/          # متحكمات لوحة الإدارة (Dashboard, Cabins, Bookings, Users)
│       └── Views/                # واجهات لوحة الإدارة
├── Controllers/                  # متحكمات الواجهة العامة (Home, Cabins, Bookings)
├── Data/                         # سياق قاعدة البيانات (DbContext) والبيانات الأولية (SeedData)
├── Migrations/                   # ملفات الترحيل الخاصة بـ EF Core
├── Models/                       # نماذج البيانات (Cabin, Booking, ApplicationUser)
├── Resources/                    # ملفات الترجمة والتوطين (.resx) للعربية والإنجليزية
├── Services/                     # الخدمات الإضافية (EmailSender وغيرها)
├── Views/                        # صفحات الواجهة الرئيسية وتخطيطات Razor
└── wwwroot/                      # الملفات الثابتة (CSS, JS, صور الكبائن والشعار)
```

---

## 🚀 التشغيل والتثبيت (Getting Started)

### المتطلبات المسبقة (Prerequisites)
- تثبيت [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- تثبيت [SQL Server](https://www.microsoft.com/sql-server/) (LocalDB أو Express أو SQL Server Developer).
- بيئة تطوير متكاملة مثل [Visual Studio 2022/2025](https://visualstudio.microsoft.com/) أو [Visual Studio Code](https://code.visualstudio.com/) أو [JetBrains Rider](https://www.jetbrains.com/rider/).

---

### خطوات التثبيت والتشغيل (Installation & Setup)

1. **استنساخ المشروع (Clone the Repository):**
   ```bash
   git clone https://github.com/A-AlM0/SeaWave-Cabins.git
   cd SeaWave-Cabins
   ```

2. **تحديث سلسلة الاتصال (Connection String):**
   افتح ملف `appsettings.json` وتأكد من ملائمة سلسلة الاتصال بقاعدة البيانات الخاصة بك:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=SmartBeachCabins;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **تطبيق ترحيلات قاعدة البيانات (Run Database Migrations):**
   قم بتحديث قاعدة البيانات لإنشاء الجداول والبيانات:
   ```bash
   dotnet ef database update
   ```

4. **تشغيل التطبيق (Run Application):**
   ```bash
   dotnet run
   ```
   أو قم بالضغط على **F5** في Visual Studio.

5. **فتح الموقع في المتصفح:**
   انتقل إلى: `https://localhost:7198` أو `http://localhost:5198` (أو المنفذ المحدد في ملف `launchSettings.json`).

---

## 🔑 الحساب الإداري الافتراضي (Default Admin Account)

عند تشغيل المشروع لأول مرة، يقوم التطبيق تلقائياً (`SeedData`) بإنشاء الأدوار الأساسية وحساب المدير الافتراضي التالي:

- **البريد الإلكتروني:** `admin@beachcabins.com`
- **كلمة المرور:** `Admin@123`
- **مسار لوحة الإدارة:** `/Admin`

---

## 🤝 المساهمة (Contributing)

نرحب دائماً بالمساهمات! للمساهمة:
1. قم بعمل **Fork** للمشروع.
2. أنشئ فرعاً جديداً لميزتك: `git checkout -b feature/AmazingFeature`.
3. احفظ التغييرات: `git commit -m 'Add some AmazingFeature'`.
4. ارفع الفرع: `git push origin feature/AmazingFeature`.
5. افتح **Pull Request** لمناقشة التعديلات ودمجها.

---

## 📄 الترخيص (License)

تم تطوير هذا المشروع للأغراض التعليمية والتطبيقية، ومتاح بموجب ترخيص مفتوح المصدر للاستخدام والتطوير.
