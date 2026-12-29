using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Hospital_systemCs
{
    public static class ConnClass
    {
        private const string FallbackConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Hospitaldb;Integrated Security=True;TrustServerCertificate=True;";

        private static string _overrideConnectionString;

        public static int CurrentUserId { get; set; } = 1;
        public static string CurrentUserName { get; set; } = "المدير العام";

        public static void SetConnectionStringOverride(string connectionString)
        {
            _overrideConnectionString = connectionString;
        }

        public static string GetConnectionString()
        {
            if (!string.IsNullOrWhiteSpace(_overrideConnectionString))
            {
                return _overrideConnectionString;
            }

            var configured = ConfigurationManager.ConnectionStrings["HospitalDb"];
            if (configured != null && !string.IsNullOrWhiteSpace(configured.ConnectionString))
            {
                return configured.ConnectionString;
            }

            return FallbackConnectionString;
        }

        public static string GetDatabaseName()
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            return string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "Hospitaldb" : builder.InitialCatalog;
        }

        public static string GetMasterConnectionString()
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString())
            {
                InitialCatalog = "master"
            };
            return builder.ConnectionString;
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static SqlConnection CreateMasterConnection()
        {
            return new SqlConnection(GetMasterConnectionString());
        }
    }
}
