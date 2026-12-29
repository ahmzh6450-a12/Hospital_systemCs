using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Hospital_systemCs.Repositories;
using Hospital_systemCs.Services;

namespace Hospital_systemCs
{
    public class GeneralClass
    {
        public DataTable LoadTableData(string tableName, string stateColumn)
        {
            SqlHelper.ValidateTableAndColumn(tableName, stateColumn);
            return SqlHelper.QueryTable($"SELECT * FROM dbo.[{tableName}] WHERE [{stateColumn}] = 1");
        }

        public void LoadTable(string tbName, string colstate, DataGridView dgv)
        {
            DataTable dt = LoadTableData(tbName, colstate);
            dgv.AutoGenerateColumns = false;
            dgv.DataSource = dt;
        }

        public int GetNewID(string colId, string tblName)
        {
            SqlHelper.ValidateTableAndColumn(tblName, colId);

            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand($"SELECT ISNULL(MAX([{colId}]), 0) FROM dbo.[{tblName}]", con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) + 1;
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
            => AgeCalculator.CalculateAgeParts(dob, today);

        public static string FormatAgeArabic(DateTime dob, DateTime today)
            => AgeCalculator.FormatAgeArabic(dob, today);
    }
}
