using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Hospital_systemCs
{
    public static class DatabaseInitializer
    {
        private static readonly Regex SafeDbName = new Regex(@"^[A-Za-z0-9_]+$", RegexOptions.Compiled);

        public static void EnsureDatabaseReady()
        {
            string dbName = ConnClass.GetDatabaseName();
            if (!SafeDbName.IsMatch(dbName))
            {
                throw new InvalidOperationException("Unsupported database name in connection string.");
            }

            using (var masterCon = ConnClass.CreateMasterConnection())
            {
                masterCon.Open();
                using (var cmd = new SqlCommand(
                    $"IF DB_ID(N'{dbName}') IS NULL CREATE DATABASE [{dbName}];",
                    masterCon))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                EnsureSchema(con);
                SeedDefaults(con);
            }
        }

        private static void EnsureSchema(SqlConnection con)
        {
            const string sql = @"
IF OBJECT_ID(N'dbo.Classes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Classes (
        ClassID          INT           NOT NULL PRIMARY KEY,
        ClassName        NVARCHAR(100) NOT NULL,
        ClassDate        VARCHAR(20)   NULL,
        ClassTime        VARCHAR(30)   NULL,
        ClassCurrentUser INT           NULL,
        ClassState       BIT           NOT NULL CONSTRAINT DF_Classes_ClassState DEFAULT (1)
    );
END

IF OBJECT_ID(N'dbo.Jobs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Jobs (
        JobID          INT           NOT NULL PRIMARY KEY,
        JobName        NVARCHAR(100) NOT NULL,
        JobDate        VARCHAR(20)   NULL,
        JobTime        VARCHAR(30)   NULL,
        JobCurrentUser INT           NULL,
        JobState       BIT           NOT NULL CONSTRAINT DF_Jobs_JobState DEFAULT (1)
    );
END

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID                  INT            NOT NULL PRIMARY KEY,
        UserFullName            NVARCHAR(150)  NOT NULL,
        UserGender              NVARCHAR(20)   NULL,
        UserPhone               VARCHAR(30)    NULL,
        UserAddress             NVARCHAR(250)  NULL,
        UserBalance             DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Users_Balance DEFAULT (0),
        UserDOB                 DATE           NULL,
        UserAge                 NVARCHAR(80)   NULL,
        UserClassID             INT            NULL,
        UserClassName           NVARCHAR(100)  NULL,
        UserJobID               INT            NULL,
        UserJobName             NVARCHAR(100)  NULL,
        UserContractMonthSalary DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Users_Salary DEFAULT (0),
        UserSut                 BIT            NOT NULL CONSTRAINT DF_Users_Sut DEFAULT (0),
        UserSutFrom             VARCHAR(20)    NULL,
        UserSutTO               VARCHAR(20)    NULL,
        UserSun                 BIT            NOT NULL CONSTRAINT DF_Users_Sun DEFAULT (0),
        UserSunFrom             VARCHAR(20)    NULL,
        UserSunTo               VARCHAR(20)    NULL,
        UserMon                 BIT            NOT NULL CONSTRAINT DF_Users_Mon DEFAULT (0),
        UserMonFrom             VARCHAR(20)    NULL,
        UserMonTo               VARCHAR(20)    NULL,
        UserTue                 BIT            NOT NULL CONSTRAINT DF_Users_Tue DEFAULT (0),
        UserTueFrom             VARCHAR(20)    NULL,
        UserTueTo               VARCHAR(20)    NULL,
        UserWed                 BIT            NOT NULL CONSTRAINT DF_Users_Wed DEFAULT (0),
        UserWedFrom             VARCHAR(20)    NULL,
        UserWedTo               VARCHAR(20)    NULL,
        UserThu                 BIT            NOT NULL CONSTRAINT DF_Users_Thu DEFAULT (0),
        UserThuFrom             VARCHAR(20)    NULL,
        UserThuTo               VARCHAR(20)    NULL,
        UserFri                 BIT            NOT NULL CONSTRAINT DF_Users_Fri DEFAULT (0),
        UserFriFrom             VARCHAR(20)    NULL,
        UserFriTo               VARCHAR(20)    NULL,
        UserForProgram          BIT            NOT NULL CONSTRAINT DF_Users_Program DEFAULT (0),
        UserName                NVARCHAR(80)   NULL,
        UserPasswordHash        NVARCHAR(256)  NULL,
        UserVacOrdinary         INT            NOT NULL CONSTRAINT DF_Users_VacOrd DEFAULT (0),
        UserVacCasual           INT            NOT NULL CONSTRAINT DF_Users_VacCas DEFAULT (0),
        UserVacTotal            INT            NOT NULL CONSTRAINT DF_Users_VacTot DEFAULT (0),
        UserDate                VARCHAR(20)    NULL,
        UserTime                VARCHAR(30)    NULL,
        UserCurrentUser         INT            NULL,
        UserState               BIT            NOT NULL CONSTRAINT DF_Users_UserState DEFAULT (1),
        CONSTRAINT FK_Users_Classes FOREIGN KEY (UserClassID) REFERENCES dbo.Classes (ClassID),
        CONSTRAINT FK_Users_Jobs    FOREIGN KEY (UserJobID)   REFERENCES dbo.Jobs (JobID)
    );
END";
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaults(SqlConnection con)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var checkClasses = new SqlCommand("SELECT COUNT(*) FROM dbo.Classes", con))
            {
                if (Convert.ToInt32(checkClasses.ExecuteScalar()) == 0)
                {
                    const string insertClasses = @"
INSERT INTO dbo.Classes (ClassID, ClassName, ClassDate, ClassTime, ClassCurrentUser, ClassState)
VALUES
    (1, N'الطوارئ', @d, @t, 1, 1),
    (2, N'الباطنية', @d, @t, 1, 1),
    (3, N'الجراحة', @d, @t, 1, 1),
    (4, N'الإدارة العامة', @d, @t, 1, 1);";
                    using (var cmd = new SqlCommand(insertClasses, con))
                    {
                        cmd.Parameters.AddWithValue("@d", today);
                        cmd.Parameters.AddWithValue("@t", nowTime);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            using (var checkJobs = new SqlCommand("SELECT COUNT(*) FROM dbo.Jobs", con))
            {
                if (Convert.ToInt32(checkJobs.ExecuteScalar()) == 0)
                {
                    const string insertJobs = @"
INSERT INTO dbo.Jobs (JobID, JobName, JobDate, JobTime, JobCurrentUser, JobState)
VALUES
    (1, N'طبيب أخصائي', @d, @t, 1, 1),
    (2, N'ممرض / ممرضة', @d, @t, 1, 1),
    (3, N'صيدلي', @d, @t, 1, 1),
    (4, N'مدير نظام', @d, @t, 1, 1);";
                    using (var cmd = new SqlCommand(insertJobs, con))
                    {
                        cmd.Parameters.AddWithValue("@d", today);
                        cmd.Parameters.AddWithValue("@t", nowTime);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            using (var checkUsers = new SqlCommand("SELECT COUNT(*) FROM dbo.Users", con))
            {
                if (Convert.ToInt32(checkUsers.ExecuteScalar()) == 0)
                {
                    const string insertAdmin = @"
INSERT INTO dbo.Users (
    UserID, UserFullName, UserGender, UserPhone, UserAddress, UserBalance,
    UserDOB, UserAge, UserClassID, UserClassName, UserJobID, UserJobName,
    UserContractMonthSalary,
    UserSut, UserSutFrom, UserSutTO,
    UserSun, UserSunFrom, UserSunTo,
    UserMon, UserMonFrom, UserMonTo,
    UserTue, UserTueFrom, UserTueTo,
    UserWed, UserWedFrom, UserWedTo,
    UserThu, UserThuFrom, UserThuTo,
    UserFri, UserFriFrom, UserFriTo,
    UserForProgram, UserName, UserPasswordHash,
    UserVacOrdinary, UserVacCasual, UserVacTotal,
    UserDate, UserTime, UserCurrentUser, UserState
)
VALUES (
    1, N'مدير النظام الافتراضي', N'ذكر', '0500000000', N'الإدارة الرئيسية', 0,
    '1995-01-01', N'31 سنة و 11 شهر و 29 يوم', 4, N'الإدارة العامة', 4, N'مدير نظام',
    10000,
    1, '08:00 AM', '04:00 PM',
    1, '08:00 AM', '04:00 PM',
    1, '08:00 AM', '04:00 PM',
    1, '08:00 AM', '04:00 PM',
    1, '08:00 AM', '04:00 PM',
    1, '08:00 AM', '04:00 PM',
    0, '08:00 AM', '04:00 PM',
    1, N'admin', @pwdHash,
    21, 7, 28,
    @d, @t, 1, 1
);";
                    using (var cmd = new SqlCommand(insertAdmin, con))
                    {
                        cmd.Parameters.AddWithValue("@pwdHash", SecurityHelper.HashPassword("admin123"));
                        cmd.Parameters.AddWithValue("@d", today);
                        cmd.Parameters.AddWithValue("@t", nowTime);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
