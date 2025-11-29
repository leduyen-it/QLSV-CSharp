using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
//Tạo file HeThong.cs để lưu trữ code hỗ trợ và lưu phần đăng nhập
namespace QuanLySinhVien
{
    public class HeThong
    {
        public static string TENDANGNHAP = "";
        public static string LOAITAIKHOAN = "";

        // Mã hóa mật khẩu
        public static string Hash(string text)
        {
            SHA1Managed sha1 = new SHA1Managed();
            byte[] bytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(text));
            byte[] hash = bytes;
            StringBuilder hashSb = new StringBuilder();
            foreach (byte b in hash)
                hashSb.Append(b.ToString("X2"));
            return hashSb.ToString();
        }
    }
}
