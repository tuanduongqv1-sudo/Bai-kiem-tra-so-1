using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    /// <summary>
    /// Quản lý chuỗi kết nối và các hàm truy vấn dùng chung.
    /// Mọi câu lệnh đều dùng SqlParameter để chống SQL Injection.
    /// </summary>
    public static class DBConnection
    {
        private const string MacDinh = @"Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True";

        /// <summary>Đọc từ App.config (connectionStrings/BilliardsDB) của project GUI.</summary>
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["BilliardsDB"];
                return cs != null ? cs.ConnectionString : MacDinh;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>Tạo tham số, tự đổi null thành DBNull.Value.</summary>
        public static SqlParameter P(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }

        /// <summary>Truy vấn SELECT, trả về DataTable (mô hình ngắt kết nối với SqlDataAdapter).</summary>
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (thamSo != null) cmd.Parameters.AddRange(thamSo);
                DataTable dt = new DataTable();
                da.Fill(dt);   // Fill tự mở/đóng kết nối
                return dt;
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (thamSo != null) cmd.Parameters.AddRange(thamSo);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (thamSo != null) cmd.Parameters.AddRange(thamSo);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Giờ hiện tại của SQL Server (GETDATE()) - dùng để đồng bộ đồng hồ đếm giờ.</summary>
        public static DateTime GetServerTime()
        {
            return Convert.ToDateTime(ExecuteScalar("SELECT GETDATE()"));
        }
    }
}
