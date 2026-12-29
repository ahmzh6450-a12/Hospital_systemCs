using System;
using System.Data;
using System.Data.SqlClient;
using Hospital_systemCs;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HospitalSystemCs.Tests
{
    [TestClass]
    public class LocalDbIntegrationTests
    {
        private static string _testDbName;
        private static string _masterConn;

        [ClassInitialize]
        public static void ClassSetup(TestContext _)
        {
            _testDbName = "Hospitaldb_Test_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string testConn = $@"Server=(localdb)\MSSQLLocalDB;Database={_testDbName};Integrated Security=True;TrustServerCertificate=True;";
            _masterConn = @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";
            ConnClass.SetConnectionStringOverride(testConn);
            DatabaseInitializer.EnsureDatabaseReady();
        }

        [ClassCleanup]
        public static void ClassTeardown()
        {
            ConnClass.SetConnectionStringOverride(null);
            if (string.IsNullOrEmpty(_masterConn) || string.IsNullOrEmpty(_testDbName))
            {
                return;
            }
            try
            {
                SqlConnection.ClearAllPools();
                using (var con = new SqlConnection(_masterConn))
                using (var cmd = new SqlCommand(
                    $@"IF DB_ID(N'{_testDbName}') IS NOT NULL
                       BEGIN
                           ALTER DATABASE [{_testDbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                           DROP DATABASE [{_testDbName}];
                       END", con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Best-effort cleanup of temp test DB
            }
        }

        [TestMethod]
        public void SeededDatabase_AuthenticatesDefaultAdminAndStats()
        {
            var users = new UsersClass();
            var gen = new GeneralClass();

            Assert.IsTrue(users.AuthenticateProgramUser("admin", "admin123", out int userId, out string fullName));
            Assert.AreEqual(1, userId);
            Assert.IsFalse(string.IsNullOrWhiteSpace(fullName));
            Assert.IsFalse(users.AuthenticateProgramUser("admin", "wrong", out _, out _));

            var (uCount, cCount, jCount) = gen.GetDashboardStats();
            Assert.IsTrue(uCount >= 1);
            Assert.IsTrue(cCount >= 4);
            Assert.IsTrue(jCount >= 4);
        }

        [TestMethod]
        public void ClassesAndJobs_CrudAndSearchLifecycle()
        {
            var users = new UsersClass();
            var gen = new GeneralClass();

            int newClassId = gen.GetNewID("ClassID", "Classes");
            Assert.IsTrue(users.SaveOrUpdateClass(newClassId, "قسم الأشعة", out _));
            DataTable classSearch = users.SearchClassesData("الأشعة");
            Assert.AreEqual(1, classSearch.Rows.Count);

            Assert.IsTrue(users.SaveOrUpdateClass(newClassId, "قسم الأشعة المقطعية", out _));
            DataTable updatedClass = users.GetClassById(newClassId);
            Assert.AreEqual("قسم الأشعة المقطعية", updatedClass.Rows[0]["ClassName"].ToString());

            Assert.IsTrue(users.DeleteClassById(newClassId, out _));
            Assert.AreEqual(0, users.GetClassById(newClassId).Rows.Count);

            int newJobId = gen.GetNewID("JobID", "Jobs");
            Assert.IsTrue(users.SaveOrUpdateJob(newJobId, "فني مختبر", out _));
            DataTable jobSearch = users.SearchJobsData("مختبر");
            Assert.AreEqual(1, jobSearch.Rows.Count);

            Assert.IsTrue(users.DeleteJobById(newJobId, out _));
            Assert.AreEqual(0, users.GetJobById(newJobId).Rows.Count);
        }

        [TestMethod]
        public void Employee_SaveUpdateSearchAndDeleteLifecycle()
        {
            var users = new UsersClass();
            var gen = new GeneralClass();

            int empId = gen.GetNewID("UserID", "Users");
            var emp = new EmployeeRecord
            {
                UserID = empId,
                UserFullName = "د. سارة محمد",
                UserGender = "أنثى",
                UserPhone = "0551234567",
                UserAddress = "الرياض",
                UserBalance = 1500m,
                UserDOB = new DateTime(1992, 6, 15),
                UserAge = GeneralClass.FormatAgeArabic(new DateTime(1992, 6, 15), new DateTime(2026, 12, 30)),
                UserClassID = 1,
                UserClassName = "الطوارئ",
                UserJobID = 1,
                UserJobName = "طبيب أخصائي",
                UserContractMonthSalary = 14000m,
                UserSut = true,
                UserSun = true,
                UserForProgram = true,
                UserName = "sara_doc",
                PlainPassword = "DocPass!99",
                UserVacOrdinary = 21,
                UserVacCasual = 7,
                UserVacTotal = 28
            };

            Assert.IsTrue(users.SaveEmployee(emp, out string saveMsg), saveMsg);
            Assert.IsTrue(users.AuthenticateProgramUser("sara_doc", "DocPass!99", out int authId, out _));
            Assert.AreEqual(empId, authId);

            EmployeeRecord loaded = users.GetEmployeeById(empId);
            Assert.IsNotNull(loaded);
            Assert.AreEqual("د. سارة محمد", loaded.UserFullName);
            Assert.AreEqual(28, loaded.UserVacTotal);

            // Update without changing password keeps existing password working
            loaded.UserContractMonthSalary = 15500m;
            loaded.PlainPassword = string.Empty;
            Assert.IsTrue(users.UpdateEmployee(loaded, out string updMsg), updMsg);
            Assert.IsTrue(users.AuthenticateProgramUser("sara_doc", "DocPass!99", out _, out _));

            DataTable searchRows = users.SearchEmployeesData("0551234567");
            Assert.AreEqual(1, searchRows.Rows.Count);
            Assert.AreEqual(15500m, Convert.ToDecimal(searchRows.Rows[0]["UserContractMonthSalary"]));

            Assert.IsTrue(users.DeleteEmployeeById(empId, out _));
            Assert.IsNull(users.GetEmployeeById(empId));
        }
    }
}
