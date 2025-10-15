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
    public class NCC_DAO
    {
        static SqlConnection con;

        public static List<NCC_DTO> LayDanhSachNhaCungCap()
        {
            string sTruyVan = "SELECT * FROM tblNCC";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<NCC_DTO> lstNCC = new List<NCC_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                NCC_DTO ncc = new NCC_DTO();
                ncc.IMaNCC = Convert.ToInt32(row["mancc"]);
                ncc.STenNCC = row["tenncc"].ToString();
                ncc.SDiaChiNCC = row["diachincc"].ToString();
                ncc.SSDTNCC = row["sdtncc"].ToString();
                lstNCC.Add(ncc);
            }
            DataProvider.DongKetNoi(con);
            return lstNCC;
        }

        public static bool ThemNhaCungCap(NCC_DTO ncc)
        {
            string sTruyVan = string.Format(
                @"INSERT INTO tblNCC (tenncc, diachincc, sdtncc)
                  VALUES (N'{0}', N'{1}', '{2}')",
                ncc.STenNCC, ncc.SDiaChiNCC, ncc.SSDTNCC);

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaNhaCungCap(int maNCC)
        {
            string sTruyVan = $"DELETE FROM tblNCC WHERE mancc = {maNCC}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaNhaCungCap(NCC_DTO ncc)
        {
            string sTruyVan = string.Format(
                @"UPDATE tblNCC
                  SET tenncc = N'{0}', diachincc = N'{1}', sdtncc = '{2}'
                  WHERE mancc = {3}",
                ncc.STenNCC, ncc.SDiaChiNCC, ncc.SSDTNCC, ncc.IMaNCC);

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static List<NCC_DTO> TimNhaCungCapTheoTen(string tenNCC)
        {
            string sTruyVan = string.Format("SELECT * FROM tblNCC WHERE tenncc LIKE N'%{0}%'", tenNCC);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<NCC_DTO> lstNCC = new List<NCC_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                NCC_DTO ncc = new NCC_DTO();
                ncc.IMaNCC = Convert.ToInt32(row["mancc"]);
                ncc.STenNCC = row["tenncc"].ToString();
                ncc.SDiaChiNCC = row["diachincc"].ToString();
                ncc.SSDTNCC = row["sdtncc"].ToString();
                lstNCC.Add(ncc);
            }
            DataProvider.DongKetNoi(con);
            return lstNCC;
        }
        
    }

}

