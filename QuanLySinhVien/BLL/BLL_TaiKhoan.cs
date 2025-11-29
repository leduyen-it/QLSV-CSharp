using QuanLySinhVien.DAL;
using System;
using System.Data;

namespace QuanLySinhVien.BLL
{
    public class BLL_TaiKhoan
    {
        private const bool V = false;
        private static BLL_TaiKhoan instance;

        public static object Instance { get; internal set; }

        public static BLL_TaiKhoan GetInstance()
        { if (instance == null) instance = new BLL_TaiKhoan(); return instance; }

        private static void SetInstance(BLL_TaiKhoan value)
        {
            instance = value;
        }

        private BLL_TaiKhoan() { }

        public DataTable DanhSach()
        {
            return DAL_TaiKhoan.Instance.DanhSach();
        }

        // Thêm tài khoản (cần cho GUI)
        public bool Them(string ten, string matkhau, string loai)
        {
            matkhau = HeThong.Hash(matkhau); // Hash mật khẩu trước khi lưu
            return DAL_TaiKhoan.Instance.Them(ten, matkhau, loai);
        }

        // Sửa tài khoản có đổi mật khẩu
        public bool Sua(string tendangnhap, string matkhau, string loaiTK, int id)
        {
            matkhau = HeThong.Hash(matkhau);
            return DAL_TaiKhoan.Instance.Sua(id, tendangnhap, matkhau, loaiTK);
        }

        // Sửa tài khoản không đổi mật khẩu
        public bool SuaKhongDoiMatKhau(string tendangnhap, string loaiTK, int id)
        {
            // Lấy mật khẩu hiện tại của tài khoản theo id
            string currentHashedPassword = DAL_TaiKhoan.Instance.LayMatKhauTheoId(id);
            if (currentHashedPassword == null) return false;

            return DAL_TaiKhoan.Instance.Sua(id, tendangnhap, currentHashedPassword, loaiTK);
        }

        // Sửa tài khoản theo tên đăng nhập (dùng khi thêm hoặc khác id) - bạn có thể bỏ nếu không dùng
        public bool Sua(string tendangnhap, string matkhau, string loaiTK)
        {
            throw new NotImplementedException();
        }

        public bool Xoa(int id)
        {
            return DAL_TaiKhoan.Instance.Xoa(id);
        }
        public bool DangNhap(string ten, string matkhau)
        {
            matkhau = HeThong.Hash(matkhau);
            DataTable dulieu = DAL_TaiKhoan.Instance.DangNhap(ten, matkhau);
            if (dulieu.Rows.Count == 0)
            {
                return false;
            }
            else
            {
                HeThong.TENDANGNHAP = ten;
                HeThong.LOAITAIKHOAN = dulieu.Rows[0]["LoaiTaiKhoan"].ToString().Trim();
            }
            return true;
        }

        public bool DoiMatKhau(string tendangnhap, string matkhau_moi, string matkhau_cu)
        {
                string matkhaucuHash = HeThong.Hash(matkhau_cu);
                string matkhaumoiHash = HeThong.Hash(matkhau_moi);
                return DAL_TaiKhoan.Instance.DoiMatKhau(tendangnhap, matkhaumoiHash, matkhaucuHash);
          
        }
    }
}
