using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NCC_DTO
    {
        private int iMaNCC;
        public int IMaNCC
        {
            get { return iMaNCC; }
            set { iMaNCC = value; }
        }

        private string sTenNCC;
        public string STenNCC
        {
            get { return sTenNCC; }
            set { sTenNCC = value; }
        }

        private string sDiaChiNCC;
        public string SDiaChiNCC
        {
            get { return sDiaChiNCC; }
            set { sDiaChiNCC = value; }
        }

        private string sSDTNCC;
        public string SSDTNCC
        {
            get { return sSDTNCC; }
            set { sSDTNCC = value; }
        }
    }
}
