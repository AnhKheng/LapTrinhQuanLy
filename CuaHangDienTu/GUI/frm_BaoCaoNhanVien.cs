using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;
using Microsoft.Reporting.WinForms;
namespace GUI
{
    public partial class frm_BaoCaoNhanVien : Form
    {
        public frm_BaoCaoNhanVien()
        {
            InitializeComponent();
        }
        private void cbcGioiTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiBaoCao();
        }
        private void frm_BaoCao_Load(object sender, EventArgs e)
        {
            TaiBaoCao();

        }
        private void TaiBaoCao()
        {
            if (cbGioiTinh.Text == "")
            {
                try
                {
                    reportNhanVien.LocalReport.DataSources.Clear();
                    reportNhanVien.LocalReport.ReportEmbeddedResource = "GUI.Report_NhanVien.rdlc";
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportDataSource.Name = "DataSet1";
                    reportDataSource.Value = NhanVien_BUS.LayTatCaNhanVien();
                    reportNhanVien.LocalReport.DataSources.Add(reportDataSource);
                    this.reportNhanVien.RefreshReport();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                try
                {
                    reportNhanVien.LocalReport.DataSources.Clear();
                    reportNhanVien.LocalReport.ReportEmbeddedResource = "GUI.Report_NhanVien.rdlc";
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportDataSource.Name = "DataSet1";
                    reportDataSource.Value = NhanVien_BUS.LayNhanVienTheoGioiTinh(cbGioiTinh.Text);
                    reportNhanVien.LocalReport.DataSources.Add(reportDataSource);
                    this.reportNhanVien.RefreshReport();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
