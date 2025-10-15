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
    public class TaiKhoan_DAO
    {
        static SqlConnection con;
        public static List<TaiKhoan_DTO> LayDanhSachTaiKhoan()
        {
            string sTruyVan = "SELECT * FROM tblTaiKhoan";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<TaiKhoan_DTO> lstTaiKhoan = new List<TaiKhoan_DTO>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                TaiKhoan_DTO tk = new TaiKhoan_DTO();
                tk.IMaTK = Convert.ToInt32(dt.Rows[i]["matk"]);
                tk.IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]);
                tk.STenDN = dt.Rows[i]["tendn"].ToString();
                tk.SMatKhau = dt.Rows[i]["matkhau"].ToString();
                tk.SVaiTro = dt.Rows[i]["vaitro"].ToString();

                lstTaiKhoan.Add(tk);
            }

            return lstTaiKhoan;
        }
        public static TaiKhoan_DTO LayNguoiDung(string tendangnhap, string matkhau)
        {
            string sTruyVan = string.Format(
                @"SELECT * FROM tblTaiKhoan 
                  WHERE tendn = N'{0}' AND matkhau = N'{1}'",
                tendangnhap, matkhau
            );

            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            TaiKhoan_DTO tk = new TaiKhoan_DTO();
            tk.IMaTK = Convert.ToInt32(dt.Rows[0]["matk"]);
            tk.IMaNV = Convert.ToInt32(dt.Rows[0]["manv"]);
            tk.STenDN = dt.Rows[0]["tendn"].ToString();
            tk.SMatKhau = dt.Rows[0]["matkhau"].ToString();
            tk.SVaiTro = dt.Rows[0]["vaitro"].ToString();
            return tk;
        }

        public static bool ThemTaiKhoan(TaiKhoan_DTO tk)
        {
            string query = string.Format(
                @"INSERT INTO tblTaiKhoan (manv, tendn, matkhau, vaitro) 
                  VALUES ({0}, N'{1}', '{2}', N'{3}')",
                tk.IMaNV, tk.STenDN, tk.SMatKhau, tk.SVaiTro
            );

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Xóa tài khoản
        public static bool XoaTaiKhoan(int maTK)
        {
            string query = $"DELETE FROM tblTaiKhoan WHERE matk = {maTK}";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Sửa tài khoản
        public static bool SuaTaiKhoan(TaiKhoan_DTO tk)
        {
            string query = string.Format(
                @"UPDATE tblTaiKhoan SET 
                    manv = {0}, 
                    tendn = N'{1}', 
                    matkhau = '{2}', 
                    vaitro = N'{3}' 
                  WHERE matk = {4}",
                tk.IMaNV, tk.STenDN, tk.SMatKhau, tk.SVaiTro, tk.IMaTK
            );

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Tìm tài khoản theo tên đăng nhập
        public static List<TaiKhoan_DTO> TimTaiKhoanTheoTen(string tenDN)
        {
            string query = string.Format(
                "SELECT * FROM tblTaiKhoan WHERE tendn LIKE N'%{0}%'",
                tenDN
            );

            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(query, con);
            DataProvider.DongKetNoi(con);

            if (dt.Rows.Count == 0)
                return null;

            List<TaiKhoan_DTO> dsTaiKhoan = new List<TaiKhoan_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                TaiKhoan_DTO tk = new TaiKhoan_DTO();
                tk.IMaTK = Convert.ToInt32(dt.Rows[i]["matk"]);
                tk.IMaNV = Convert.ToInt32(dt.Rows[i]["manv"]);
                tk.STenDN = dt.Rows[i]["tendn"].ToString();
                tk.SMatKhau = dt.Rows[i]["matkhau"].ToString(); // đã mã hóa
                tk.SVaiTro = dt.Rows[i]["vaitro"].ToString();

                dsTaiKhoan.Add(tk);
            }

            return dsTaiKhoan;
        }
    }
}
