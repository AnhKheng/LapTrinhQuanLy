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
    public class ChiTietHoaDon_DAO
    {
        static SqlConnection con;

        public static List<ChiTietHoaDon_DTO> LayDanhSachChiTietHoaDon()
        {
            string query = "SELECT * FROM tblChiTietHD";
            con = DataProvider.MoKetNoi();

            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);

            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<ChiTietHoaDon_DTO> lstChiTiet = new List<ChiTietHoaDon_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ChiTietHoaDon_DTO ct = new ChiTietHoaDon_DTO
                {
                    IMaHD = Convert.ToInt32(dt.Rows[i]["mahd"]),
                    IMaSP = Convert.ToInt32(dt.Rows[i]["masp"]),
                    FSoLuong = float.Parse(dt.Rows[i]["soluong"].ToString()),
                    FDonGia = float.Parse(dt.Rows[i]["dongia"].ToString()),
                    FGiamGia = float.Parse(dt.Rows[i]["giamgia"].ToString()),
                    FThanhTien = float.Parse(dt.Rows[i]["thanhtien"].ToString())
                };

                lstChiTiet.Add(ct);
            }

            DataProvider.DongKetNoi(con);
            return lstChiTiet;
        }

        public static bool ThemChiTietHoaDon(ChiTietHoaDon_DTO cthd)
        {
            string query = string.Format(@"
                INSERT INTO tblChiTietHD (mahd, masp, soluong, dongia, giamgia, thanhtien)
                VALUES ({0}, {1}, {2}, {3}, {4}, {5})",
                cthd.IMaHD,
                cthd.IMaSP,
                cthd.FSoLuong,
                cthd.FDonGia,
                cthd.FGiamGia,
                cthd.FThanhTien
            );

            con = DataProvider.MoKetNoi();
            bool result = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return result;
        }

        public static List<ChiTietHoaDon_DTO> LayChiTietTheoMaHD(int maHD)
        {
            string query = $"SELECT * FROM tblChiTietHD WHERE mahd = {maHD}";
            con = DataProvider.MoKetNoi();

            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<ChiTietHoaDon_DTO> lstChiTiet = new List<ChiTietHoaDon_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                ChiTietHoaDon_DTO cthd = new ChiTietHoaDon_DTO
                {
                    IMaHD = Convert.ToInt32(row["mahd"]),
                    IMaSP = Convert.ToInt32(row["masp"]),
                    FSoLuong = float.Parse(row["soluong"].ToString()),
                    FDonGia = float.Parse(row["dongia"].ToString()),
                    FGiamGia = float.Parse(row["giamgia"].ToString()),
                    FThanhTien = float.Parse(row["thanhtien"].ToString())
                };
                lstChiTiet.Add(cthd);
            }

            DataProvider.DongKetNoi(con);
            return lstChiTiet;
        }

        public static bool XoaChiTietHoaDonTheoMaHD(int maHD)
        {
            string query = $"DELETE FROM tblChiTietHD WHERE mahd = {maHD}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}
