using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAL
{
    public class DAL_Diem
    {
        private static DAL_Diem instance;

        public static DAL_Diem Instance
        {
            get
            {
                if (instance == null) instance = new DAL_Diem();
                return instance;
            }
        }

        private DAL_Diem() { }

        public bool Them(string MaSV, string MaMH, int PhanTramTrenLop, int PhanTramThi, float DiemTrenLop, float DiemThi, float DiemTB, string Loai)
        {
            string sql = "INSERT INTO CoVanHocTap(MaSV, MaMH, PhanTramTrenLop, PhanTramThi, DiemTrenLop, DiemThi, DiemTB, Loai) VALUES(@MaSV, @MaMH, @PhanTramTrenLop, @PhanTramThi, @DiemTrenLop, @DiemThi, @DiemTB, @Loai)";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { MaSV, MaMH, PhanTramTrenLop, PhanTramThi, DiemTrenLop, DiemThi, DiemTB, Loai });
        }

        public bool Sua(string MaSV, string MaMH, int PhanTramTrenLop, int PhanTramThi, float DiemTrenLop, float DiemThi, float DiemTB, string Loai, int id)
        {
            string sql = "UPDATE CoVanHocTap SET MaSV=@MaSV, MaMH=@MaMH, PhanTramTrenLop=@PhanTramTrenLop, PhanTramThi=@PhanTramThi, DiemTrenLop=@DiemTrenLop, DiemThi=@DiemThi, DiemTB=@DiemTB, Loai=@Loai WHERE Id=@id";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { MaSV, MaMH, PhanTramTrenLop, PhanTramThi, DiemTrenLop, DiemThi, DiemTB, Loai, id });
        }

        public bool Xoa(int id)
        {
            string sql = "DELETE FROM Diem WHERE Id=@id";
            return KetNoi.Instance.ExecuteNonQuery(sql, new object[] { id });
        }

        public DataTable DanhSach()
        {
            return KetNoi.Instance.ExecuteQuery("SELECT * FROM Diem");
        }
    }
}
