using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class KhachHang_DTO
    {
        private int iMaK;
        public int IMaK
        {
            get { return iMaK; }
            set { iMaK = value; }
        }

        private string sTenK;
        public string STenK
        {
            get { return sTenK; }
            set { sTenK = value; }
        }

        private string sGioiTinhK;
        public string SGioiTinhK
        {
            get { return sGioiTinhK; }
            set { sGioiTinhK = value; }
        }

        private string sSDTK;
        public string SSDTK
        {
            get { return sSDTK; }
            set { sSDTK = value; }
        }

        private DateTime dNgaySinhK;
        public DateTime DNgaySinhK
        {
            get { return dNgaySinhK; }
            set { dNgaySinhK = value; }
        }
    }
}
