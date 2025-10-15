using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frm_dmSanPham : Form
    {
        public frm_dmSanPham()
        {
            InitializeComponent();
        }
        private void frm_dmSanPham_Load(object sender, EventArgs e)
        {
            HienSanPham();
            LoadMaNCC();
            LoadLoaiSP();
            cbMaNCC.SelectedIndex = -1;
        }

        private void HienSanPham()
        {
            List<SanPham_DTO> lst = SanPham_BUS.LayTatCaSanPham();
            dgvSanPham.DataSource = lst;

            dgvSanPham.Columns["IMaSP"].HeaderText = "Mã SP";
            dgvSanPham.Columns["STenSP"].HeaderText = "Tên sản phẩm";
            dgvSanPham.Columns["IMaNCC"].HeaderText = "Nhà cung cấp";
            dgvSanPham.Columns["FSoLuong"].HeaderText = "Số lượng";
            dgvSanPham.Columns["FGiaNhap"].HeaderText = "Giá nhập";
            dgvSanPham.Columns["FGiaBan"].HeaderText = "Giá bán";
            dgvSanPham.Columns["SLoaiSP"].HeaderText = "Loại sản phẩm";
            dgvSanPham.Columns["SMoTaSP"].HeaderText = "Mô tả";

            dgvSanPham.Columns["IMaSP"].Width = 60;
            dgvSanPham.Columns["STenSP"].Width = 150;
            dgvSanPham.Columns["IMaNCC"].Width = 50;
            dgvSanPham.Columns["FSoLuong"].Width = 40;
            dgvSanPham.Columns["FGiaNhap"].Width = 70;
            dgvSanPham.Columns["FGiaBan"].Width = 70;
            dgvSanPham.Columns["SLoaiSP"].Width = 100;
            dgvSanPham.Columns["SMoTaSP"].Width = 280;

            dgvSanPham.Columns["IMaSP"].ReadOnly = true;
            // (Tùy chọn) Tự động co giãn nếu bạn không muốn cố định pixel
            dgvSanPham.Columns["SMoTaSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        private void LoadMaNCC()
        {
            List<NCC_DTO> dsNCC = NCC_BUS.LayTatCaNCC();
            cbMaNCC.DataSource = dsNCC;
            cbMaNCC.DisplayMember = "STenNCC";
            cbMaNCC.ValueMember = "IMaNCC";
            cbMaNCC.SelectedIndex = -1;
        }
        private void LoadLoaiSP()
        {
            List<SanPham_DTO> dsSP = SanPham_BUS.LayTatCaSanPham();

            // Lọc danh sách loại sản phẩm duy nhất
            var dsLoaiSP = dsSP
                .Select(sp => sp.SLoaiSP) //Chỉ lấy chuỗi loại sp
                .Distinct() //Lọc các loại bị trùng
                .ToList();

            cbLoaiSP.DataSource = dsLoaiSP;
            cbLoaiSP.SelectedIndex = -1;
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo không chọn header
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells["IMaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["STenSP"].Value.ToString();
                if (int.TryParse(row.Cells["IMaNCC"].Value.ToString(), out int maNCC))
                {
                    cbMaNCC.SelectedValue = maNCC;
                }
                else
                {
                    cbMaNCC.SelectedIndex = -1;
                }
                txtSoLuong.Text = row.Cells["FSoLuong"].Value.ToString();
                txtGiaNhap.Text = row.Cells["FGiaNhap"].Value.ToString();
                txtGiaBan.Text = row.Cells["FGiaBan"].Value.ToString();
                cbLoaiSP.Text = row.Cells["SLoaiSP"].Value.ToString();
                txtMoTa.Text = row.Cells["SMoTaSP"].Value.ToString();
            }
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == "")
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            // Xác nhận trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            int maSP;
            if (!int.TryParse(txtMaSP.Text, out maSP))
            {
                MessageBox.Show("Mã sản phẩm không hợp lệ!");
                return;
            }

            // Gọi BUS để xóa
            if (!SanPham_BUS.XoaSanPham(maSP))
            {
                MessageBox.Show("Không xóa được sản phẩm.");
                return;
            }

            // Làm mới danh sách và thông báo
            HienSanPham(); // Làm mới DataGridView
            MessageBox.Show("Đã xóa sản phẩm.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra mã sản phẩm có tồn tại
            if (txtMaSP.Text == "")
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            // Kiểm tra dữ liệu không được để trống
            if (txtTenSP.Text == "" || cbMaNCC.Text == "" || txtSoLuong.Text == "" || txtGiaNhap.Text == "" || txtGiaBan.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm!");
                return;
            }

            // Kiểm tra giá trị hợp lệ
            if (!int.TryParse(txtMaSP.Text, out int maSP) ||
                !int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0 ||
                !float.TryParse(txtGiaNhap.Text, out float giaNhap) || giaNhap < 0 ||
                !float.TryParse(txtGiaBan.Text, out float giaBan) || giaBan < 0)
            {
                MessageBox.Show("Dữ liệu không hợp lệ! Kiểm tra lại mã, số lượng, giá nhập và giá bán.");
                return;
            }

            // Tạo đối tượng sản phẩm
            SanPham_DTO sp = new SanPham_DTO();
            sp.IMaSP = maSP;
            sp.STenSP = txtTenSP.Text;
            if (cbMaNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!");
                return;
            }

            sp.IMaNCC = (int)cbMaNCC.SelectedValue;
            sp.FSoLuong = soLuong;
            sp.FGiaNhap = giaNhap;
            sp.FGiaBan = giaBan;
            sp.SLoaiSP = cbLoaiSP.Text;
            sp.SMoTaSP = txtMoTa.Text;

            // Gọi BUS để sửa
            if (!SanPham_BUS.SuaSanPham(sp))
            {
                MessageBox.Show("Không sửa được sản phẩm.");
                return;
            }

            HienSanPham(); // Cập nhật lại danh sách
            MessageBox.Show("Đã sửa sản phẩm.");
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string ten = txtTim.Text;
            List<SanPham_DTO> lstsp = SanPham_BUS.TimSanPhamTheoTen(ten);
            if (lstsp == null)
            {
                MessageBox.Show("Không tìm thấy!");
                return;
            }
            dgvSanPham.DataSource = lstsp;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            cbMaNCC.SelectedIndex = -1;
            txtSoLuong.Text = "";
            txtGiaNhap.Text = "";
            txtGiaBan.Text = "";
            cbLoaiSP.Text = "";
            txtMoTa.Text = "";
        }
    }
}

