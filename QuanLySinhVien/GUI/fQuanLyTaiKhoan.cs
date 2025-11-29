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
    public partial class fQuanLyTaiKhoan : Form
    {
        public fQuanLyTaiKhoan()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tendangnhap = txbTenDangNhap.Text.Trim();
            string matkhau = txbMatKhau.Text.Trim();
            string loaiTK = cmbLoaiTaiKhoan.SelectedItem.ToString();
            // Nếu người dùng có nhập dữ liệu đầy đủ thì mới làm
            if (tendangnhap.Length > 0 && matkhau.Length >= 6 && loaiTK.Length > 0)
            {
                try
                {
                    if (BLL_TaiKhoan.GetInstance().Them(tendangnhap, matkhau, loaiTK) == true)
                    {
                        btnLamMoi.PerformClick(); // Bấm lại BtnLamMoi
                        MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập bị trùng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Mật khẩu không được dưới 6 ký tự và các trường không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow != null)
            {
                int id = int.Parse(txbID.Text);
                string tendangnhap = txbTenDangNhap.Text.Trim();
                string matkhau = txbMatKhau.Text.Trim();
                string loaiTK = cmbLoaiTaiKhoan.SelectedItem.ToString();

                if (tendangnhap.Length > 0 && loaiTK.Length > 0)
                {
                    try
                    {
                        bool result;
                        if (matkhau.Length >= 6)
                        {
                            // Sửa cả mật khẩu
                            result = BLL_TaiKhoan.GetInstance().Sua(tendangnhap, matkhau, loaiTK, id);
                        }
                        else
                        {
                            // Mật khẩu không hợp lệ (dưới 6 ký tự) -> không sửa mật khẩu, chỉ sửa tên đăng nhập và loại tài khoản
                            // Giả sử có một phương thức sửa không đổi mật khẩu
                            result = BLL_TaiKhoan.GetInstance().SuaKhongDoiMatKhau(tendangnhap, loaiTK, id);
                        }

                        if (result)
                        {
                            btnLamMoi.PerformClick();
                            MessageBox.Show("Sửa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập và loại tài khoản không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tài khoản để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow != null)
            {
                int id = int.Parse(txbID.Text);
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (BLL_TaiKhoan.GetInstance().Xoa(id))
                        {
                            btnLamMoi.PerformClick();
                            MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvTaiKhoan.DataSource = BLL_TaiKhoan.GetInstance().DanhSach();
            txbID.Clear();
            txbTenDangNhap.Clear();
            txbMatKhau.Clear();
            cmbLoaiTaiKhoan.SelectedIndex = 0;
        }
        private void fQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            btnLamMoi.PerformClick(); // Bấm lại BtnLamMoi
            cmbLoaiTaiKhoan.SelectedIndex = 0;
        }

        private void fQuanLyTaiKhoan_Load_1(object sender, EventArgs e)
        {

        }

        private void DgvTaiKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txbID.Text = dgvTaiKhoan.CurrentRow.Cells[0].Value.ToString().Trim();
            txbTenDangNhap.Text = dgvTaiKhoan.CurrentRow.Cells[1].Value.ToString().Trim();
            //txbMatKhau.Text = dgvTaiKhoan.CurrentRow.Cells[2].Value.ToString().Trim();
            cmbLoaiTaiKhoan.SelectedItem = dgvTaiKhoan.CurrentRow.Cells[3].Value.ToString().Trim();
        }
    }
}
