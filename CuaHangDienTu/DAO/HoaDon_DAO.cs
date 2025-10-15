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
    public class HoaDon_DAO
    {
        static SqlConnection con;

        public static int ThemHoaDon(HoaDon_DTO hd)
        {
            string query = string.Format(@"
            INSERT INTO tblHoaDon (manv, ngayban, mak, tongtien)
            VALUES ({0}, '{1}', {2}, {3});
            SELECT SCOPE_IDENTITY();",
                    hd.IMaNV, hd.DtNgayBan.ToString("yyyy-MM-dd HH:mm:ss"), hd.IMaK, hd.FTongTien);

            con = DataProvider.MoKetNoi();
            object kq = DataProvider.TruyVanLayGiaTriDon(query, con);
            DataProvider.DongKetNoi(con);

            if (kq != null)
            {
                return Convert.ToInt32(kq);
            }

            return -1; // lỗi
        }

        public static List<HoaDon_DTO> LayDanhSachHoaDon()
        {
            string query = "SELECT * FROM tblHoaDon";
            con = DataProvider.MoKetNoi();

            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<HoaDon_DTO> lstHoaDon = new List<HoaDon_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HoaDon_DTO hd = new HoaDon_DTO();
                hd.IMaHD = Convert.ToInt32(dt.Rows[i]["mahd"]);
                hd.IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]);
                hd.DtNgayBan = Convert.ToDateTime(dt.Rows[i]["ngayban"]);
                hd.IMaK = Convert.ToInt32(dt.Rows[i]["mak"]);
                hd.FTongTien = float.Parse(dt.Rows[i]["tongtien"].ToString());

                lstHoaDon.Add(hd);
            }

            DataProvider.DongKetNoi(con);
            return lstHoaDon;
        }
        public static List<HoaDon_DTO> LayHoaDonTheoThangNam(int thang, int nam)
        {
            string query = string.Format(@"
        SELECT * 
        FROM tblHoaDon 
        WHERE MONTH(ngayban) = {0} AND YEAR(ngayban) = {1}", thang, nam);

            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);

            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<HoaDon_DTO> lstHoaDon = new List<HoaDon_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HoaDon_DTO hd = new HoaDon_DTO
                {
                    IMaHD = Convert.ToInt32(dt.Rows[i]["mahd"]),
                    IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]),
                    DtNgayBan = Convert.ToDateTime(dt.Rows[i]["ngayban"]),
                    IMaK = Convert.ToInt32(dt.Rows[i]["mak"]),
                    FTongTien = float.Parse(dt.Rows[i]["tongtien"].ToString())
                };

                lstHoaDon.Add(hd);
            }

            DataProvider.DongKetNoi(con);
            return lstHoaDon;
        }
        public static bool XoaHoaDon(int maHD)
        {
            string query = $"DELETE FROM tblHoaDon WHERE mahd = {maHD}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

    }
}

