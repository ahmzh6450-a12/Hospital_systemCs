using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Hospital_systemCs.Services
{
    public static class EmployeePrintService
    {
        public static void ShowPrintPreview(IWin32Window owner, EmployeeRecord emp)
        {
            var doc = new PrintDocument
            {
                DocumentName = $"بطاقة موظف - {emp.UserFullName}"
            };

            doc.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                using (var titleFont = new Font("Tahoma", 16, FontStyle.Bold))
                using (var sectionFont = new Font("Tahoma", 11, FontStyle.Bold))
                using (var bodyFont = new Font("Tahoma", 10.5F, FontStyle.Regular))
                using (var rtl = new StringFormat(StringFormatFlags.DirectionRightToLeft))
                {
                    float right = ev.MarginBounds.Right;
                    float left = ev.MarginBounds.Left;
                    float y = ev.MarginBounds.Top;

                    g.DrawString("نظام إدارة المستشفى - بطاقة بيانات الموظف", titleFont, Brushes.Teal, right, y, rtl);
                    y += 42;
                    g.DrawLine(Pens.Gray, left, y, right, y);
                    y += 18;

                    string[] lines =
                    {
                        $"رقم الموظف: {emp.UserID}",
                        $"الاسم الكامل: {emp.UserFullName}",
                        $"النوع: {emp.UserGender}   |   الهاتف: {emp.UserPhone}",
                        $"العنوان: {emp.UserAddress}",
                        $"تاريخ الميلاد: {emp.UserDOB:yyyy-MM-dd}   |   العمر: {emp.UserAge}",
                        $"القسم التابع: {emp.UserClassName}   |   الوظيفة: {emp.UserJobName}",
                        $"الراتب الشهري: {emp.UserContractMonthSalary:N2}   |   الرصيد الحالي: {emp.UserBalance:N2}",
                        $"رصيد الإجازات — الاعتيادية: {emp.UserVacOrdinary}   |   العارضة: {emp.UserVacCasual}   |   الإجمالي: {emp.UserVacTotal}"
                    };

                    foreach (string line in lines)
                    {
                        g.DrawString(line, bodyFont, Brushes.Black, right, y, rtl);
                        y += 30;
                    }

                    y += 10;
                    g.DrawString("أيام العمل المسجلة:", sectionFont, Brushes.DarkSlateGray, right, y, rtl);
                    y += 28;

                    string[] days =
                    {
                        emp.UserSut ? $"السبت ({emp.UserSutFrom} - {emp.UserSutTO})" : null,
                        emp.UserSun ? $"الأحد ({emp.UserSunFrom} - {emp.UserSunTo})" : null,
                        emp.UserMon ? $"الاثنين ({emp.UserMonFrom} - {emp.UserMonTo})" : null,
                        emp.UserTue ? $"الثلاثاء ({emp.UserTueFrom} - {emp.UserTueTo})" : null,
                        emp.UserWed ? $"الأربعاء ({emp.UserWedFrom} - {emp.UserWedTo})" : null,
                        emp.UserThu ? $"الخميس ({emp.UserThuFrom} - {emp.UserThuTo})" : null,
                        emp.UserFri ? $"الجمعة ({emp.UserFriFrom} - {emp.UserFriTo})" : null
                    };

                    foreach (string d in days)
                    {
                        if (d != null)
                        {
                            g.DrawString("• " + d, bodyFont, Brushes.Black, right - 10, y, rtl);
                            y += 24;
                        }
                    }
                }
            };

            using (var preview = new PrintPreviewDialog { Document = doc, Width = 840, Height = 640 })
            {
                preview.ShowDialog(owner);
            }
        }
    }
}
