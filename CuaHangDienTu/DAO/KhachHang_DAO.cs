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
    public class KhachHang_DAO
    {
        static SqlConnection con;

        // Lấy thông tin 1 khách hàng theo mã
        public static KhachHang_DTO LayThongTinKhach(int maK)
        {
            string query = $"SELECT * FROM tblKhach WHERE mak = {maK}";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            KhachHang_DTO kh = new KhachHang_DTO();
            kh.IMaK = Convert.ToInt32(dt.Rows[0]["mak"]);
            kh.STenK = dt.Rows[0]["tenk"].ToString();
            kh.SGioiTinhK = dt.Rows[0]["gioitinhk"].ToString();
            kh.SSDTK = dt.Rows[0]["sdtk"].ToString();
            kh.DNgaySinhK = Convert.ToDateTime(dt.Rows[0]["ngaysinhk"]);

            return kh;
        }

        // Lấy danh sách khách hàng
        public static List<KhachHang_DTO> LayDanhSachKhach()
        {
            string query = "SELECT * FROM tblKhach";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;
                
            List<KhachHang_DTO> dsKhach = new List<KhachHang_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                KhachHang_DTO kh = new KhachHang_DTO();
                kh.IMaK = Convert.ToInt32(row["mak"]);
                kh.STenK = row["tenk"].ToString();
                kh.SGioiTinhK = row["gioitinhk"].ToString();
                kh.SSDTK = row["sdtk"].ToString();
                kh.DNgaySinhK = Convert.ToDateTime(row["ngaysinhk"]);

                dsKhach.Add(kh);
            }

            return dsKhach;
        }

        // Thêm khách hàng
        public static bool ThemKhach(KhachHang_DTO kh)
        {
            string query = string.Format(
                @"INSERT INTO tblKhach (tenk, gioitinhk, sdtk, ngaysinhk)
                  VALUES (N'{0}', N'{1}', N'{2}', '{3}')",
                kh.STenK, kh.SGioiTinhK, kh.SSDTK, kh.DNgaySinhK.ToString("yyyy-MM-dd")
            );

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Xóa khách hàng
        public static bool XoaKhach(int maK)
        {
            string query = $"DELETE FROM tblKhach WHERE mak = {maK}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Sửa thông tin khách hàng
        public static bool SuaKhach(KhachHang_DTO kh)
        {
            string query = string.Format(
                @"UPDATE tblKhach SET 
                    tenk = N'{0}', 
                    gioitinhk = N'{1}', 
                    sdtk = N'{2}', 
                    ngaysinhk = '{3}'
                  WHERE mak = {4}",
                kh.STenK, kh.SGioiTinhK, kh.SSDTK, kh.DNgaySinhK.ToString("yyyy-MM-dd"), kh.IMaK
            );

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Tìm kiếm khách hàng theo tên
        public static List<KhachHang_DTO> TimKhachTheoTen(string tenK)
        {
            string query = string.Format(
                "SELECT * FROM tblKhach WHERE tenk LIKE N'%{0}%'",
                tenK
            );

            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            List<KhachHang_DTO> dsKhach = new List<KhachHang_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                KhachHang_DTO kh = new KhachHang_DTO();
                kh.IMaK = Convert.ToInt32(row["mak"]);
                kh.STenK = row["tenk"].ToString();
                kh.SGioiTinhK = row["gioitinhk"].ToString();
                kh.SSDTK = row["sdtk"].ToString();
                kh.DNgaySinhK = Convert.ToDateTime(row["ngaysinhk"]);

                dsKhach.Add(kh);
            }

            return dsKhach;
        }
    }
}
