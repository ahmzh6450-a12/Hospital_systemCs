using System;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DatabaseInitializer.EnsureDatabaseReady();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"تعذر تهيئة قاعدة البيانات تلقائياً:\n{ex.Message}\n\n" +
                    "يمكنك تعديل نص الاتصال في ملف App.config أو تشغيل database.sql يدوياً على SQL Server.",
                    "تنبيه قاعدة البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new MainPage());
        }
    }
}
