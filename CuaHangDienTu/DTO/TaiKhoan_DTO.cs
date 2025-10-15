using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiKhoan_DTO
    {
        private int iMaTK;
        public int IMaTK
        {
            get { return iMaTK; }
            set { iMaTK = value; }
        }

        private int iMaNV;
        public int IMaNV
        {
            get { return iMaNV; }
            set { iMaNV = value; }
        }

        private string sTenDN;
        public string STenDN
        {
            get { return sTenDN; }
            set { sTenDN = value; }
        }

        private string sMatKhau;
        public string SMatKhau
        {
            get { return sMatKhau; }
            set { sMatKhau = value; }
        }

        private string sVaiTro;
        public string SVaiTro
        {
            get { return sVaiTro; }
            set { sVaiTro = value; }
        }

    }

}
