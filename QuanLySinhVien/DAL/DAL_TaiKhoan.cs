using System;
using System.Data;

namespace QuanLySinhVien.DAL
{
    public class DAL_TaiKhoan
    {
        private static DAL_TaiKhoan instance;
        private object matkhau;

        public static DAL_TaiKhoan Instance
        {
            get { if (instance == null) instance = new DAL_TaiKhoan(); return instance; }
            private set => instance = value;
        }

        private DAL_TaiKhoan() { }

        public bool Them(string ten, string matkhau, string loai)
        {
            string sql = "insert into TaiKhoan(TenDangNhap, MatKhau, LoaiTaiKhoan) values(@TenDangNhap, @MatKhau, @LoaiTaiKhoan)";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { ten, matkhau, loai });
        }

        public bool Sua(int id, string ten, string matkhau, string loai)
        {
            string sql = "update TaiKhoan set TenDangNhap=@TenDangNhap, MatKhau=@MatKhau, LoaiTaiKhoan=@LoaiTaiKhoan where Id=@id";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { ten, matkhau, loai, id });
        }

        public bool Xoa(int id)
        {
            string sql = "delete from TaiKhoan where Id=@id";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { id });
        }

        public DataTable DanhSach()
        {
            return KetNoi.Instance.ExecuteQuery("select * from TaiKhoan");
        }

        // Lấy mật khẩu (đã hash) của tài khoản theo Id
        public string LayMatKhauTheoId(int id)
        {
            string sql = "select MatKhau from TaiKhoan where Id=@id";
            var dt = KetNoi.Instance.ExecuteQuery(sql, new object[] { id });
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["MatKhau"].ToString();
            return null;
        }
        public DataTable DangNhap(string ten, string matkhau)
        {
            string sql = "select * from TaiKhoan where TenDangNhap=@TenDangNhap and MatKhau=@MatKhau";
            return KetNoi.Instance.ExecuteQuery(sql, new object[] { ten, matkhau});

        }

        public bool DoiMatKhau(string ten, string matkhaumoi, string matkhaucu)
        {
            string sql = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauCu";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { matkhaumoi, ten, matkhaucu });
        }

    }
}
