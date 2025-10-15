using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;

namespace GUI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static TaiKhoan_DTO CurrentUser { get; set; }
        [STAThread]
        
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                frmDangNhap loginForm = new frmDangNhap();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    CurrentUser = loginForm.NguoiDung;
                    Application.Run(new frmMain());
                }
                else
                {
                    break; // Thoát khỏi vòng lặp nếu người dùng không đăng nhập
                }
            }
        }
    }
}
