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
    public partial class frm_BaoCaoHoaDon : Form
    {
        public frm_BaoCaoHoaDon()
        {
            InitializeComponent();
        }
        private void frm_BaoCaoHoaDon_Load(object sender, EventArgs e)
        {
            TaiBaoCao();
        }
        private void TaiBaoCao()
        {


            if (string.IsNullOrWhiteSpace(cbThang.Text) && string.IsNullOrWhiteSpace(cbNam.Text))
            {
                // Trường hợp chọn "Hiện tất cả", đã xử lý ở phần trên
                reportHoaDon.LocalReport.DataSources.Clear();
                reportHoaDon.LocalReport.ReportEmbeddedResource = "GUI.Report_HoaDon.rdlc";
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DataSet1";
                reportDataSource.Value = HoaDon_BUS.LayTatCaHoaDon();
                reportHoaDon.LocalReport.DataSources.Add(reportDataSource);
                this.reportHoaDon.RefreshReport();

                // Tính tổng doanh thu tất cả hóa đơn
                float tongDoanhThu = 0;
                var allHoaDon = HoaDon_BUS.LayTatCaHoaDon();
                foreach (var hd in allHoaDon)
                {
                    tongDoanhThu += hd.FTongTien;
                }
                return;
            }
            else if (string.IsNullOrWhiteSpace(cbThang.Text) || string.IsNullOrWhiteSpace(cbNam.Text))
            {
                MessageBox.Show("Vui lòng chọn đầy đủ tháng và năm để xem báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                try
                {
                    reportHoaDon.LocalReport.DataSources.Clear();
                    reportHoaDon.LocalReport.ReportEmbeddedResource = "GUI.Report_HoaDon.rdlc";
                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportDataSource.Name = "DataSet1"; 

                    List<HoaDon_DTO> HD = HoaDon_BUS.LayHoaDonTheoThangNam(int.Parse(cbThang.Text), int.Parse(cbNam.Text));
                    if (HD == null)
                    {
                        MessageBox.Show("Không có hóa đơn của tháng!");
                        return;
                    }

                    else
                    {
                        float TongDoanhThu = 0;
                        foreach (HoaDon_DTO hd in HD)
                        {
                            TongDoanhThu += hd.FTongTien;
                        }
                        // Lấy dữ liệu theo tháng/năm
                        var duLieu = HoaDon_BUS.LayHoaDonTheoThangNam(int.Parse(cbThang.Text), int.Parse(cbNam.Text));
                        if (duLieu == null || duLieu.Count == 0)
                        {
                            MessageBox.Show("Không có dữ liệu hóa đơn trong tháng/năm đã chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        reportDataSource.Value = duLieu;
                        reportHoaDon.LocalReport.DataSources.Add(reportDataSource);
                        this.reportHoaDon.RefreshReport();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiBaoCao();
        }

        private void cbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiBaoCao();
        }

        private void btnHien_Click(object sender, EventArgs e)
        {
            cbThang.SelectedIndex = -1;
            cbNam.SelectedIndex = -1;
        }
    }
}
