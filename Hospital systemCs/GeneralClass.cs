using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public class GeneralClass
    {
        private static readonly HashSet<string> AllowedTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Classes",
            "Jobs",
            "Users"
        };

        private static readonly HashSet<string> AllowedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ClassID",
            "ClassState",
            "JobID",
            "JobState",
            "UserID",
            "UserState"
        };

        private static void ValidateIdentifier(string value, HashSet<string> allowlist, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value) || !allowlist.Contains(value))
            {
                throw new ArgumentException($"Unsupported SQL identifier: {value}", paramName);
            }
        }

        public DataTable LoadTableData(string tableName, string stateColumn)
        {
            ValidateIdentifier(tableName, AllowedTables, nameof(tableName));
            ValidateIdentifier(stateColumn, AllowedColumns, nameof(stateColumn));

            var dt = new DataTable();
            using (var con = ConnClass.CreateConnection())
            using (var da = new SqlDataAdapter($"SELECT * FROM dbo.[{tableName}] WHERE [{stateColumn}] = 1", con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public void LoadTable(string tbName, string colstate, DataGridView dgv)
        {
            DataTable dt = LoadTableData(tbName, colstate);
            dgv.AutoGenerateColumns = false;
            dgv.DataSource = dt;
        }

        public int GetNewID(string colId, string tblName)
        {
            ValidateIdentifier(colId, AllowedColumns, nameof(colId));
            ValidateIdentifier(tblName, AllowedTables, nameof(tblName));

            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand($"SELECT ISNULL(MAX([{colId}]), 0) FROM dbo.[{tblName}]", con))
            {
                con.Open();
                int currentMax = Convert.ToInt32(cmd.ExecuteScalar());
                return currentMax + 1;
            }
        }

        public (int UsersCount, int ClassesCount, int JobsCount) GetDashboardStats()
        {
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT
    (SELECT COUNT(*) FROM dbo.Users   WHERE UserState  = 1) AS UsersCount,
    (SELECT COUNT(*) FROM dbo.Classes WHERE ClassState = 1) AS ClassesCount,
    (SELECT COUNT(*) FROM dbo.Jobs    WHERE JobState   = 1) AS JobsCount;", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (
                            Convert.ToInt32(reader["UsersCount"]),
                            Convert.ToInt32(reader["ClassesCount"]),
                            Convert.ToInt32(reader["JobsCount"])
                        );
                    }
                }
            }
            return (0, 0, 0);
        }

        public static (int Years, int Months, int Days) CalculateAgeParts(DateTime dob, DateTime today)
        {
            DateTime birthDate = dob.Date;
            DateTime referenceDate = today.Date;
            if (birthDate > referenceDate)
            {
                return (0, 0, 0);
            }

            int years = referenceDate.Year - birthDate.Year;
            int months = referenceDate.Month - birthDate.Month;
            int days = referenceDate.Day - birthDate.Day;

            if (days < 0)
            {
                DateTime prevMonth = referenceDate.AddMonths(-1);
                days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
                months--;
            }

            if (months < 0)
            {
                months += 12;
                years--;
            }

            return (years, months, days);
        }

        public static string FormatAgeArabic(DateTime dob, DateTime today)
        {
            var (years, months, days) = CalculateAgeParts(dob, today);
            return $"{years} سنة و {months} شهر و {days} يوم";
        }
    }
}
