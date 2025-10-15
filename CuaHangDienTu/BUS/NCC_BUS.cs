using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class NCC_BUS
    {
        public static List<NCC_DTO> LayTatCaNCC()
        {
            return NCC_DAO.LayDanhSachNhaCungCap();
        }

        public static bool ThemNCC(NCC_DTO ncc)
        {
            return NCC_DAO.ThemNhaCungCap(ncc);
        }

        public static bool XoaNCC(int maNCC)
        {
            return NCC_DAO.XoaNhaCungCap(maNCC);
        }

        public static bool SuaNCC(NCC_DTO ncc)
        {
            return NCC_DAO.SuaNhaCungCap(ncc);
        }

        public static List<NCC_DTO> TimNCCTheoTen(string tenNCC)
        {
            return NCC_DAO.TimNhaCungCapTheoTen(tenNCC);
        }
    }
}
