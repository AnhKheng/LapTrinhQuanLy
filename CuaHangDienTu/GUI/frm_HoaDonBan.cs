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
    public partial class frm_HoaDonBan : Form
    {
        public frm_HoaDonBan()
        {
            InitializeComponent();
        }

        private void frm_HoaDonBan_Load(object sender, EventArgs e)
        {
            HienThiHoaDon();
            HienThiChiTietHoaDon();
        }
        private void HienThiHoaDon()
        {
            List<HoaDon_DTO> lst = HoaDon_BUS.LayTatCaHoaDon();
            dgvHoaDon.DataSource = null; // Xóa binding cũ
            dgvHoaDon.DataSource = lst;

            // Kiểm tra cột tồn tại trước khi đặt thuộc tính
            if (dgvHoaDon.Columns["IMaHD"] != null)
            {
                dgvHoaDon.Columns["IMaHD"].HeaderText = "Mã hóa đơn";
                dgvHoaDon.Columns["IMaHD"].Width = 70;
                dgvHoaDon.Columns["IMaHD"].ReadOnly = true;
            }

            if (dgvHoaDon.Columns["IMaNV"] != null)
            {
                dgvHoaDon.Columns["IMaNV"].HeaderText = "Mã nhân viên";
                dgvHoaDon.Columns["IMaNV"].Width = 90;
            }

            if (dgvHoaDon.Columns["DtNgayBan"] != null)
            {
                dgvHoaDon.Columns["DtNgayBan"].HeaderText = "Ngày bán";
                dgvHoaDon.Columns["DtNgayBan"].Width = 130;
            }

            if (dgvHoaDon.Columns["IMaK"] != null)
            {
                dgvHoaDon.Columns["IMaK"].HeaderText = "Mã khách";
                dgvHoaDon.Columns["IMaK"].Width = 90;
            }

            if (dgvHoaDon.Columns["FTongTien"] != null)
            {
                dgvHoaDon.Columns["FTongTien"].HeaderText = "Tổng tiền";
                dgvHoaDon.Columns["FTongTien"].Width = 100;
            }
        }

        private void HienThiChiTietHoaDon()
        {
            List<ChiTietHoaDon_DTO> lst = ChiTietHoaDon_BUS.LayTatCaChiTietHoaDon();
            dgvCTHDon.DataSource = null;
            dgvCTHDon.DataSource = lst;

            // Kiểm tra cột trước khi thiết lập
            if (dgvCTHDon.Columns["IMaHD"] != null)
                dgvCTHDon.Columns["IMaHD"].HeaderText = "Mã HĐ";

            if (dgvCTHDon.Columns["IMaSP"] != null)
                dgvCTHDon.Columns["IMaSP"].HeaderText = "Mã SP";

            if (dgvCTHDon.Columns["FSoLuong"] != null)
                dgvCTHDon.Columns["FSoLuong"].HeaderText = "Số lượng";

            if (dgvCTHDon.Columns["FDonGia"] != null)
                dgvCTHDon.Columns["FDonGia"].HeaderText = "Đơn giá";

            if (dgvCTHDon.Columns["FGiamGia"] != null)
                dgvCTHDon.Columns["FGiamGia"].HeaderText = "Giảm giá";

            if (dgvCTHDon.Columns["FThanhTien"] != null)
            {
                dgvCTHDon.Columns["FThanhTien"].HeaderText = "Thành tiền";
                dgvCTHDon.Columns["FThanhTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xóa.");
                return;
            }

            DataGridViewRow selectedRow = dgvHoaDon.SelectedRows[0];

            if (selectedRow.Cells["IMaHD"]?.Value == null)
            {
                MessageBox.Show("Không tìm thấy mã hóa đơn để xóa.");
                return;
            }

            int maHD = Convert.ToInt32(selectedRow.Cells["IMaHD"].Value);

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn mã {maHD} và toàn bộ chi tiết liên quan?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            // Xóa chi tiết
            ChiTietHoaDon_BUS.XoaChiTietHoaDonTheoMaHD(maHD);

            // Xóa hóa đơn
            if (HoaDon_BUS.XoaHoaDon(maHD))
            {
                HienThiHoaDon();
                HienThiChiTietHoaDon();
                MessageBox.Show("Đã xóa hóa đơn và các chi tiết.");
            }
            else
            {
                MessageBox.Show("Không thể xóa hóa đơn.");
            }
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            frm_BaoCaoHoaDon hd = new frm_BaoCaoHoaDon();
            hd.ShowDialog();
        }
    }
}
