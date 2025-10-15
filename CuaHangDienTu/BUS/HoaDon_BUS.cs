using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class HoaDon_BUS
    {

        public static List<HoaDon_DTO> LayTatCaHoaDon()
        {
            return HoaDon_DAO.LayDanhSachHoaDon();
        }
        public static int ThemHoaDon(HoaDon_DTO kh)
        {
            return HoaDon_DAO.ThemHoaDon(kh);
        }
        public static List<HoaDon_DTO> LayHoaDonTheoThangNam(int thang,int nam)
        {
            return HoaDon_DAO.LayHoaDonTheoThangNam(thang,nam);
        }
        public static bool XoaHoaDon(int mahd)
        {
            return HoaDon_DAO.XoaHoaDon(mahd);
        }
    }
}
