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
    public partial class frm_BanHang : Form
    {
        public frm_BanHang()
        {
            InitializeComponent();
        }
        private void frm_BanHang_Load(object sender, EventArgs e)
        {
            HienSanPham();
            LoadTenKhach();
            LoadLoaiSP();
            LoadMaNCC();
        }
        //Hiện mã khách trong combobox
        private void LoadTenKhach()
        {
            List<KhachHang_DTO> dsKH = KhachHang_BUS.LayTatCaKhach();
            cbMaKhach.DataSource = dsKH;
            cbMaKhach.DisplayMember = "STenK";
            cbMaKhach.ValueMember = "IMaK";
            cbMaKhach.SelectedIndex = -1;
        }

        //Hiện mã NCC trong combobox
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
        //Hiện dữ liệu bảng sản phẩm bên phải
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
        
        
        //Hiện dữ liệu lên textbox
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo không chọn header
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells["IMaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["STenSP"].Value.ToString();

                // Gán SelectedValue để hiển thị tên tương ứng trong cbMaNCC
                int maNCC;
                if (int.TryParse(row.Cells["IMaNCC"].Value.ToString(), out maNCC))
                {
                    cbMaNCC.SelectedValue = maNCC;
                }
                else
                {
                    cbMaNCC.SelectedIndex = -1;
                }
                cbLoaiSP.Text = row.Cells["SLoaiSP"].Value.ToString();
                txtGiaBan.Text = row.Cells["FGiaBan"].Value.ToString();
                txtGiamGia.Text = "0";
                TinhThanhTien();
            }
        }

        //Tính thành tiền của sản phẩm
        private void TinhThanhTien()
        {
            if (float.TryParse(txtGiaBan.Text, out float giaBan) &&
                int.TryParse(txtSoLuong.Text, out int soLuong))
            {
                float thanhTien = giaBan * soLuong;

                // Nếu có giảm giá thì trừ phần trăm
                if (float.TryParse(txtGiamGia.Text, out float giamGia))
                {
                    float mucGiam = thanhTien * (giamGia / 100);
                    thanhTien -= mucGiam;
                }

                txtThanhTien.Text = thanhTien.ToString("N0");
            }
        }
        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        //Thêm sản phẩm vào giỏ hàng
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cbMaKhach.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra nhà cung cấp
            if (cbMaNCC.Text == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbLoaiSP.SelectedValue.ToString() == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataTable dt = dgvGioHang.DataSource as DataTable;
            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("Manv");
                dt.Columns.Add("Makhach");
                dt.Columns.Add("Masp");
                dt.Columns.Add("Dongia", typeof(float));
                dt.Columns.Add("Soluong", typeof(float));
                dt.Columns.Add("Giamgia", typeof(float));
                dt.Columns.Add("Loaisp");
                dt.Columns.Add("Thanhtien", typeof(float));
            }
            else
            {
                // Nếu đã có sản phẩm, kiểm tra mã khách hàng có trùng không
                if (dt.Rows.Count > 0)
                {
                    string maKhachTrongGio = dt.Rows[0]["Makhach"].ToString();
                    string maKHHienTai = cbMaKhach.SelectedValue.ToString(); ;

                    if (maKhachTrongGio != maKHHienTai)
                    {
                        MessageBox.Show($"Chỉ được tạo giỏ hàng cho một khách hàng duy nhất! Tên khách hiện tại trong giỏ là: {cbMaKhach.Text.ToString()}",
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            // Lấy dữ liệu từ các TextBox
            int manv = Program.CurrentUser.IMaNV;
            string maKH = cbMaKhach.SelectedValue.ToString();
            string loaiSP = cbLoaiSP.SelectedValue.ToString();
            string maSP = txtMaSP.Text;
            float donGia = 0, soLuong = 0, giamGia=0;

            try
            {   
                donGia = float.Parse(txtGiaBan.Text);
                soLuong = float.Parse(txtSoLuong.Text);
                giamGia = float.Parse(txtGiamGia.Text);
                if (soLuong < 1)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0!");
                    return;
                }
                float soLuongTon = float.Parse(dgvSanPham.SelectedRows[0].Cells["FSoLuong"].Value.ToString());
                if (soLuong > soLuongTon)
                {
                    MessageBox.Show("Số lượng mua vượt quá số lượng tồn kho!");
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đúng thông tin!");
                return;
            }

            float thanhTien = float.Parse(txtThanhTien.Text);

            bool daCoSP = false;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Masp"].ToString() == maSP)
                {
                    // Cập nhật số lượng và thành tiền
                    float soLuongCu = float.Parse(row["Soluong"].ToString());
                    float giamGiaCu = float.Parse(row["Giamgia"].ToString());

                    if(giamGiaCu == giamGia)
                    {
                        float soLuongMoi = soLuongCu + soLuong;
                        float giamGiaMoi = giamGiaCu + giamGia;

                        row["Soluong"] = soLuongMoi;
                        row["Giamgia"] = giamGiaMoi;

                        float ThanhTien = donGia * soLuongMoi;
                        float MucGiam = ThanhTien * (giamGiaMoi / 100);
                        row["Thanhtien"] = ThanhTien - MucGiam;

                        daCoSP = true;
                        break;

                    }                    
                }
            }

            if (!daCoSP)
            {
                dt.Rows.Add(manv, maKH, maSP, donGia, soLuong, giamGia, loaiSP, thanhTien);
            }

            // Gán lại DataSource cho DataGridView
            dgvGioHang.DataSource = dt;
            TinhThanhTien();
            txtSoLuong.Text = "";
            txtGiamGia.Text = "0";
        }

        //Bán sản phẩm và xuất hóa đơn
        private void btnBan_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.DataSource == null || dgvGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbMaKhach.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tính tổng tiền
            float tongTien = 0;
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.Cells["Thanhtien"].Value != null)
                {
                    tongTien += float.Parse(row.Cells["Thanhtien"].Value.ToString());
                }
            }
            // Tạo đối tượng Hóa Đơn
            HoaDon_DTO hd = new HoaDon_DTO
            {
                IMaNV = Program.CurrentUser.IMaNV, // Giả định bạn có lưu nhân viên hiện tại
                DtNgayBan = DateTime.Now,
                IMaK = Convert.ToInt32(cbMaKhach.SelectedValue.ToString()),
                FTongTien = tongTien
            };
            int mahd = HoaDon_BUS.ThemHoaDon(hd);
            if (mahd <= 0)
            {
                MessageBox.Show("Tạo hóa đơn thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                try
                {
                    int masp = Convert.ToInt32(row.Cells[2].Value); // Masp
                    float dongia = Convert.ToSingle(row.Cells[3].Value); // Dongia
                    float soluong = Convert.ToSingle(row.Cells[4].Value); // Soluong
                    float giamgia = Convert.ToSingle(row.Cells[5].Value); // Giamgia
                    float thanhtien = Convert.ToSingle(row.Cells[7].Value); // Thanhtien

                    // Tạo chi tiết hóa đơn
                    ChiTietHoaDon_DTO ct = new ChiTietHoaDon_DTO
                    {
                        IMaHD = mahd,
                        IMaSP = masp,
                        FSoLuong = soluong,
                        FDonGia = dongia,
                        FGiamGia = giamgia,
                        FThanhTien = thanhtien
                    };

                    bool themCT = ChiTietHoaDon_BUS.ThemChiTietHD(ct);
                    if (!themCT)
                    {
                        MessageBox.Show($"Lỗi thêm sản phẩm {masp} vào chi tiết hóa đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Cập nhật tồn kho
                    SanPham_BUS.CapNhatSoLuongSau(masp, -soluong);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xử lý chi tiết hóa đơn: " + ex.Message);
                }
            }
            MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvGioHang.DataSource = null;
            HienSanPham();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentCell != null)
            {
                DataTable dt = dgvGioHang.DataSource as DataTable;

                if (dt == null)
                {
                    return;
                }

                int rowIndex = dgvGioHang.CurrentCell.RowIndex;

                if (rowIndex >= 0 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    dgvGioHang.DataSource = dt;

                    // Cập nhật tổng tiền mới
                    TinhThanhTien();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }

        }
    }
}
