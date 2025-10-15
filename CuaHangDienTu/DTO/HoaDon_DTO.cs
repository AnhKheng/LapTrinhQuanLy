using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDon_DTO
    {
        private int iMaHD;
        public int IMaHD
        {
            get { return iMaHD; }
            set { iMaHD = value; }
        }

        private int iMaNV;
        public int IMaNV
        {
            get { return iMaNV; }
            set { iMaNV = value; }
        }

        private DateTime dtNgayBan;
        public DateTime DtNgayBan
        {
            get { return dtNgayBan; }
            set { dtNgayBan = value; }
        }

        private int iMaK;
        public int IMaK
        {
            get { return iMaK; }
            set { iMaK = value; }
        }

        private float fTongTien;
        public float FTongTien
        {
            get { return fTongTien; }
            set { fTongTien = value; }
        }
    }
}
