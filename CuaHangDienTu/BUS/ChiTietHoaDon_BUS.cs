using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class ChiTietHoaDon_BUS
    {
        public static List<ChiTietHoaDon_DTO> LayTatCaChiTietHoaDon()
        {
            return ChiTietHoaDon_DAO.LayDanhSachChiTietHoaDon();
        }
        public static bool ThemChiTietHD(ChiTietHoaDon_DTO cthd)
        {
            return ChiTietHoaDon_DAO.ThemChiTietHoaDon(cthd);
        }

        public static List<ChiTietHoaDon_DTO> LayChiTietTheoMaHD(int mahd)
        {
            return ChiTietHoaDon_DAO.LayChiTietTheoMaHD(mahd);
        }
        public static bool XoaChiTietHoaDonTheoMaHD(int maHD)
        {
            return ChiTietHoaDon_DAO.XoaChiTietHoaDonTheoMaHD(maHD);
        }
    }
}
