# نظام إدارة المستشفى - شؤون الموظفين (`Hospital systemCs`)

تطبيق سطح مكتب مبني على **C# 7.3** و**.NET Framework 4.7.2** (`Windows Forms`) لإدارة شؤون الموظفين والأقسام والوظائف في المستشفى مع قاعدة بيانات **SQL Server / LocalDB**.

## الهيكلة والمركزية

- **`UI/AppTheme.cs`:** نظام تصميم مركزي موحّد (قاعدة توزيع الألوان 60-30-10، ألوان دلالية، خطوط موحدة، وتنسيق قياسي للشاشات والجداول والأزرار) مع تخطيطات متجاوبة (`TableLayoutPanel` و`Dock`) في جميع الشاشات الثماني.
- **`Repositories/`:** طبقة الوصول للبيانات (`SqlHelper`، `DepartmentRepository`، `JobRepository`، `EmployeeRepository`) باستعلامات معرّفة بوسائط (`SqlParameter`) لمنع حقن SQL، مع `UsersClass` و`GeneralClass` كواجهات متوافقة.
- **`Services/`:** خدمات منفصلة للمجال (`AgeCalculator`، `EmployeePrintService`).
- **`ConnClass.cs` و`DatabaseInitializer.cs` و`SecurityHelper.cs`:** قراءة نص الاتصال من `App.config`، التهيئة التلقائية لقاعدة البيانات `Hospitaldb` والبيانات الأولية، وتجزئة كلمات المرور عبر **PBKDF2 (`Rfc2898DeriveBytes`)**.

## المميزات

- **لوحة التحكم (`MainPage`):** إحصائيات حية للموظفين والأقسام والوظائف، حالة الاتصال بقاعدة البيانات، وأزرار وصول سريع متجاوبة.
- **إدارة الموظفين (`Users` و`Users_Search`):** إضافة، تعديل، حذف، بحث فوري، اختيار القسم والوظيفة، حساب العمر الدقيق، جدول الدوام الأسبوعي، جمع رصيد الإجازات تلقائياً، صلاحية الدخول للبرنامج، ومعاينة/طباعة بطاقة الموظف.
- **إدارة الأقسام (`Classes` و`Classes_Search`) والوظائف (`Jobs` و`Jobs_Search`):** واجهات متناسقة ومتجاوبة مع البحث الفوري والاختيار.
- **تسجيل الدخول (`LoginForm`):** الحساب الافتراضي `admin` / `admin123`.

## التشغيل والبناء

1. تأكد من تثبيت **.NET Framework 4.7.2** و**SQL Server LocalDB** (أو SQL Server، وعدّل `HospitalDb` في `Hospital systemCs\App.config`).
2. يمكنك أيضاً تنفيذ [`database.sql`](./database.sql) يدوياً على SQL Server.
3. للبناء والاختبار من PowerShell:

```powershell
MSBuild.exe "Hospital systemCs.sln" /t:Rebuild /p:Configuration=Debug
vstest.console.exe "HospitalSystemCs.Tests\bin\Debug\HospitalSystemCs.Tests.dll"
```
