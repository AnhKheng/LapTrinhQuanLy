namespace GUI
{
    partial class frm_BaoCaoNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.reportNhanVien = new Microsoft.Reporting.WinForms.ReportViewer();
            this.cbGioiTinh = new System.Windows.Forms.ComboBox();
            this.lbGioiTinh = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // reportNhanVien
            // 
            this.reportNhanVien.Location = new System.Drawing.Point(0, 42);
            this.reportNhanVien.Name = "reportNhanVien";
            this.reportNhanVien.ServerReport.BearerToken = null;
            this.reportNhanVien.Size = new System.Drawing.Size(1344, 701);
            this.reportNhanVien.TabIndex = 0;
            // 
            // cbGioiTinh
            // 
            this.cbGioiTinh.FormattingEnabled = true;
            this.cbGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
            this.cbGioiTinh.Location = new System.Drawing.Point(555, 12);
            this.cbGioiTinh.Name = "cbGioiTinh";
            this.cbGioiTinh.Size = new System.Drawing.Size(121, 21);
            this.cbGioiTinh.TabIndex = 1;
            this.cbGioiTinh.SelectedIndexChanged += new System.EventHandler(this.cbcGioiTinh_SelectedIndexChanged);
            // 
            // lbGioiTinh
            // 
            this.lbGioiTinh.AutoSize = true;
            this.lbGioiTinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGioiTinh.Location = new System.Drawing.Point(431, 13);
            this.lbGioiTinh.Name = "lbGioiTinh";
            this.lbGioiTinh.Size = new System.Drawing.Size(106, 16);
            this.lbGioiTinh.TabIndex = 2;
            this.lbGioiTinh.Text = "Lọc theo giới tính";
            // 
            // frm_BaoCaoNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1348, 755);
            this.Controls.Add(this.lbGioiTinh);
            this.Controls.Add(this.cbGioiTinh);
            this.Controls.Add(this.reportNhanVien);
            this.Name = "frm_BaoCaoNhanVien";
            this.Text = "Báo cáo danh sách nhân viên";
            this.Load += new System.EventHandler(this.frm_BaoCao_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportNhanVien;
        private System.Windows.Forms.ComboBox cbGioiTinh;
        private System.Windows.Forms.Label lbGioiTinh;
    }
}