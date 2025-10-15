using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPham_DTO
    {
        private int iMaSP;
        public int IMaSP
        {
            get { return iMaSP; }
            set { iMaSP = value; }
        }

        private string sTenSP;
        public string STenSP
        {
            get { return sTenSP; }
            set { sTenSP = value; }
        }

        private int iMaNCC;
        public int IMaNCC
        {
            get { return iMaNCC; }
            set { iMaNCC = value; }
        }

        private float fSoLuong;
        public float FSoLuong
        {
            get { return fSoLuong; }
            set { fSoLuong = value; }
        }

        private float fGiaNhap;
        public float FGiaNhap
        {
            get { return fGiaNhap; }
            set { fGiaNhap = value; }
        }

        private float fGiaBan;
        public float FGiaBan
        {
            get { return fGiaBan; }
            set { fGiaBan = value; }
        }

        private string sLoaiSP;
        public string SLoaiSP
        {
            get { return sLoaiSP; }
            set { sLoaiSP = value; }
        }

        private string sMoTaSP;
        public string SMoTaSP
        {
            get { return sMoTaSP; }
            set { sMoTaSP = value; }
        }
    }
}

