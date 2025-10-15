using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frm_HoaDonNhap : Form
    {
        public frm_HoaDonNhap()
        {
            InitializeComponent();
        }

        private void frm_HoaDonNhap_Load(object sender, EventArgs e)
        {
            HienThiHoaDonNhap();
            HienThiChiTietHoaDonNhap();
        }

        private void HienThiHoaDonNhap()
        {
            List<HoaDonNhap_DTO> lst = HoaDonNhap_BUS.LayTatCaHoaDonNhap();
            dgvHoaDon.DataSource = null;
            dgvHoaDon.DataSource = lst;

            if (dgvHoaDon.Columns["IMaHDN"] != null)
            {
                dgvHoaDon.Columns["IMaHDN"].HeaderText = "Mã HĐ nhập";
                dgvHoaDon.Columns["IMaHDN"].Width = 100;
                dgvHoaDon.Columns["IMaHDN"].ReadOnly = true;
            }

            if (dgvHoaDon.Columns["IMaQL"] != null)
                dgvHoaDon.Columns["IMaQL"].HeaderText = "Mã nhân viên";

            if (dgvHoaDon.Columns["IMaNCC"] != null)
                dgvHoaDon.Columns["IMaNCC"].HeaderText = "Mã nhà cung cấp";

            if (dgvHoaDon.Columns["DtNgayNhap"] != null)
                dgvHoaDon.Columns["DtNgayNhap"].HeaderText = "Ngày nhập";

            if (dgvHoaDon.Columns["FTongTien"] != null)
                dgvHoaDon.Columns["FTongTien"].HeaderText = "Tổng tiền";
        }

        private void HienThiChiTietHoaDonNhap()
        {
            List<ChiTietHoaDonNhap_DTO> lst = ChiTietHoaDonNhap_BUS.LayTatCaChiTietHoaDonNhap();
            dgvCTHDon.DataSource = null;
            dgvCTHDon.DataSource = lst;

            if (dgvCTHDon.Columns["IMaHDN"] != null)
                dgvCTHDon.Columns["IMaHDN"].HeaderText = "Mã HĐ nhập";

            if (dgvCTHDon.Columns["IMaSP"] != null)
                dgvCTHDon.Columns["IMaSP"].HeaderText = "Mã SP";

            if (dgvCTHDon.Columns["FSoLuongN"] != null)
                dgvCTHDon.Columns["FSoLuongN"].HeaderText = "Số lượng";

            if (dgvCTHDon.Columns["FDonGiaN"] != null)
                dgvCTHDon.Columns["FDonGiaN"].HeaderText = "Đơn giá";

            if (dgvCTHDon.Columns["FThanhTienN"] != null)
            {
                dgvCTHDon.Columns["FThanhTienN"].HeaderText = "Thành tiền";
                dgvCTHDon.Columns["FThanhTienN"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn nhập để xóa.");
                return;
            }

            DataGridViewRow selectedRow = dgvHoaDon.SelectedRows[0];

            if (selectedRow.Cells["IMaHDN"]?.Value == null)
            {
                MessageBox.Show("Không tìm thấy mã hóa đơn nhập.");
                return;
            }

            int maHDN = Convert.ToInt32(selectedRow.Cells["IMaHDN"].Value);

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn nhập mã {maHDN} và toàn bộ chi tiết liên quan?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            ChiTietHoaDonNhap_BUS.XoaChiTietHoaDonTheoMaHD(maHDN);

            if (HoaDonNhap_BUS.XoaHoaDonNhap(maHDN))
            {
                HienThiHoaDonNhap();
                HienThiChiTietHoaDonNhap();
                MessageBox.Show("Đã xóa hóa đơn nhập và chi tiết.");
            }
            else
            {
                MessageBox.Show("Không thể xóa hóa đơn nhập.");
            }
        }
    }
}
