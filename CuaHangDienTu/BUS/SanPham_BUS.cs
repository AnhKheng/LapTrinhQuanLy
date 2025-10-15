using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class SanPham_BUS
    {

        public static List<SanPham_DTO> LayTatCaSanPham()
        {
            return SanPham_DAO.LayDanhSachSanPham();
        }
        public static SanPham_DTO TimSanPhamTheoMa(int masp)
        {
            return SanPham_DAO.TimSanPhamTheoMa(masp);
        }
        public static bool ThemSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.ThemSanPham(sp);
        }
        public static int ThemVaLayMaSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.ThemVaLayMaSanPham(sp);
        }
        public static bool XoaSanPham(int maSP)
        {
            return SanPham_DAO.XoaSanPham(maSP);
        }
        public static bool SuaSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.SuaSanPham(sp);
        }
        public static List<SanPham_DTO> TimSanPhamTheoTen(string ten)
        {
            return SanPham_DAO.TimSanPhamTheoTen(ten);
        }
        public static bool CapNhatSoLuongSau(int maSP, float soLuongBan)
        {
            return SanPham_DAO.CapNhatSoLuongSau(maSP, soLuongBan);
        }
    }
}
