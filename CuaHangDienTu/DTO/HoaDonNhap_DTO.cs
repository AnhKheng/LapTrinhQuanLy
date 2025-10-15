using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDonNhap_DTO
    {
        private int iMaHDN;
        public int IMaHDN
        {
            get { return iMaHDN; }
            set { iMaHDN = value; }
        }

        private int iMaQL;
        public int IMaQL
        {
            get { return iMaQL; }
            set { iMaQL = value; }
        }

        private DateTime dNgayN;
        public DateTime DNgayN
        {
            get { return dNgayN; }
            set { dNgayN = value; }
        }

        private int iMaNCC;
        public int IMaNCC
        {
            get { return iMaNCC; }
            set { iMaNCC = value; }
        }

        private float fTongTien;
        public float FTongTien
        {
            get { return fTongTien; }
            set { fTongTien = value; }
        }
    }
}
