using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frm_TaiKhoan : Form
    {
        public frm_TaiKhoan()
        {
            InitializeComponent();
        }

        private void frm_TaiKhoan_Load(object sender, EventArgs e)
        {
            HienTaiKhoan();
            LoadMaNhanVien();
        }
        private void LoadMaNhanVien()
        {
            List<NhanVien_DTO> dsNV = NhanVien_BUS.LayTatCaNhanVien();
            cbMaNV.DataSource = dsNV;
            cbMaNV.DisplayMember = "IMaNV"; // hoặc "SHoTen" nếu bạn muốn hiển thị tên
            cbMaNV.ValueMember = "IMaNV";
        }
        private void HienTaiKhoan()
        {
            List<TaiKhoan_DTO> lst = TaiKhoan_BUS.LayTatCaTaiKhoan(); // gọi từ BUS
            dgvTaiKhoan.DataSource = lst;

            dgvTaiKhoan.ScrollBars = ScrollBars.Both;
            dgvTaiKhoan.AllowUserToResizeColumns = true;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.Columns["IMaTK"].HeaderText = "Mã tài khoản";
            dgvTaiKhoan.Columns["IMaNV"].HeaderText = "Mã nhân viên";
            dgvTaiKhoan.Columns["STenDN"].HeaderText = "Tên đăng nhập";
            dgvTaiKhoan.Columns["SMatKhau"].HeaderText = "Mật khẩu";
            dgvTaiKhoan.Columns["SVaiTro"].HeaderText = "Vai trò";

            // Đặt chiều rộng cột (tuỳ chỉnh theo bố cục giao diện của bạn)
            dgvTaiKhoan.Columns["IMaTK"].Width = 30;
            dgvTaiKhoan.Columns["IMaNV"].Width = 30;
            dgvTaiKhoan.Columns["STenDN"].Width = 70;
            dgvTaiKhoan.Columns["SMatKhau"].Width = 100;
            dgvTaiKhoan.Columns["SVaiTro"].Width = 80;

            dgvTaiKhoan.Columns["IMaTK"].ReadOnly = true;
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
                txtMaTK.Text = row.Cells["IMaTK"].Value.ToString();
                cbMaNV.Text = row.Cells["IMaNV"].Value.ToString();
                txtTenDangNhap.Text = row.Cells["STenDN"].Value.ToString();
                txtMatKhau.Text = row.Cells["SMatKhau"].Value.ToString();
                cbVaiTro.Text = row.Cells["SVaiTro"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
                if (cbMaNV.Text == "" || txtTenDangNhap.Text == "" || txtMatKhau.Text == "" || cbVaiTro.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (!int.TryParse(cbMaNV.Text, out int maNV))
                {
                    MessageBox.Show("Mã nhân viên không hợp lệ!");
                    return;
                }

                TaiKhoan_DTO tk = new TaiKhoan_DTO();
                tk.IMaNV = maNV;
                tk.STenDN = txtTenDangNhap.Text;

                // Mã hóa mật khẩu
                using (var md5 = MD5.Create())
                {
                    tk.SMatKhau = TaiKhoan_BUS.GetMd5Hash(md5, txtMatKhau.Text);
                }

                tk.SVaiTro = cbVaiTro.Text;

                if (!TaiKhoan_BUS.ThemTaiKhoan(tk))
                {
                    MessageBox.Show("Không thêm được tài khoản.");
                    return;
                }

                HienTaiKhoan();
                MessageBox.Show("Đã thêm tài khoản.");
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaTK.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            if (!int.TryParse(txtMaTK.Text, out int maTK))
            {
                MessageBox.Show("Mã tài khoản không hợp lệ!");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No) return;

            if (!TaiKhoan_BUS.XoaTaiKhoan(maTK))
            {
                MessageBox.Show("Không xóa được tài khoản.");
                return;
            }

            HienTaiKhoan();
            MessageBox.Show("Đã xóa tài khoản.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaTK.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            if (!int.TryParse(txtMaTK.Text, out int maTK) || !int.TryParse(cbMaNV.Text, out int maNV))
            {
                MessageBox.Show("Mã không hợp lệ!");
                return;
            }

            if (txtTenDangNhap.Text == "" || cbVaiTro.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            TaiKhoan_DTO tk = new TaiKhoan_DTO();
            tk.IMaTK = maTK;
            tk.IMaNV = maNV;
            tk.STenDN = txtTenDangNhap.Text;
            tk.SVaiTro = cbVaiTro.Text;

            // Nếu người dùng không sửa mật khẩu (giữ là ******) thì không thay đổi
            if (txtMatKhau.Text != "******")
            {
                using (var md5 = MD5.Create())
                {
                    tk.SMatKhau = TaiKhoan_BUS.GetMd5Hash(md5, txtMatKhau.Text);
                }
            }
            else
            {
                // Lấy mật khẩu cũ từ CSDL
                var taiKhoanCu = TaiKhoan_BUS.LayTatCaTaiKhoan().FirstOrDefault(t => t.IMaTK == maTK);
                if (taiKhoanCu != null)
                    tk.SMatKhau = taiKhoanCu.SMatKhau;
            }

            if (!TaiKhoan_BUS.SuaTaiKhoan(tk))
            {
                MessageBox.Show("Không sửa được tài khoản.");
                return;
            }

            HienTaiKhoan();
            MessageBox.Show("Đã sửa tài khoản.");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaTK.Text = "";
            cbMaNV.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            cbVaiTro.SelectedIndex = -1;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string ten = txtTim.Text.Trim();
            var ds = TaiKhoan_BUS.TimTaiKhoanTheoTen(ten);
            if (ds == null || ds.Count == 0)
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
                return;
            }

            dgvTaiKhoan.DataSource = ds;
        }

    }
}
