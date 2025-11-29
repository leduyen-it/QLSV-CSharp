using System.Data;

namespace QuanLySinhVien.DAL
{
    public class DAL_Khoa
    {
        private static DAL_Khoa instance;

        public static DAL_Khoa Instance
        {
            get
            {
                if (instance == null) instance = new DAL_Khoa();
                return instance;
            }
        }

        private DAL_Khoa() { }

        public bool Them(string maKhoa, string tenKhoa)
        {
            string sql = "INSERT INTO Khoa(MaKhoa, TenKhoa) VALUES(@MaKhoa, @TenKhoa)";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { maKhoa, tenKhoa });
        }

        public bool Sua(string maKhoa, string tenKhoa, int id)
        {
            string sql = "UPDATE Khoa SET MaKhoa=@MaKhoa, TenKhoa=@TenKhoa WHERE Id=@id";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { maKhoa, tenKhoa, id });
        }

        public bool Xoa(int id)
        {
            string sql = "DELETE FROM Khoa WHERE Id=@id";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { id });
        }

        public DataTable DanhSach()
        {
            return KetNoi.Instance.ExecuteQuery("SELECT * FROM Khoa");
        }
    }
}
