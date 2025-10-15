using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class NhanVien_DAO
    {
        static SqlConnection con;

        public static NhanVien_DTO LayThongTinNhanVien(int manv)
        {
            string sTruyVan = string.Format(
                @"SELECT * FROM tblNhanVien 
          WHERE manv = {0}", manv
            );

            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            NhanVien_DTO nv = new NhanVien_DTO();
            nv.IMaNV = Convert.ToInt32(dt.Rows[0]["manv"]);
            nv.SHoLotNV = dt.Rows[0]["holotnv"].ToString();
            nv.STenNV = dt.Rows[0]["tennv"].ToString();
            nv.SChucVuNV = dt.Rows[0]["chucvunv"].ToString();
            nv.SGioiTinhNV = dt.Rows[0]["gioitinhnv"].ToString();
            nv.SDiaChiNV = dt.Rows[0]["diachinv"].ToString();
            nv.SSDTNV = dt.Rows[0]["sdtnv"].ToString();
            nv.DNgaySinhNV = Convert.ToDateTime(dt.Rows[0]["ngaysinhnv"]);


            return nv;
        }
        public static List<NhanVien_DTO> LayNhanVienTheoGioiTinh(string gt)
        {
            string sTruyVan = string.Format(
                @"SELECT * FROM tblNhanVien 
          WHERE gioitinhnv = N'{0}'", gt
            );

            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;
            List<NhanVien_DTO> dsNhanVien = new List<NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]);
                nv.SHoLotNV = dt.Rows[i]["holotnv"].ToString();
                nv.STenNV = dt.Rows[i]["tennv"].ToString();
                nv.SChucVuNV = dt.Rows[i]["chucvunv"].ToString();
                nv.SGioiTinhNV = dt.Rows[i]["gioitinhnv"].ToString();
                nv.SDiaChiNV = dt.Rows[i]["diachinv"].ToString();
                nv.SSDTNV = dt.Rows[i]["sdtnv"].ToString();
                nv.DNgaySinhNV = Convert.ToDateTime(dt.Rows[i]["ngaysinhnv"]);
                dsNhanVien.Add(nv);
            }

            return dsNhanVien;
        }

        public static List<NhanVien_DTO> LayDanhSachNhanVien()
        {
            string query = "SELECT * FROM tblNhanVien";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            List<NhanVien_DTO> dsNhanVien = new List<NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]);
                nv.SHoLotNV = dt.Rows[i]["holotnv"].ToString();
                nv.STenNV = dt.Rows[i]["tennv"].ToString();
                nv.SChucVuNV = dt.Rows[i]["chucvunv"].ToString();
                nv.SGioiTinhNV = dt.Rows[i]["gioitinhnv"].ToString();
                nv.SDiaChiNV = dt.Rows[i]["diachinv"].ToString();
                nv.SSDTNV = dt.Rows[i]["sdtnv"].ToString();
                nv.DNgaySinhNV = Convert.ToDateTime(dt.Rows[i]["ngaysinhnv"]);

                dsNhanVien.Add(nv);
            }

            return dsNhanVien;
        }

        // Thêm nhân viên
        public static bool ThemNhanVien(NhanVien_DTO nv)
        {
            string query = string.Format(
                @"INSERT INTO tblNhanVien (holotnv, tennv, chucvunv, gioitinhnv, diachinv, sdtnv, ngaysinhnv)
                  VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', '{6}')",
                nv.SHoLotNV, nv.STenNV, nv.SChucVuNV, nv.SGioiTinhNV,
                nv.SDiaChiNV, nv.SSDTNV, nv.DNgaySinhNV.ToString("yyyy-MM-dd")
            );

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static int ThemVaLayMaNhanVien(NhanVien_DTO nv)
        {
            string query = string.Format(
                @"INSERT INTO tblNhanVien (holotnv, tennv, chucvunv, gioitinhnv, diachinv, sdtnv, ngaysinhnv)
          OUTPUT INSERTED.manv
          VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', '{5}', '{6}')",
                nv.SHoLotNV, nv.STenNV, nv.SChucVuNV, nv.SGioiTinhNV,
                nv.SDiaChiNV, nv.SSDTNV, nv.DNgaySinhNV.ToString("yyyy-MM-dd")
            );

            SqlConnection con = DataProvider.MoKetNoi();
            int maNV = DataProvider.ThucThiVaLayID(query, con);
            DataProvider.DongKetNoi(con);
            return maNV;
        }

        // Xóa nhân viên
        public static bool XoaNhanVien(int maNV)
        {
            string query = $"DELETE FROM tblNhanVien WHERE manv = {maNV}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Sửa nhân viên
        public static bool SuaNhanVien(NhanVien_DTO nv)
        {
            string query = string.Format(
                @"UPDATE tblNhanVien SET 
                    holotnv = N'{0}', 
                    tennv = N'{1}', 
                    chucvunv = N'{2}', 
                    gioitinhnv = N'{3}', 
                    diachinv = N'{4}', 
                    sdtnv = N'{5}', 
                    ngaysinhnv = '{6}'
                  WHERE manv = {7}",
                nv.SHoLotNV, nv.STenNV, nv.SChucVuNV, nv.SGioiTinhNV,
                nv.SDiaChiNV, nv.SSDTNV, nv.DNgaySinhNV.ToString("yyyy-MM-dd"), nv.IMaNV
            );

            con = DataProvider.MoKetNoi();

            bool kq1 = DataProvider.TruyVanKhongLayDuLieu(query, con);
            string queryTaiKhoan = string.Format(
            @"UPDATE tblTaiKhoan 
            SET vaitro = N'{0}' 
            WHERE manv = {1}",
            nv.SChucVuNV, nv.IMaNV);
            bool kq2 = DataProvider.TruyVanKhongLayDuLieu(queryTaiKhoan, con);
            DataProvider.DongKetNoi(con);
            return kq1 && kq2;
        }

        // Tìm kiếm nhân viên theo tên
        public static List<NhanVien_DTO> TimNhanVienTheoTen(string tenNV)
        {
            string query = string.Format(
                "SELECT * FROM tblNhanVien WHERE tennv LIKE N'%{0}%'",
                tenNV
            );

            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            List<NhanVien_DTO> dsNhanVien = new List<NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]);
                nv.SHoLotNV = dt.Rows[i]["holotnv"].ToString();
                nv.STenNV = dt.Rows[i]["tennv"].ToString();
                nv.SChucVuNV = dt.Rows[i]["chucvunv"].ToString();
                nv.SGioiTinhNV = dt.Rows[i]["gioitinhnv"].ToString();
                nv.SDiaChiNV = dt.Rows[i]["diachinv"].ToString();
                nv.SSDTNV = dt.Rows[i]["sdtnv"].ToString();
                nv.DNgaySinhNV = Convert.ToDateTime(dt.Rows[i]["ngaysinhnv"]);

                dsNhanVien.Add(nv);
            }

            return dsNhanVien;
        }
    }
}
