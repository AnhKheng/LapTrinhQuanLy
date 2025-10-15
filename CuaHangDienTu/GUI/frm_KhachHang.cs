using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;
namespace GUI
{
    public partial class frm_KhachHang : Form
    {
        public frm_KhachHang()
        {
            InitializeComponent();
        }

        private void frm_KhachHang_Load(object sender, EventArgs e)
        {
            HienKhachHang();
        }
        private void HienKhachHang()
        {
            List<KhachHang_DTO> lst = KhachHang_BUS.LayTatCaKhach();
            dgvKhachHang.DataSource = lst;

            dgvKhachHang.ScrollBars = ScrollBars.Both;
            dgvKhachHang.AllowUserToResizeColumns = true;
            dgvKhachHang.Columns["IMaK"].HeaderText = "Mã khách";
            dgvKhachHang.Columns["STenK"].HeaderText = "Tên khách";
            dgvKhachHang.Columns["SGioiTinhK"].HeaderText = "Giới tính";
            dgvKhachHang.Columns["SSDTK"].HeaderText = "SĐT";
            dgvKhachHang.Columns["DNgaySinhK"].HeaderText = "Ngày sinh";

            dgvKhachHang.Columns["IMaK"].Width = 60;
            dgvKhachHang.Columns["STenK"].Width = 120;
            dgvKhachHang.Columns["SGioiTinhK"].Width = 60;
            dgvKhachHang.Columns["SSDTK"].Width = 100;
            dgvKhachHang.Columns["DNgaySinhK"].Width = 110;

            dgvKhachHang.Columns["IMaK"].ReadOnly = true;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells["IMaK"].Value.ToString();
                txtTenKH.Text = row.Cells["STenK"].Value.ToString();

                string gioiTinh = row.Cells["SGioiTinhK"].Value.ToString();
                rdbNam.Checked = gioiTinh == "Nam";
                rdbNu.Checked = gioiTinh == "Nữ";

                txtSDT.Text = row.Cells["SSDTK"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["DNgaySinhK"].Value);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenKH.Text == "" || txtSDT.Text == "")
            {
                if (!rdbNam.Checked && !rdbNu.Checked)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                    return;
                }
            }

            if (!long.TryParse(txtSDT.Text, out long sdt) || txtSDT.Text.Length < 9 || txtSDT.Text.Length > 11)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            KhachHang_DTO kh = new KhachHang_DTO();
            kh.STenK = txtTenKH.Text;
            kh.SGioiTinhK = rdbNam.Checked ? "Nam" : "Nữ";
            kh.SSDTK = txtSDT.Text;
            kh.DNgaySinhK = dtpNgaySinh.Value;

            if (!KhachHang_BUS.ThemKhach(kh))
            {
                MessageBox.Show("Không thêm được khách hàng.");
                return;
            }

            HienKhachHang();
            MessageBox.Show("Đã thêm khách hàng.");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Vui lòng chọn khách cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) return;

            if (!int.TryParse(txtMaKH.Text, out int mak))
            {
                MessageBox.Show("Mã khách không hợp lệ!");
                return;
            }

            if (!KhachHang_BUS.XoaKhach(mak))
            {
                MessageBox.Show("Không xóa được khách hàng.");
                return;
            }

            HienKhachHang();
            MessageBox.Show("Đã xóa khách hàng.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Vui lòng chọn khách cần sửa!");
                return;
            }

            if (txtTenKH.Text == "" || txtSDT.Text == "")
            {
                if (!rdbNam.Checked && !rdbNu.Checked)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                    return;
                }
            }

            if (!int.TryParse(txtMaKH.Text, out int mak))
            {
                MessageBox.Show("Mã khách không hợp lệ!");
                return;
            }

            if (!long.TryParse(txtSDT.Text, out long sdt) || txtSDT.Text.Length < 9 || txtSDT.Text.Length > 11)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            KhachHang_DTO kh = new KhachHang_DTO();
            kh.IMaK = mak;
            kh.STenK = txtTenKH.Text;
            kh.SGioiTinhK = rdbNam.Checked ? "Nam" : "Nữ";
            kh.SSDTK = txtSDT.Text;
            kh.DNgaySinhK = dtpNgaySinh.Value;

            if (!KhachHang_BUS.SuaKhach(kh))
            {
                MessageBox.Show("Không sửa được khách hàng.");
                return;
            }

            HienKhachHang();
            MessageBox.Show("Đã sửa khách hàng.");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            rdbNam.Checked = false;
            rdbNu.Checked = false;
            txtSDT.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string ten = txtTim.Text.Trim();
            List<KhachHang_DTO> lst = KhachHang_BUS.TimKhachTheoTen(ten);
            if (lst == null || lst.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp!");
                return;
            }
            dgvKhachHang.DataSource = lst;
        }
    }
}
