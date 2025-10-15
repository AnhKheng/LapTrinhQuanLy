using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class KhachHang_BUS
    {
        public static List<KhachHang_DTO> LayTatCaKhach()
        {
            return KhachHang_DAO.LayDanhSachKhach();
        }

        public static KhachHang_DTO LayThongTinKhach(int mak)
        {
            return KhachHang_DAO.LayThongTinKhach(mak);
        }

        public static bool ThemKhach(KhachHang_DTO kh)
        {
            return KhachHang_DAO.ThemKhach(kh);
        }

        public static bool XoaKhach(int mak)
        {
            return KhachHang_DAO.XoaKhach(mak);
        }

        public static bool SuaKhach(KhachHang_DTO kh)
        {
            return KhachHang_DAO.SuaKhach(kh);
        }

        public static List<KhachHang_DTO> TimKhachTheoTen(string ten)
        {
            return KhachHang_DAO.TimKhachTheoTen(ten);
        }
    }
}
