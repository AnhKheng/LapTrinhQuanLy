using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    public class HoaDonNhap_DAO
    {
        static SqlConnection con;

        // Thêm hóa đơn nhập, trả về mã hóa đơn nhập vừa thêm (IDENTITY)
        public static int ThemHoaDonNhap(HoaDonNhap_DTO hdn)
        {
            string query = string.Format(@"
                INSERT INTO tblHoaDonNhap (maql, ngayn, mancc, tongtien)
                VALUES ({0}, '{1}', {2}, {3});
                SELECT SCOPE_IDENTITY();",
                hdn.IMaQL,
                hdn.DNgayN.ToString("yyyy-MM-dd HH:mm:ss"),
                hdn.IMaNCC,
                hdn.FTongTien);

            con = DataProvider.MoKetNoi();
            object kq = DataProvider.TruyVanLayGiaTriDon(query, con);
            DataProvider.DongKetNoi(con);

            if (kq != null)
            {
                return Convert.ToInt32(kq); // ép sang int thành công
            }

            return -1; // lỗi
        }

        // Lấy danh sách tất cả hóa đơn nhập
        public static List<HoaDonNhap_DTO> LayDanhSachHoaDonNhap()
        {
            string query = "SELECT * FROM tblHoaDonNhap";
            con = DataProvider.MoKetNoi();

            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<HoaDonNhap_DTO> lstHDN = new List<HoaDonNhap_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HoaDonNhap_DTO hdn = new HoaDonNhap_DTO();
                hdn.IMaHDN = Convert.ToInt32(dt.Rows[i]["mahdn"]);
                hdn.IMaQL = Convert.ToInt32(dt.Rows[i]["maql"]);
                hdn.DNgayN = Convert.ToDateTime(dt.Rows[i]["ngayn"]);
                hdn.IMaNCC = Convert.ToInt32(dt.Rows[i]["mancc"]);
                hdn.FTongTien = float.Parse(dt.Rows[i]["tongtien"].ToString());

                lstHDN.Add(hdn);
            }

            DataProvider.DongKetNoi(con);
            return lstHDN;
        }

        public static bool XoaHoaDonNhap(int maHD)
        {
            string query = $"DELETE FROM tblHoaDonNhap WHERE mahdn = {maHD}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}
