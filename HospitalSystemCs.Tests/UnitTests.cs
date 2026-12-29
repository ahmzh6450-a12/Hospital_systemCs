using System;
using System.Drawing;
using System.Windows.Forms;
using Hospital_systemCs;
using Hospital_systemCs.Services;
using Hospital_systemCs.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HospitalSystemCs.Tests
{
    [TestClass]
    public class UnitTests
    {
        [TestMethod]
        public void HashAndVerifyPassword_WorksWithUniqueSalt()
        {
            string h1 = SecurityHelper.HashPassword("Secret@2026");
            string h2 = SecurityHelper.HashPassword("Secret@2026");

            Assert.AreNotEqual(h1, h2);
            Assert.IsTrue(SecurityHelper.VerifyPassword("Secret@2026", h1));
            Assert.IsTrue(SecurityHelper.VerifyPassword("Secret@2026", h2));
            Assert.IsFalse(SecurityHelper.VerifyPassword("WrongPass", h1));
            Assert.IsFalse(SecurityHelper.VerifyPassword("Secret@2026", "invalid-hash"));
            Assert.IsFalse(SecurityHelper.VerifyPassword("", h1));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HashPassword_RejectsEmptyPassword()
        {
            SecurityHelper.HashPassword("");
        }

        [TestMethod]
        public void CalculateAgeParts_ComputesExactCalendarDifference()
        {
            var dob = new DateTime(1995, 5, 20);
            var today = new DateTime(2026, 3, 10);

            var (years, months, days) = GeneralClass.CalculateAgeParts(dob, today);

            Assert.AreEqual(30, years);
            Assert.AreEqual(9, months);
            // Feb 2026 has 28 days: 10 - 20 + 28 = 18
            Assert.AreEqual(18, days);
        }

        [TestMethod]
        public void CalculateAgeParts_ReturnsZeroForFutureDate()
        {
            var dob = new DateTime(2030, 1, 1);
            var today = new DateTime(2026, 12, 30);

            var (years, months, days) = GeneralClass.CalculateAgeParts(dob, today);

            Assert.AreEqual(0, years);
            Assert.AreEqual(0, months);
            Assert.AreEqual(0, days);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void LoadTableData_RejectsDisallowedTableIdentifier()
        {
            var gen = new GeneralClass();
            gen.LoadTableData("Users; DROP TABLE Users;--", "UserState");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetNewID_RejectsDisallowedColumnIdentifier()
        {
            var gen = new GeneralClass();
            gen.GetNewID("1=1; --", "Classes");
        }

        [TestMethod]
        public void AllForms_InitializeWithUnifiedThemeAndMinimumSize()
        {
            Form[] forms =
            {
                new MainPage(),
                new Users(),
                new Users_Search(),
                new Classes(),
                new Classes_Search(),
                new Jobs(),
                new Jobs_Search(),
                new LoginForm()
            };

            foreach (Form form in forms)
            {
                using (form)
                {
                    Assert.AreEqual(RightToLeft.Yes, form.RightToLeft, form.Name);
                    Assert.AreEqual(AppTheme.SurfaceBackground, form.BackColor, form.Name);
                    Assert.IsTrue(form.MinimumSize.Width >= 420, form.Name);
                    Assert.IsTrue(form.MinimumSize.Height >= 285, form.Name);
                    Assert.AreNotEqual(FormWindowState.Minimized, form.WindowState, form.Name);
                }
            }
        }
    }
}
