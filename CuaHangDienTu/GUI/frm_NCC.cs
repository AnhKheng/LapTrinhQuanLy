using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frm_NCC : Form
    {
        public frm_NCC()
        {
            InitializeComponent();
        }
        private void frm_NCC_Load(object sender, EventArgs e)
        {
            HienNhaCungCap();
        }

        private void HienNhaCungCap()
        {
            List<NCC_DTO> lst = NCC_BUS.LayTatCaNCC();
            dgvNhaCungCap.DataSource = lst;

            dgvNhaCungCap.Columns["IMaNCC"].HeaderText = "Mã NCC";
            dgvNhaCungCap.Columns["STenNCC"].HeaderText = "Tên nhà cung cấp";
            dgvNhaCungCap.Columns["SDiaChiNCC"].HeaderText = "Địa chỉ";
            dgvNhaCungCap.Columns["SSDTNCC"].HeaderText = "SĐT";

            dgvNhaCungCap.Columns["IMaNCC"].Width = 60;
            dgvNhaCungCap.Columns["STenNCC"].Width = 70;
            dgvNhaCungCap.Columns["SDiaChiNCC"].Width = 200;
            dgvNhaCungCap.Columns["SSDTNCC"].Width = 100;

            dgvNhaCungCap.Columns["IMaNCC"].ReadOnly = true;
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];

                txtMaNCC.Text = row.Cells["IMaNCC"].Value.ToString();
                txtTenNCC.Text = row.Cells["STenNCC"].Value.ToString();
                txtDiaChi.Text = row.Cells["SDiaChiNCC"].Value.ToString();
                txtSDT.Text = row.Cells["SSDTNCC"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenNCC.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp!");
                return;
            }

            if (!long.TryParse(txtSDT.Text, out long sdt) || txtSDT.Text.Length < 9 || txtSDT.Text.Length > 11)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            NCC_DTO ncc = new NCC_DTO
            {
                STenNCC = txtTenNCC.Text,
                SDiaChiNCC = txtDiaChi.Text,
                SSDTNCC = txtSDT.Text
            };

            if (!NCC_BUS.ThemNCC(ncc))
            {
                MessageBox.Show("Không thêm được nhà cung cấp.");
                return;
            }

            HienNhaCungCap();
            MessageBox.Show("Đã thêm nhà cung cấp.");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNCC.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!");
                return;
            }

            if (!int.TryParse(txtMaNCC.Text, out int maNCC))
            {
                MessageBox.Show("Mã nhà cung cấp không hợp lệ!");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) return;

            if (!NCC_BUS.XoaNCC(maNCC))
            {
                MessageBox.Show("Không xóa được nhà cung cấp.");
                return;
            }

            HienNhaCungCap();
            MessageBox.Show("Đã xóa nhà cung cấp.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaNCC.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!");
                return;
            }

            if (txtTenNCC.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp!");
                return;
            }

            if (!int.TryParse(txtMaNCC.Text, out int maNCC))
            {
                MessageBox.Show("Thông tin không hợp lệ!");
                return;
            }
            if (!long.TryParse(txtSDT.Text, out long sdt) ||
                txtSDT.Text.Length < 9 || txtSDT.Text.Length > 11)
            {
                MessageBox.Show("Thông tin không hợp lệ!");
                return;
            }


            NCC_DTO ncc = new NCC_DTO
            {
                IMaNCC = maNCC,
                STenNCC = txtTenNCC.Text,
                SDiaChiNCC = txtDiaChi.Text,
                SSDTNCC = txtSDT.Text
            };

            if (!NCC_BUS.SuaNCC(ncc))
            {
                MessageBox.Show("Không sửa được nhà cung cấp.");
                return;
            }

            HienNhaCungCap();
            MessageBox.Show("Đã sửa nhà cung cấp.");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaNCC.Text = "";
            txtTenNCC.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = "";
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string ten = txtTim.Text.Trim();
            List<NCC_DTO> lst = NCC_BUS.TimNCCTheoTen(ten);
            if (lst == null || lst.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp!");
                return;
            }
            dgvNhaCungCap.DataSource = lst;
        }
    }
}
