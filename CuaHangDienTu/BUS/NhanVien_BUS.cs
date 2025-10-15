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
    public class NhanVien_BUS
    {

        public static List<NhanVien_DTO> LayTatCaNhanVien()
        {
            return NhanVien_DAO.LayDanhSachNhanVien();
        }
        public static NhanVien_DTO LayThongTinNhanVien(int manv)
        {
            return NhanVien_DAO.LayThongTinNhanVien(manv);
        }
        public static List<NhanVien_DTO> LayNhanVienTheoGioiTinh(string gt)
        {
            return NhanVien_DAO.LayNhanVienTheoGioiTinh(gt);
        }
        public static bool ThemNhanVien(NhanVien_DTO nv)
        {
            return NhanVien_DAO.ThemNhanVien(nv);
        }

        public static int ThemVaLayMaNhanVien(NhanVien_DTO nv)
        {
            return NhanVien_DAO.ThemVaLayMaNhanVien(nv);
        }

        public static bool XoaNhanVien(int manv)
        {
            return NhanVien_DAO.XoaNhanVien(manv);
        }

        public static bool SuaNhanVien(NhanVien_DTO nv)
        {
            return NhanVien_DAO.SuaNhanVien(nv);
        }

        public static List<NhanVien_DTO> TimNhanVienTheoTen(string ten)
        {
            return NhanVien_DAO.TimNhanVienTheoTen(ten);
        }
    }
}
