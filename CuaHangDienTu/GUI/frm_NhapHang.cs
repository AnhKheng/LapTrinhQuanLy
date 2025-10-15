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
    public partial class frm_NhapHang : Form
    {
        public frm_NhapHang()
        {
            InitializeComponent();
        }
        private void frm_NhapHang_Load(object sender, EventArgs e)
        {
            HienSanPham();
            LoadMaNCC();
            LoadLoaiSP();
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
            dgvSanPham.Columns["SMoTaSP"].HeaderText = "Mô tả";

            dgvSanPham.Columns["IMaSP"].Width = 60;
            dgvSanPham.Columns["STenSP"].Width = 150;
            dgvSanPham.Columns["IMaNCC"].Width = 100;
            dgvSanPham.Columns["FSoLuong"].Width = 40;
            dgvSanPham.Columns["FGiaNhap"].Width = 70;
            dgvSanPham.Columns["FGiaBan"].Width = 70;
            dgvSanPham.Columns["SMoTaSP"].Width = 280;

            dgvSanPham.Columns["IMaSP"].ReadOnly = true;
            // (Tùy chọn) Tự động co giãn nếu bạn không muốn cố định pixel
            dgvSanPham.Columns["SMoTaSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
        //Hiện dữ liệu lên textbox
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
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
                txtGiaNhap.Text = row.Cells["FGiaBan"].Value.ToString();
                TinhThanhTien();
            }
        }

        //Tính thành tiền của sản phẩm
        private void TinhThanhTien()
        {
            if (float.TryParse(txtGiaNhap.Text, out float giaBan) &&
                int.TryParse(txtSoLuong.Text, out int soLuong))
            {
                float thanhTien = giaBan * soLuong;
                txtThanhTien.Text = thanhTien.ToString("N0"); // "N0" – Định dạng số kiểu Number, không có chữ số thập phân
            }
        }
        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }
        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();

        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cbMaNCC.Text == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataTable dt = dgvGioHang.DataSource as DataTable;
            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("Manv");
                dt.Columns.Add("Mancc");
                dt.Columns.Add("Masp");
                dt.Columns.Add("Tensp");
                dt.Columns.Add("Dongia", typeof(float));
                dt.Columns.Add("Soluong", typeof(float));
                dt.Columns.Add("Loaisp");
                dt.Columns.Add("Thanhtien", typeof(float));
            }
            else
            {
                if (dt.Rows.Count > 0)
                {
                    string maNCCTrongGio = dt.Rows[0]["Mancc"].ToString();
                    string maNCCienTai = cbMaNCC.SelectedValue.ToString();

                    if (maNCCTrongGio != maNCCienTai)
                    {
                        MessageBox.Show($"Chỉ được tạo giỏ hàng cho một nhà cung cấp hàng duy nhất! Tên nhà cung cấp hiện tại trong giỏ là: {cbMaNCC.Text.ToString()}",
                                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            int manv = Program.CurrentUser.IMaNV;
            string maNCC = cbMaNCC.SelectedValue.ToString();
            string maSP = txtMaSP.Text;
            string tenSP = txtTenSP.Text;
            string loaiSP = cbLoaiSP.Text;
            float donGia = 0, soLuong = 0;

            try
            {
                donGia = float.Parse(txtGiaNhap.Text);
                soLuong = float.Parse(txtSoLuong.Text);

                if (soLuong < 1)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0!");
                    return;
                }

                // Nếu có mã sản phẩm, thì kiểm tra tồn kho
                if (!string.IsNullOrWhiteSpace(maSP))
                {
                    if (int.TryParse(maSP, out int maSPInt))
                    {
                        var sp = SanPham_BUS.TimSanPhamTheoMa(maSPInt);
                        if (sp != null)
                        {
                            float soLuongTon = sp.FSoLuong;
                            if (soLuong > soLuongTon)
                            {
                                MessageBox.Show("Số lượng mua vượt quá số lượng tồn kho!");
                                return;
                            }
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đúng thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            float thanhTien = donGia * soLuong;
            bool sanPhamDaTonTai = false;

            foreach (DataRow row in dt.Rows)
            {
                if (row["Masp"].ToString() == maSP)
                {
                    // Nếu sản phẩm đã có, cộng dồn số lượng và thành tiền
                    float soLuongCu = float.Parse(row["Soluong"].ToString());
                    float thanhTienCu = float.Parse(row["Thanhtien"].ToString());

                    row["Soluong"] = soLuongCu + soLuong;
                    row["Thanhtien"] = thanhTienCu + thanhTien;

                    sanPhamDaTonTai = true;
                    break;
                }
            }

            if (!sanPhamDaTonTai)
            {
                dt.Rows.Add(manv, maNCC, maSP, tenSP, donGia, soLuong, loaiSP, thanhTien);
            }

            dgvGioHang.DataSource = dt;
            txtSoLuong.Text = "";
            txtThanhTien.Text = "";
            txtTenSP.Text = "";
            txtMaSP.Text = "";
            txtGiaNhap.Text = "";
            cbLoaiSP.Text = "";
            txtTenSP.Text = "";
        }
        private void btnNhap_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvGioHang.DataSource as DataTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbMaNCC.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tính tổng tiền
            float tongTien = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Thanhtien"] != DBNull.Value)
                {
                    tongTien += float.Parse(row["Thanhtien"].ToString());
                }
            }

            // Tạo hóa đơn nhập
            HoaDonNhap_DTO hd = new HoaDonNhap_DTO
            {
                IMaQL = Program.CurrentUser.IMaNV,
                DNgayN = DateTime.Now,
                IMaNCC = Convert.ToInt32(cbMaNCC.SelectedValue),
                FTongTien = tongTien
            };

            int mahd = HoaDonNhap_BUS.ThemHoaDonNhap(hd);

            if (mahd <= 0)
            {
                MessageBox.Show("Tạo hóa đơn thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Duyệt từng dòng trong giỏ hàng
            foreach (DataRow row in dt.Rows)
            {
                int maSP;
                string maSPStr = row["Masp"].ToString();

                // Nếu chưa có mã sản phẩm (sản phẩm mới)
                if (!int.TryParse(maSPStr, out maSP) || maSP == 0)
                {
                    SanPham_DTO spMoi = new SanPham_DTO
                    {
                        STenSP = row["Tensp"].ToString(),
                        IMaNCC = int.Parse(row["Mancc"].ToString()),
                        FSoLuong = float.Parse(row["Soluong"].ToString()),
                        FGiaNhap = float.Parse(row["Dongia"].ToString()),
                        FGiaBan = 0,
                        SLoaiSP = row["Loaisp"].ToString(),
                        SMoTaSP = ""
                    };

                    // Thêm sản phẩm mới và lấy mã
                    maSP = SanPham_BUS.ThemVaLayMaSanPham(spMoi);

                    if (maSP <= 0)
                    {
                        MessageBox.Show("Lỗi khi thêm sản phẩm mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Tạo chi tiết hóa đơn nhập
                ChiTietHoaDonNhap_DTO ct = new ChiTietHoaDonNhap_DTO
                {
                    IMaHDN = mahd,
                    IMaSP = maSP,
                    FSoLuongN = float.Parse(row["Soluong"].ToString()),
                    FDonGiaN = float.Parse(row["Dongia"].ToString()),
                    FThanhTienN = float.Parse(row["Thanhtien"].ToString())
                };

                // Thêm vào CSDL
                if (!ChiTietHoaDonNhap_BUS.ThemChiTietHDN(ct))
                {
                    MessageBox.Show($"Lỗi khi thêm chi tiết hóa đơn nhập cho sản phẩm mã {maSP}!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật số lượng tồn
                SanPham_DTO sp = SanPham_BUS.TimSanPhamTheoMa(maSP);
                if (sp != null)
                {
                    SanPham_BUS.CapNhatSoLuongSau(maSP, ct.FSoLuongN);
                }
            }

            // Xử lý sau khi nhập hàng thành công
            MessageBox.Show("Nhập hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
