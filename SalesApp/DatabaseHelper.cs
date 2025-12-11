using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SalesApp
{
    internal class DatabaseHelper
    {
        // 🧩 Lấy chuỗi kết nối từ App.config
        private static string connectionString =
            ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

        // 🧠 Hàm SELECT – Lấy dữ liệu
        public static DataTable GetData(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ⚙️ Hàm thực thi INSERT / UPDATE / DELETE
        public static void ExecuteQuery(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
