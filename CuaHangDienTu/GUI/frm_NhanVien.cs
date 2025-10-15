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
    public partial class frm_NhanVien : Form
    {
        public frm_NhanVien()
        {
            InitializeComponent();
        }

        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            HienNhanVien();
        }
        private void HienNhanVien()
        {
            List<NhanVien_DTO> lst = NhanVien_BUS.LayTatCaNhanVien();
            dgvNhanVien.DataSource = lst;

            dgvNhanVien.ScrollBars = ScrollBars.Both;
            dgvNhanVien.AllowUserToResizeColumns = true;
            dgvNhanVien.Columns["IMaNV"].HeaderText = "Mã nhân viên";
            dgvNhanVien.Columns["SHoLotNV"].HeaderText = "Họ lót";
            dgvNhanVien.Columns["STenNV"].HeaderText = "Tên";
            dgvNhanVien.Columns["SChucVuNV"].HeaderText = "Chức vụ";
            dgvNhanVien.Columns["SGioiTinhNV"].HeaderText = "Giới tính";
            dgvNhanVien.Columns["SDiaChiNV"].HeaderText = "Địa chỉ";
            dgvNhanVien.Columns["SSDTNV"].HeaderText = "SĐT";
            dgvNhanVien.Columns["DNgaySinhNV"].HeaderText = "Ngày sinh";
            
            // Đặt chiều rộng cột (tuỳ chỉnh theo giao diện của bạn)
            dgvNhanVien.Columns["IMaNV"].Width = 60;
            dgvNhanVien.Columns["SHoLotNV"].Width = 70;
            dgvNhanVien.Columns["STenNV"].Width = 60;
            dgvNhanVien.Columns["SChucVuNV"].Width = 60;
            dgvNhanVien.Columns["SGioiTinhNV"].Width = 50;
            dgvNhanVien.Columns["SDiaChiNV"].Width = 100;
            dgvNhanVien.Columns["SSDTNV"].Width = 60;
            dgvNhanVien.Columns["DNgaySinhNV"].Width = 110;

            dgvNhanVien.Columns["IMaNV"].ReadOnly = true;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo không chọn header
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["IMaNV"].Value.ToString();
                txtHoLot.Text = row.Cells["SHoLotNV"].Value.ToString();
                txtTenNV.Text = row.Cells["STenNV"].Value.ToString();
                cbChucVu.Text = row.Cells["SChucVuNV"].Value.ToString();
                if (row.Cells["SGioiTinhNV"].Value.ToString() == "Nam")
                {
                    rdbNam.Checked = true;
                    rdbNu.Checked = false;
                }
                if (row.Cells["SGioiTinhNV"].Value.ToString() == "Nữ")
                {
                    rdbNu.Checked = true;
                    rdbNam.Checked = false;
                }
                txtDiaChi.Text = row.Cells["SDiaChiNV"].Value.ToString();
                txtSDT.Text = row.Cells["SSDTNV"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["DNgaySinhNV"].Value);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtHoLot.Text == "" || txtTenNV.Text == "" || cbChucVu.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "")
            {
                if (!rdbNam.Checked && !rdbNu.Checked)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!");
                    return;
                }
            }

            if (!long.TryParse(txtSDT.Text, out long sdt) || txtSDT.Text.Length < 9 || txtSDT.Text.Length > 11)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            NhanVien_DTO nv = new NhanVien_DTO
            {
                SHoLotNV = txtHoLot.Text,
                STenNV = txtTenNV.Text,
                SChucVuNV = cbChucVu.Text,
                SGioiTinhNV = rdbNam.Checked ? "Nam" : "Nữ",
                SDiaChiNV = txtDiaChi.Text,
                SSDTNV = txtSDT.Text,
                DNgaySinhNV = dtpNgaySinh.Value
            };

            // Gọi BUS để thêm và lấy mã nhân viên mới
            int maNV = NhanVien_BUS.ThemVaLayMaNhanVien(nv); // <-- Hàm này bạn cần tạo nếu chưa có

            if (maNV <= 0)
            {
                MessageBox.Show("Không thêm được nhân viên.");
                return;
            }

            // Tạo tài khoản sau khi thêm nhân viên thành công
            string tenDN = nv.STenNV.ToLower() + maNV;  // Ví dụ: tên đăng nhập dạng "tung123"
            string matKhauMacDinh = "123456";           // Mật khẩu mặc định
            string vaiTro = "Nhân viên";                // Hoặc để người dùng chọn trong giao diện

            TaiKhoan_DTO tk = new TaiKhoan_DTO
            {
                IMaNV = maNV,
                STenDN = tenDN,
                SMatKhau = matKhauMacDinh,
                SVaiTro = vaiTro
            };
            using (var md5 = MD5.Create())
            {
                tk.SMatKhau = TaiKhoan_BUS.GetMd5Hash(md5, matKhauMacDinh);
            }
            if (!TaiKhoan_BUS.ThemTaiKhoan(tk))
            {
                MessageBox.Show("Thêm nhân viên thành công, nhưng tạo tài khoản thất bại.");
                return;
            }

            MessageBox.Show("Thêm nhân viên và tạo tài khoản thành công.");
            HienNhanVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            // Xác nhận trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            int manv;
            if (!int.TryParse(txtMaNV.Text, out manv))
            {
                MessageBox.Show("Mã nhân viên không hợp lệ!");
                return;
            }

            // Gọi BUS để xóa
            if (!NhanVien_BUS.XoaNhanVien(manv))
            {
                MessageBox.Show("Không xóa được nhân viên.");
                return;
            }

            
            HienNhanVien(); 
            MessageBox.Show("Đã xóa nhân viên.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra mã nhân viên có tồn tại
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            // Kiểm tra dữ liệu không được để trống
            if (txtHoLot.Text == "" || txtTenNV.Text == "" || cbChucVu.Text == "" ||
                 txtDiaChi.Text == "" || txtSDT.Text == "")
            {
                if (rdbNam.Checked == false && rdbNu.Checked == false)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!");
                    return;
                }
            }

            // Kiểm tra dữ liệu hợp lệ
            if (!int.TryParse(txtMaNV.Text, out int maNV))
            {
                MessageBox.Show("Mã nhân viên không hợp lệ!");
                return;
            }

            if (!long.TryParse(txtSDT.Text, out long sdt) || txtSDT.Text.Length < 9 || txtSDT.Text.Length > 11)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            // Tạo đối tượng nhân viên
            NhanVien_DTO nv = new NhanVien_DTO();
            nv.IMaNV = maNV;
            nv.SHoLotNV = txtHoLot.Text;
            nv.STenNV = txtTenNV.Text;
            nv.SChucVuNV = cbChucVu.Text;
            if (rdbNam.Checked == true)
            {
                nv.SGioiTinhNV = "Nam";
            }
            if (rdbNu.Checked == true)
            {
                nv.SGioiTinhNV = "Nữ";
            }
            nv.SDiaChiNV = txtDiaChi.Text;
            nv.SSDTNV = txtSDT.Text;
            nv.DNgaySinhNV = dtpNgaySinh.Value;

            // Gọi BUS để sửa
            if (!NhanVien_BUS.SuaNhanVien(nv))
            {
                MessageBox.Show("Không sửa được nhân viên.");
                return;
            }

            HienNhanVien(); // Cập nhật lại danh sách
            MessageBox.Show("Đã sửa nhân viên.");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtHoLot.Text = "";
            txtHoLot.Text = "";
            txtTenNV.Text = "";
            cbChucVu.Text = "";
            rdbNam.Checked = false;
            rdbNu.Checked = false;
            txtDiaChi.Text = "";
            txtSDT.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string ten = txtTim.Text.Trim();
            List<NhanVien_DTO> lst = NhanVien_BUS.TimNhanVienTheoTen(ten);
            if (lst == null || lst.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp!");
                return;
            }
            dgvNhanVien.DataSource = lst;
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            frm_BaoCaoNhanVien nv = new frm_BaoCaoNhanVien();
            nv.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
