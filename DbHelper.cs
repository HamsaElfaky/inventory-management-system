using System;
using System.Configuration; // This now works because you installed the package!
using MySql.Data.MySqlClient;
using System.Data;

namespace EcommerceInventoryApp
{
    public static class DbHelper
    {
        // 1. READ: This grabs the string from App.config automatically
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        // 2. CONNECT: Call this method whenever you need to talk to the DB
        public static MySqlConnection GetConnection()
        {
            try
            {
                var conn = new MySqlConnection(connectionString);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                throw new Exception("Database Connection Error: " + ex.Message);
            }
        }
    }
}
