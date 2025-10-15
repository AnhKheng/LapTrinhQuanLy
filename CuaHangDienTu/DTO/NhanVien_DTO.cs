using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanVien_DTO
    {
        private int iMaNV;
        public int IMaNV
        {
            get { return iMaNV; }
            set { iMaNV = value; }
        }

        private string sHoLotNV;
        public string SHoLotNV
        {
            get { return sHoLotNV; }
            set { sHoLotNV = value; }
        }

        private string sTenNV;
        public string STenNV
        {
            get { return sTenNV; }
            set { sTenNV = value; }
        }

        private string sChucVuNV;
        public string SChucVuNV
        {
            get { return sChucVuNV; }
            set { sChucVuNV = value; }
        }

        private string sGioiTinhNV;
        public string SGioiTinhNV
        {
            get { return sGioiTinhNV; }
            set { sGioiTinhNV = value; }
        }

        private string sDiaChiNV;
        public string SDiaChiNV
        {
            get { return sDiaChiNV; }
            set { sDiaChiNV = value; }
        }

        private string sSDTNV;
        public string SSDTNV
        {
            get { return sSDTNV; }
            set { sSDTNV = value; }
        }

        private DateTime dNgaySinhNV;
        public DateTime DNgaySinhNV
        {
            get { return dNgaySinhNV; }
            set { dNgaySinhNV = value; }
        }
    }
}
