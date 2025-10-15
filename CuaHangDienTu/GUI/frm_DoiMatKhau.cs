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
    public partial class frm_DoiMatKhau : Form
    {
        public frm_DoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            var taiKhoan = Program.CurrentUser;
            if(txtMatKhau.Text=="" || txtMatKhauMoi.Text=="" || txtXacNhan.Text=="")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }
            if (txtXacNhan.Text != txtMatKhauMoi.Text)
            {
                MessageBox.Show("Xác nhận mật khẩu không thành công!");
                return;
            }
            using (var md5 = MD5.Create())
            {
                string matKhauCuMaHoa = TaiKhoan_BUS.GetMd5Hash(md5, txtMatKhau.Text);
                if (matKhauCuMaHoa != taiKhoan.SMatKhau)
                {
                    MessageBox.Show("Nhập sai mật khẩu hiện tại!");
                    return;
                }
            }
            TaiKhoan_DTO tk = new TaiKhoan_DTO();
            tk.IMaTK = taiKhoan.IMaTK;
            tk.IMaNV = taiKhoan.IMaNV;
            tk.STenDN = taiKhoan.STenDN;
            tk.SVaiTro = taiKhoan.SVaiTro;
            tk.SMatKhau = txtXacNhan.Text;
            using (var md5 = MD5.Create())
                {
                    tk.SMatKhau = TaiKhoan_BUS.GetMd5Hash(md5, txtXacNhan.Text);
                }
            if (!TaiKhoan_BUS.SuaTaiKhoan(tk))
            {
                MessageBox.Show("Đổi mật khẩu thất bại.");
                return;
            }
            MessageBox.Show("Đã đổi mật khẩu.");
            this.Close();
        }
    }
}
