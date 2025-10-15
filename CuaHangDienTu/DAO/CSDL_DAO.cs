using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class CSDL_DAO
    {
        static SqlConnection con;
        // Backup
        public static bool SaoLuuDuLieu(string sDuongDan)
        {
            string sTen = "QuanLyCHDT(" + DateTime.Now.Day.ToString() + "_" +
                        DateTime.Now.Month.ToString() + "_" +
                        DateTime.Now.Year.ToString() + "_" +
                        DateTime.Now.Hour.ToString() + "_" +
                        DateTime.Now.Minute.ToString() + ").bak";
            string sql = "BACKUP DATABASE QuanLyCHDT TO DISK = N'" + sDuongDan + sTen + "'";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, con);
            return kq;
        }

        public static bool PhucHoiDuLieu(string duongDanBak)
        {
            string tenCSDL = "QuanLyCHDT";
            string sql = $@"
    USE master;
    ALTER DATABASE [{tenCSDL}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    RESTORE DATABASE [{tenCSDL}] FROM DISK = N'{duongDanBak}' WITH REPLACE;
    ALTER DATABASE [{tenCSDL}] SET MULTI_USER;";

            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, con);
            return kq;

        }
    }
}
