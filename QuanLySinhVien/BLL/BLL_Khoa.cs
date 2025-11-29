using QuanLySinhVien.DAL;
using System.Data;

namespace QuanLySinhVien.BLL
{
    public class BLL_Khoa
    {
        private static BLL_Khoa instance;

        public static BLL_Khoa Instance
        {
            get
            {
                if (instance == null) instance = new BLL_Khoa();
                return instance;
            }
        }

        private BLL_Khoa() { }

        public DataTable DanhSach()
        {
            return DAL_Khoa.Instance.DanhSach();
        }

        public bool Them(string maKhoa, string tenKhoa)
        {
            return DAL_Khoa.Instance.Them(maKhoa, tenKhoa);
        }

        public bool Sua(string maKhoa, string tenKhoa, int id)
        {
            return DAL_Khoa.Instance.Sua(maKhoa, tenKhoa, id);
        }

        public bool Xoa(int id)
        {
            return DAL_Khoa.Instance.Xoa(id);
        }
    }
}
