# نظام إدارة المستشفى - شؤون الموظفين (`Hospital systemCs`)

تطبيق سطح مكتب مبني على **C# 7.3** و**.NET Framework 4.7.2** (`Windows Forms`) لإدارة شؤون الموظفين والأقسام والوظائف في المستشفى مع قاعدة بيانات **SQL Server / LocalDB**.

## المميزات المكتملة

- **لوحة التحكم (`MainPage`):** عرض إحصائيات الموظفين والأقسام والوظائف مباشرةً، وحالة الاتصال بقاعدة البيانات، وأزرار وصول سريع، وتبديل المستخدم.
- **إدارة الموظفين (`Users` و`Users_Search`):**
  - إضافة وتعديل وحذف الموظفين مع ربطهم بالأقسام والوظائف عبر شاشات الاختيار (`Classes_Search`، `Jobs_Search`).
  - حساب العمر الدقيق تلقائياً من تاريخ الميلاد، وحساب إجمالي رصيد الإجازات (الاعتيادية + العارضة).
  - حفظ جدول الدوام الأسبوعي (السبت–الجمعة من/إلى) والراتب الشهري.
  - تفعيل دخول الموظفين للبرنامج بتجزئة كلمات المرور باستخدام **PBKDF2 (`Rfc2898DeriveBytes`)** مع ملح عشوائي.
  - معاينة وطباعة بطاقة الموظف مباشرةً (`PrintPreviewDialog` + `PrintDocument`).
- **إدارة الأقسام (`Classes` و`Classes_Search`) والوظائف (`Jobs` و`Jobs_Search`):** إضافة، تعديل، حذف مع تأكيد، وبحث فوري.
- **الأمان والتهيئة التلقائية (`DatabaseInitializer` و`database.sql`):**
  - جميع الاستعلامات معرّفة بوسائط (`SqlParameter`) لمنع حقن SQL.
  - إنشاء قاعدة البيانات `Hospitaldb` والجداول والبيانات الأولية تلقائياً عند أول تشغيل على LocalDB (`(localdb)\MSSQLLocalDB`)، مع قابلية تعديل نص الاتصال في `App.config`.
  - الحساب الافتراضي لتجربة تسجيل الدخول: `admin` / `admin123`.

## التشغيل والبناء

1. تأكد من تثبيت **.NET Framework 4.7.2** و**SQL Server LocalDB** (أو SQL Server، وعدّل `HospitalDb` في `Hospital systemCs\App.config`).
2. يمكنك أيضاً تنفيذ [`database.sql`](./database.sql) يدوياً على SQL Server.
3. للبناء والاختبار من PowerShell:

```powershell
MSBuild.exe "Hospital systemCs.sln" /t:Rebuild /p:Configuration=Debug
vstest.console.exe "HospitalSystemCs.Tests\bin\Debug\HospitalSystemCs.Tests.dll"
```
