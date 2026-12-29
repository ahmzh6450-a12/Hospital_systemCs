using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Hospital_systemCs.Repositories
{
    internal static class SqlHelper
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

        public static void ValidateTableAndColumn(string tableName, string columnName)
        {
            if (string.IsNullOrWhiteSpace(tableName) || !AllowedTables.Contains(tableName))
            {
                throw new ArgumentException($"Unsupported SQL table: {tableName}", nameof(tableName));
            }
            if (string.IsNullOrWhiteSpace(columnName) || !AllowedColumns.Contains(columnName))
            {
                throw new ArgumentException($"Unsupported SQL column: {columnName}", nameof(columnName));
            }
        }

        public static DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static bool SoftDeleteById(string tableName, string idColumn, string stateColumn, int id)
        {
            ValidateTableAndColumn(tableName, idColumn);
            ValidateTableAndColumn(tableName, stateColumn);

            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                $"UPDATE dbo.[{tableName}] SET [{stateColumn}] = 0 WHERE [{idColumn}] = @id AND [{stateColumn}] = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
