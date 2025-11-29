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
    public partial class fSinhVien : Form
    {
        public fSinhVien()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyTaiKhoan f = new fQuanLyTaiKhoan(); // Khởi tạo form quản lý tài khoản
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýKhoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyKhoa f = new fQuanLyKhoa(); // Khởi tạo form quản lý khoa
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyLop f = new fQuanLyLop(); // Khởi tạo form quản lý lớp
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýCốVấnHọcTậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyCoVanHocTap f = new fQuanLyCoVanHocTap(); // Khởi tạo form quản lý cố vấn học tập
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýMônHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyMonHoc f = new fQuanLyMonHoc(); // Khởi tạo form quản lý môn học
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýĐiểmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyDiem f = new fQuanLyDiem(); // Khởi tạo form quản lý điểm
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new fThongTinChiTiet().ShowDialog();
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new fDoiMatKhau().ShowDialog();
        }

        private void fSinhVien_Load(object sender, EventArgs e)
        {
            if (HeThong.LOAITAIKHOAN != "Quản trị")
                btnQuanLy.Visible = true;
            else
                btnQuanLy.Visible = false;

            btnLamMoi.PerformClick();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvSinhVien.DataSource = BLL_SinhVien.Instance.DanhSach();
            cmbMaCoVan.DataSource = BLL_CoVanHocTap.Instance.DanhSach();
            cmbMaCoVan.DisplayMember = "TenCVHT";
            cmbMaCoVan.ValueMember = "MaCVHT";
            cmbMaKhoa.DisplayMember = "TenKhoa";
            cmbMaKhoa.ValueMember = "MaKhoa";
            cmbMaKhoa.DataSource = BLL_Khoa.Instance.DanhSach();
            cmbMaLop.DisplayMember = "TenLop";
            cmbMaLop.ValueMember = "MaLop";
            cmbMaLop.DataSource = BLL_Lop.Instance.DanhSach();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txbID.Text = dgvSinhVien.CurrentRow.Cells[0].Value.ToString();
            txbMaSV.Text = dgvSinhVien.CurrentRow.Cells[1].Value.ToString();
            txbTenSV.Text = dgvSinhVien.CurrentRow.Cells[2].Value.ToString();
            dtpkNgaySinh.Value = (DateTime)dgvSinhVien.CurrentRow.Cells[3].Value;
            if (dgvSinhVien.CurrentRow.Cells[4].Value.ToString().Trim() == "Nam")
                rdNam.Checked = true;
            else
                rdNu.Checked = true;
            txbQueQuan.Text = dgvSinhVien.CurrentRow.Cells[5].Value.ToString();
            dtpkNhapHoc.Value = (DateTime)dgvSinhVien.CurrentRow.Cells[6].Value;
            cmbMaLop.SelectedValue = dgvSinhVien.CurrentRow.Cells[7].Value.ToString();
            cmbMaKhoa.SelectedValue = dgvSinhVien.CurrentRow.Cells[8].Value.ToString();
            cmbMaCoVan.SelectedValue = dgvSinhVien.CurrentRow.Cells[9].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string MaSV = txbMaSV.Text;
            string TenSV = txbTenSV.Text;
            string NgaySinh = dtpkNgaySinh.Value.ToShortDateString();
            string GioiTinh = (rdNam.Checked == true) ? "Nam" : "Nữ";
            string QueQuan = txbQueQuan.Text;
            string NgayNhapHoc = dtpkNhapHoc.Value.ToShortDateString();
            string MaLop = cmbMaLop.SelectedValue.ToString();
            string MaKhoa = cmbMaKhoa.SelectedValue.ToString();
            string MaCVHT = cmbMaCoVan.SelectedValue.ToString();

            if (BLL_SinhVien.Instance.Them(MaSV, TenSV, NgaySinh, GioiTinh, QueQuan, NgayNhapHoc, MaLop, MaKhoa, MaCVHT) == true)
                btnLamMoi.PerformClick();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txbID.Text);
            string MaSV = txbMaSV.Text;
            string TenSV = txbTenSV.Text;
            string NgaySinh = dtpkNgaySinh.Value.ToShortDateString();
            string GioiTinh = (rdNam.Checked == true) ? "Nam" : "Nữ";
            string QueQuan = txbQueQuan.Text;
            string NgayNhapHoc = dtpkNhapHoc.Value.ToShortDateString();
            string MaLop = cmbMaLop.SelectedValue.ToString();
            string MaKhoa = cmbMaKhoa.SelectedValue.ToString();
            string MaCVHT = cmbMaCoVan.SelectedValue.ToString();

            if (BLL_SinhVien.Instance.Sua(MaSV, TenSV, NgaySinh, GioiTinh, QueQuan, NgayNhapHoc, MaLop, MaKhoa, MaCVHT, id) == true)
                btnLamMoi.PerformClick();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txbID.Text);
            string MaSV = txbMaSV.Text;
            if (MessageBox.Show($"Bạn có muốn xóa sinh viên {MaSV}?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (BLL_SinhVien.Instance.Xoa(id) == true)
                    btnLamMoi.PerformClick();
            }
        }
    }
}
