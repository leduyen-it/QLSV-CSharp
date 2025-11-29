//using DevExpress.ClipboardSource.SpreadsheetML;
//using DevExpress.Data.Async;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace QuanLySinhVien.DAL
{
    public class KetNoi
    {
        private string connectionString = @"Data Source=ADMIN\SQLEXPRESS;User ID=sa;Password=1234567890; Initial Catalog=db_QLSV;";

        private static KetNoi instance;
        public static KetNoi Instance
        {
            get
            {
                if (instance == null) instance = new KetNoi();
                return instance;
            }
            private set => instance = value;
        }

        private KetNoi() { }

        // Hàm lấy danh sách tham số dạng @TênThamSố trong câu SQL bằng regex
        private void AddParameters(SqlCommand command, string query, object[] parameters)
        {
            if (parameters == null) return;
            var matches = Regex.Matches(query, @"@\w+");
            for (int i = 0; i < matches.Count; i++)
            {
                command.Parameters.AddWithValue(matches[i].Value, parameters[i]);
            }
        }

        public DataTable ExecuteQuery(string query, object[] parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }
            return data;
        }

        public bool ExecuteNonQuery(string sql, object[] parameters = null)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    AddParameters(command, sql, parameters);
                    result = command.ExecuteNonQuery();
                }
            }
            return result > 0;
        }

    }
}
