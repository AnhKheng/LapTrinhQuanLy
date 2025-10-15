namespace GUI
{
    partial class frm_BaoCaoHoaDon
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
            this.reportHoaDon = new Microsoft.Reporting.WinForms.ReportViewer();
            this.cbThang = new System.Windows.Forms.ComboBox();
            this.cbNam = new System.Windows.Forms.ComboBox();
            this.lbThang = new System.Windows.Forms.Label();
            this.lbNam = new System.Windows.Forms.Label();
            this.btnHien = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // reportHoaDon
            // 
            this.reportHoaDon.Location = new System.Drawing.Point(3, 57);
            this.reportHoaDon.Name = "reportHoaDon";
            this.reportHoaDon.ServerReport.BearerToken = null;
            this.reportHoaDon.Size = new System.Drawing.Size(1344, 686);
            this.reportHoaDon.TabIndex = 1;
            // 
            // cbThang
            // 
            this.cbThang.FormattingEnabled = true;
            this.cbThang.Items.AddRange(new object[] {
            "",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbThang.Location = new System.Drawing.Point(471, 14);
            this.cbThang.Name = "cbThang";
            this.cbThang.Size = new System.Drawing.Size(121, 21);
            this.cbThang.TabIndex = 2;
            this.cbThang.SelectedIndexChanged += new System.EventHandler(this.cbThang_SelectedIndexChanged);
            // 
            // cbNam
            // 
            this.cbNam.FormattingEnabled = true;
            this.cbNam.Items.AddRange(new object[] {
            "",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025"});
            this.cbNam.Location = new System.Drawing.Point(759, 13);
            this.cbNam.Name = "cbNam";
            this.cbNam.Size = new System.Drawing.Size(121, 21);
            this.cbNam.TabIndex = 3;
            this.cbNam.SelectedIndexChanged += new System.EventHandler(this.cbNam_SelectedIndexChanged);
            // 
            // lbThang
            // 
            this.lbThang.AutoSize = true;
            this.lbThang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbThang.Location = new System.Drawing.Point(380, 15);
            this.lbThang.Name = "lbThang";
            this.lbThang.Size = new System.Drawing.Size(74, 16);
            this.lbThang.TabIndex = 4;
            this.lbThang.Text = "Chọn tháng";
            // 
            // lbNam
            // 
            this.lbNam.AutoSize = true;
            this.lbNam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNam.Location = new System.Drawing.Point(686, 14);
            this.lbNam.Name = "lbNam";
            this.lbNam.Size = new System.Drawing.Size(67, 16);
            this.lbNam.TabIndex = 5;
            this.lbNam.Text = "Chọn năm";
            // 
            // btnHien
            // 
            this.btnHien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHien.Location = new System.Drawing.Point(946, 12);
            this.btnHien.Name = "btnHien";
            this.btnHien.Size = new System.Drawing.Size(106, 36);
            this.btnHien.TabIndex = 8;
            this.btnHien.Text = "Hiện tất cả";
            this.btnHien.UseVisualStyleBackColor = true;
            this.btnHien.Click += new System.EventHandler(this.btnHien_Click);
            // 
            // frm_BaoCaoHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1348, 755);
            this.Controls.Add(this.btnHien);
            this.Controls.Add(this.lbNam);
            this.Controls.Add(this.lbThang);
            this.Controls.Add(this.cbNam);
            this.Controls.Add(this.cbThang);
            this.Controls.Add(this.reportHoaDon);
            this.Name = "frm_BaoCaoHoaDon";
            this.Text = "Báo cáo doanh thu";
            this.Load += new System.EventHandler(this.frm_BaoCaoHoaDon_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportHoaDon;
        private System.Windows.Forms.ComboBox cbThang;
        private System.Windows.Forms.ComboBox cbNam;
        private System.Windows.Forms.Label lbThang;
        private System.Windows.Forms.Label lbNam;
        private System.Windows.Forms.Button btnHien;
    }
}