using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class TaiKhoan_BUS
    {
        public static List<TaiKhoan_DTO> LayTatCaTaiKhoan()
        {
            return TaiKhoan_DAO.LayDanhSachTaiKhoan();
        }
        public static TaiKhoan_DTO LayNguoiDung(string ten, string matkhau)
        {
            MD5 md5Hash = MD5.Create();
            string matkhauMH = TaiKhoan_BUS.GetMd5Hash(md5Hash, matkhau);
            return TaiKhoan_DAO.LayNguoiDung(ten, matkhauMH);
        }

        public static string GetMd5Hash(MD5 md5Hash, string input)
        {

            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        public static bool ThemTaiKhoan(TaiKhoan_DTO tk)
        {
            return TaiKhoan_DAO.ThemTaiKhoan(tk);
        }
        public static bool XoaTaiKhoan(int matk)
        {

            return TaiKhoan_DAO.XoaTaiKhoan(matk);
        }
        public static bool SuaTaiKhoan(TaiKhoan_DTO tk)
        {
            return TaiKhoan_DAO.SuaTaiKhoan(tk);
        }
        public static List<TaiKhoan_DTO> TimTaiKhoanTheoTen(string ten)
        {

            return TaiKhoan_DAO.TimTaiKhoanTheoTen(ten);
        }
    }
}
