using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietHoaDon_DTO
    {
        private int iMaHD;
        public int IMaHD
        {
            get { return iMaHD; }
            set { iMaHD = value; }
        }

        private int iMaSP;
        public int IMaSP
        {
            get { return iMaSP; }
            set { iMaSP = value; }
        }

        private float fSoLuong;
        public float FSoLuong
        {
            get { return fSoLuong; }
            set { fSoLuong = value; }
        }

        private float fDonGia;
        public float FDonGia
        {
            get { return fDonGia; }
            set { fDonGia = value; }
        }

        private float fGiamGia;
        public float FGiamGia
        {
            get { return fGiamGia; }
            set { fGiamGia = value; }
        }

        private float fThanhTien;
        public float FThanhTien
        {
            get { return fThanhTien; }
            set { fThanhTien = value; }
        }
    }
}
