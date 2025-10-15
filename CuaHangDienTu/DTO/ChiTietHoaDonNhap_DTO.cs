using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietHoaDonNhap_DTO
    {
        private int iMaHDN;
        public int IMaHDN
        {
            get { return iMaHDN; }
            set { iMaHDN = value; }
        }

        private int iMaSP;
        public int IMaSP
        {
            get { return iMaSP; }
            set { iMaSP = value; }
        }

        private float fSoLuongN;
        public float FSoLuongN
        {
            get { return fSoLuongN; }
            set { fSoLuongN = value; }
        }

        private float fDonGiaN;
        public float FDonGiaN
        {
            get { return fDonGiaN; }
            set { fDonGiaN = value; }
        }


        private float fThanhTienN;
        public float FThanhTienN
        {
            get { return fThanhTienN; }
            set { fThanhTienN = value; }
        }
    }
}
