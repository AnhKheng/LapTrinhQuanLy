using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class ChiTietHoaDonNhap_BUS
    {
        public static List<ChiTietHoaDonNhap_DTO> LayTatCaChiTietHoaDonNhap()
        {
            return ChiTietHoaDonNhap_DAO.LayTatCaChiTietHoaDonNhap();
        }
        public static bool ThemChiTietHDN(ChiTietHoaDonNhap_DTO cthdn)
        {
            return ChiTietHoaDonNhap_DAO.ThemChiTietHoaDonNhap(cthdn);
        }

        public static List<ChiTietHoaDonNhap_DTO> LayChiTietTheoMaHDN(int mahdn)
        {
            return ChiTietHoaDonNhap_DAO.LayChiTietTheoMaHDN(mahdn);
        }

        public static bool XoaChiTietHoaDonTheoMaHD(int maHD)
        {
            return ChiTietHoaDonNhap_DAO.XoaChiTietHoaDonTheoMaHD(maHD);
        }
    }
}
