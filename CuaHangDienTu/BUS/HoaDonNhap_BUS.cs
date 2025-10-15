using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class HoaDonNhap_BUS
    {
        // Lấy danh sách toàn bộ hóa đơn nhập
        public static List<HoaDonNhap_DTO> LayTatCaHoaDonNhap()
        {
            return HoaDonNhap_DAO.LayDanhSachHoaDonNhap();
        }

        // Thêm hóa đơn nhập, trả về mã vừa thêm
        public static int ThemHoaDonNhap(HoaDonNhap_DTO hdn)
        {
            return HoaDonNhap_DAO.ThemHoaDonNhap(hdn);
        }

        public static bool XoaHoaDonNhap(int mahd)
        {
            return HoaDonNhap_DAO.XoaHoaDonNhap(mahd);
        }
    }
}
