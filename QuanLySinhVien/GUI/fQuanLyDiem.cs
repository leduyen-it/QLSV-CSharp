using QuanLySinhVien.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien.GUI
{
    public partial class fQuanLyDiem : Form
    {
        public fQuanLyDiem()
        {
            InitializeComponent();
        }

        private void numTietLyThuyet_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvDiem.DataSource = BLL_Diem.Instance.DanhSach();
            cmbMaSV.DataSource = BLL_SinhVien.Instance.DanhSach();
            cmbMaSV.DisplayMember = "TenSV";
            cmbMaSV.ValueMember = "MaSV";
            cmbMaMH.DataSource = BLL_MonHoc.Instance.DanhSach();
            cmbMaMH.DisplayMember = "TenMH";
            cmbMaMH.ValueMember = "MaMH";
        }

        private void fQuanLyDiem_Load(object sender, EventArgs e)
        {
            btnLamMoi.PerformClick();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string MaSV = cmbMaSV.SelectedValue.ToString();
            string MaMH = cmbMaMH.SelectedValue.ToString();
            int PhanTramTrenLop = (int)numPhanTramTrenLop.Value;
            int PhanTramThi = (int)numPhanTramThi.Value;
            float DiemTrenLop = float.Parse(txbDiemLop.Text);
            float DiemThi = float.Parse(txbDiemThi.Text);
            float DiemTB = float.Parse(txbDiemTB.Text);
            string Loai = cmbLoai.SelectedItem.ToString();

            if (BLL_Diem.Instance.Them(MaSV, MaMH, PhanTramTrenLop, PhanTramThi, DiemTrenLop, DiemThi, DiemTB, Loai) == true)
                btnLamMoi.PerformClick();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txbID.Text);
            string MaSV = cmbMaSV.SelectedValue.ToString();
            string MaMH = cmbMaMH.SelectedValue.ToString();
            int PhanTramTrenLop = (int)numPhanTramTrenLop.Value;
            int PhanTramThi = (int)numPhanTramThi.Value;
            float DiemTrenLop = float.Parse(txbDiemLop.Text);
            float DiemThi = float.Parse(txbDiemThi.Text);
            float DiemTB = float.Parse(txbDiemTB.Text);
            string Loai = cmbLoai.SelectedItem.ToString();

            if (BLL_Diem.Instance.Sua(MaSV, MaMH, PhanTramTrenLop, PhanTramThi, DiemTrenLop, DiemThi, DiemTB, Loai, id) == true)
                btnLamMoi.PerformClick();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txbID.Text);
            if (MessageBox.Show($"Bạn có muốn xóa điểm có id: {id}?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (BLL_Diem.Instance.Xoa(id) == true)
                    btnLamMoi.PerformClick();
            }
        }

        private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numPhanTramTrenLop_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
