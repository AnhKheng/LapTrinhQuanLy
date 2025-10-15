using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DTO;

namespace DAO
{
    public class SanPham_DAO
    {
        static SqlConnection con;
        public  static List<SanPham_DTO> LayDanhSachSanPham()
        {
            string sTruyVan = "select * from tblSanPham";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<SanPham_DTO> lstSanPham = new List<SanPham_DTO>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO sp = new SanPham_DTO();
                sp.IMaSP = Convert.ToInt32(dt.Rows[i]["masp"]);
                sp.STenSP = dt.Rows[i]["tensp"].ToString();
                sp.IMaNCC = Convert.ToInt32(dt.Rows[i]["mancc"]);
                sp.FSoLuong = float.Parse(dt.Rows[i]["soluong"].ToString());
                sp.FGiaNhap = float.Parse(dt.Rows[i]["gianhap"].ToString());
                sp.FGiaBan = float.Parse(dt.Rows[i]["giaban"].ToString());
                sp.SLoaiSP = dt.Rows[i]["loaisp"].ToString();
                sp.SMoTaSP = dt.Rows[i]["motasp"].ToString();

                lstSanPham.Add(sp);
            }
            return lstSanPham;
        }

        public static SanPham_DTO TimSanPhamTheoMa(int maSP)
        {
            string sTruyVan = $"SELECT * FROM tblSanPham WHERE MaSP = {maSP}";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            SanPham_DTO sp = new SanPham_DTO
            {
                IMaSP = Convert.ToInt32(row["masp"]),
                STenSP = row["tensp"].ToString(),
                IMaNCC = Convert.ToInt32(row["mancc"]),
                FSoLuong = float.Parse(row["soluong"].ToString()),
                FGiaNhap = float.Parse(row["gianhap"].ToString()),
                FGiaBan = float.Parse(row["giaban"].ToString()),
                SLoaiSP = row["loaisp"].ToString(),
                SMoTaSP = row["motasp"].ToString()
            };

            return sp;
        }
        public static bool ThemSanPham(SanPham_DTO sp)
        {
            string sTruyVan = string.Format(
                @"INSERT INTO tblSanPham (TenSP, MaNCC, SoLuong, GiaNhap, GiaBan, LoaiSP, MoTaSP)
                  VALUES (N'{0}', {1}, {2}, {3}, {4}, N'{5}', N'{6}')",
                sp.STenSP, sp.IMaNCC, sp.FSoLuong, sp.FGiaNhap, sp.FGiaBan, sp.SLoaiSP, sp.SMoTaSP
            );

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static int ThemVaLayMaSanPham(SanPham_DTO sp)
        {
            string query = string.Format(
                @"INSERT INTO tblSanPham (tensp, mancc, soluong, gianhap, giaban, loaisp, motasp)
          OUTPUT INSERTED.masp
          VALUES (N'{0}', {1}, {2}, {3}, {4}, N'{5}', N'{6}')",
                sp.STenSP, sp.IMaNCC, sp.FSoLuong, sp.FGiaNhap, sp.FGiaBan, sp.SLoaiSP, sp.SMoTaSP
            );

            SqlConnection con = DataProvider.MoKetNoi();
            int maSP = DataProvider.ThucThiVaLayID(query, con);
            DataProvider.DongKetNoi(con);
            return maSP;
        }

        public static bool XoaSanPham(int maSP)
        {
            string query = $"DELETE FROM tblSanPham WHERE maSP = {maSP}";
            SqlConnection con = DataProvider.MoKetNoi();
            bool result = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return result;
        }

        public static bool SuaSanPham(SanPham_DTO sp)
        {
            string query = @"UPDATE tblSanPham
                 SET TenSP = N'" + sp.STenSP + @"',
                     MaNCC = " + sp.IMaNCC + @",
                     SoLuong = " + sp.FSoLuong + @",
                     GiaNhap = " + sp.FGiaNhap + @",
                     GiaBan = " + sp.FGiaBan + @",
                     MoTaSP = N'" + sp.SMoTaSP + @"',
                     LoaiSP = N'" + sp.SLoaiSP + @"'
                 WHERE MaSP = " + sp.IMaSP;

            SqlConnection con = DataProvider.MoKetNoi();
            bool result = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return result;
        }

        public static List<SanPham_DTO> TimSanPhamTheoTen(string tensp)
        {
            string sTruyVan = string.Format(@"select * from tblSanPham where tensp like '%{0}%'", tensp);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<SanPham_DTO> lstSanPham = new List<SanPham_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO sp = new SanPham_DTO();
                sp.IMaSP = Convert.ToInt32(dt.Rows[i]["masp"]);
                sp.STenSP = dt.Rows[i]["tensp"].ToString();
                sp.IMaNCC = Convert.ToInt32(dt.Rows[i]["mancc"]);
                sp.FSoLuong = float.Parse(dt.Rows[i]["soluong"].ToString());
                sp.FGiaNhap = float.Parse(dt.Rows[i]["gianhap"].ToString());
                sp.FGiaBan = float.Parse(dt.Rows[i]["giaban"].ToString());
                sp.SLoaiSP = dt.Rows[i]["loaisp"].ToString();
                sp.SMoTaSP = dt.Rows[i]["motasp"].ToString();
                lstSanPham.Add(sp);
            }
            DataProvider.DongKetNoi(con);
            return lstSanPham;
        }



        public static bool CapNhatSoLuongSau(int maSP, float soLuongBan)
        {
            string query = string.Format(@"
        UPDATE tblSanPham
        SET soluong = soluong + ({0})
        WHERE masp = {1}", soLuongBan, maSP);  // soLuongBan âm nếu bán, dương nếu trả hàng

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

    }
}
