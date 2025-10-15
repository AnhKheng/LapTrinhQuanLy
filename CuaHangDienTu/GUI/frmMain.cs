using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;
namespace GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            HienThiMenu();
        }
        private void OpenChildForm(Form childForm)
        {
            // Đóng tất cả form con đang mở
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == childForm.GetType())
                {
                    frm.Activate(); // chỉ đưa lên trước
                    return;
                }
                else
                {
                    frm.Close(); // đóng form khác
                }
            }
            // Mở form con mới
            childForm.MdiParent = this;
            //childForm.WindowState = FormWindowState.Maximized; // nếu muốn full trong mdi
            childForm.Show();
        }

        private void HienThiMenu()
        {
            var taiKhoan = Program.CurrentUser;
            if (taiKhoan != null)
            {
                var nhanVien = NhanVien_BUS.LayThongTinNhanVien(taiKhoan.IMaNV);
                if (nhanVien != null)
                {
                    string vaitro = Program.CurrentUser.SVaiTro;
                    switch (vaitro)
                    {
                        case "quanly":
                            // admin thấy tất cả
                            bánHàngToolStripMenuItem.Enabled = true;
                            nhânViênToolStripMenuItem.Enabled = true;
                            nhàCungCấpToolStripMenuItem.Enabled = true;
                            sảnPhẩmToolStripMenuItem.Enabled = true;
                            nhậpHàngToolStripMenuItem.Enabled = true;
                            hóaĐơnBánToolStripMenuItem.Enabled = true;
                            hóaĐơnNhậpToolStripMenuItem.Enabled = true;
                            kháchHàngToolStripMenuItem.Enabled = true;
                            tàiKhoảnToolStripMenuItem.Enabled = true;
                            saoLưuToolStripMenuItem.Enabled = true;
                            phụcHồiToolStripMenuItem.Enabled = true;
                            break;

                        case "nhanvien":
                            // nhân viên không được phép
                            nhânViênToolStripMenuItem.Enabled = false;
                            nhàCungCấpToolStripMenuItem.Enabled = false;
                            nhậpHàngToolStripMenuItem.Enabled = false;
                            hóaĐơnNhậpToolStripMenuItem.Enabled = false;
                            tàiKhoảnToolStripMenuItem.Enabled = false;
                            saoLưuToolStripMenuItem.Enabled = false;
                            phụcHồiToolStripMenuItem.Enabled = false;
                            break;

                        default:
                            nhânViênToolStripMenuItem.Enabled = false;
                            nhàCungCấpToolStripMenuItem.Enabled = false;
                            nhậpHàngToolStripMenuItem.Enabled = false;
                            hóaĐơnNhậpToolStripMenuItem.Enabled = false;
                            tàiKhoảnToolStripMenuItem.Enabled = false;
                            saoLưuToolStripMenuItem.Enabled = false;
                            phụcHồiToolStripMenuItem.Enabled = false;
                            break;
                    }
                    lblTenTK.Text = $"Tên nhân viên: {nhanVien.STenNV}";
                    lblChucVu.Text = "Chức vụ: " + (taiKhoan.SVaiTro == "quanly" ? "Quản lý" : "Nhân viên");
                }
                else
                {
                    MessageBox.Show("Không thể lấy thông tin nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_dmSanPham());
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_NhanVien());
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_TaiKhoan());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_KhachHang());
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_NCC());
        }

        private void bánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_BanHang());
        }

        private void trangChủToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }
        }

        private void nhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_NhapHang());
        }

        private void hóaĐơnBánToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_HoaDonBan());
        }

        private void hóaĐơnNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_HoaDonNhap());
        }

        private void saoLưuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog saoluuFolder = new FolderBrowserDialog();
            saoluuFolder.Description = "Chọn thư mục lưu trữ";
            if (saoluuFolder.ShowDialog() == DialogResult.OK)
            {
                string sDuongDan = saoluuFolder.SelectedPath;
                if (CSDL_BUS.SaoLuu(sDuongDan) == true)
                {
                    MessageBox.Show("Đã sao lưu dữ liệu vào " + sDuongDan);
                }

                else
                {
                    MessageBox.Show("Thao tác không thành công");
                }
            }
        }

        private void phụcHồiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog phuchoiFile = new OpenFileDialog();
            phuchoiFile.Filter = "*.bak|*.bak";
            phuchoiFile.Title = "Chọn tập tin phục hồi (.bak)";
            if (phuchoiFile.ShowDialog() == DialogResult.OK && phuchoiFile.CheckFileExists == true)
            {

                string sDuongDan = phuchoiFile.FileName;
                if (CSDL_BUS.PhucHoi(sDuongDan) == true)
                { MessageBox.Show("Thành công"); }
                else
                { MessageBox.Show("Thất bại"); }
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            frm_DoiMatKhau mk = new frm_DoiMatKhau();
            mk.ShowDialog();
        }
    }
        
}

