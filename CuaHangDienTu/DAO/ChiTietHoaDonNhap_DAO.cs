using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class ChiTietHoaDonNhap_DAO
    {
        static SqlConnection con;

        public static List<ChiTietHoaDonNhap_DTO> LayTatCaChiTietHoaDonNhap()
        {
            string query = "SELECT * FROM tblCTHDNhap ORDER BY mahdn";
            con = DataProvider.MoKetNoi();

            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);

            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<ChiTietHoaDonNhap_DTO> lstChiTiet = new List<ChiTietHoaDonNhap_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ChiTietHoaDonNhap_DTO ct = new ChiTietHoaDonNhap_DTO
                {
                    IMaHDN = Convert.ToInt32(dt.Rows[i]["mahdn"]),
                    IMaSP = Convert.ToInt32(dt.Rows[i]["masp"]),
                    FSoLuongN = float.Parse(dt.Rows[i]["soluongn"].ToString()),
                    FDonGiaN = float.Parse(dt.Rows[i]["dongian"].ToString()),
                    FThanhTienN = float.Parse(dt.Rows[i]["thanhtienn"].ToString())
                };

                lstChiTiet.Add(ct);
            }

            DataProvider.DongKetNoi(con);
            return lstChiTiet;
        }

        public static bool ThemChiTietHoaDonNhap(ChiTietHoaDonNhap_DTO cthdn)
        {
            string query = string.Format(@"
                INSERT INTO tblCTHDNhap (mahdn, masp, soluongn, dongian, thanhtienn)
                VALUES ({0}, {1}, {2}, {3}, {4})",
                cthdn.IMaHDN,
                cthdn.IMaSP,
                cthdn.FSoLuongN,
                cthdn.FDonGiaN,
                cthdn.FThanhTienN
            );

            con = DataProvider.MoKetNoi();
            bool result = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return result;
        }

        public static List<ChiTietHoaDonNhap_DTO> LayChiTietTheoMaHDN(int maHDN)
        {
            string query = $"SELECT * FROM tblCTHDNhap WHERE mahdn = {maHDN}";
            con = DataProvider.MoKetNoi();

            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<ChiTietHoaDonNhap_DTO> lstChiTiet = new List<ChiTietHoaDonNhap_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                ChiTietHoaDonNhap_DTO cthdn = new ChiTietHoaDonNhap_DTO
                {
                    IMaHDN = Convert.ToInt32(row["mahdn"]),
                    IMaSP = Convert.ToInt32(row["masp"]),
                    FSoLuongN = float.Parse(row["soluongn"].ToString()),
                    FDonGiaN = float.Parse(row["dongian"].ToString()),
                    FThanhTienN = float.Parse(row["thanhtienn"].ToString())
                };
                lstChiTiet.Add(cthdn);
            }

            DataProvider.DongKetNoi(con);
            return lstChiTiet;
        }

        public static bool XoaChiTietHoaDonTheoMaHD(int maHD)
        {
            string query = $"DELETE FROM tblCTHDNhap WHERE mahdn = {maHD}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}
