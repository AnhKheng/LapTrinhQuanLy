namespace GUI
{
    partial class frm_HoaDonNhap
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
            this.lbCTHDN = new System.Windows.Forms.Label();
            this.lbHDNhap = new System.Windows.Forms.Label();
            this.dgvCTHDon = new System.Windows.Forms.DataGridView();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.lbTTHD = new System.Windows.Forms.Label();
            this.btnXoa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTHDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // lbCTHDN
            // 
            this.lbCTHDN.AutoSize = true;
            this.lbCTHDN.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCTHDN.Location = new System.Drawing.Point(898, 139);
            this.lbCTHDN.Name = "lbCTHDN";
            this.lbCTHDN.Size = new System.Drawing.Size(203, 31);
            this.lbCTHDN.TabIndex = 115;
            this.lbCTHDN.Text = "Chi tiết hóa đơn";
            // 
            // lbHDNhap
            // 
            this.lbHDNhap.AutoSize = true;
            this.lbHDNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHDNhap.Location = new System.Drawing.Point(171, 139);
            this.lbHDNhap.Name = "lbHDNhap";
            this.lbHDNhap.Size = new System.Drawing.Size(183, 31);
            this.lbHDNhap.TabIndex = 114;
            this.lbHDNhap.Text = "Hóa đơn nhập";
            // 
            // dgvCTHDon
            // 
            this.dgvCTHDon.AllowUserToAddRows = false;
            this.dgvCTHDon.AllowUserToResizeColumns = false;
            this.dgvCTHDon.AllowUserToResizeRows = false;
            this.dgvCTHDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCTHDon.Location = new System.Drawing.Point(745, 234);
            this.dgvCTHDon.Name = "dgvCTHDon";
            this.dgvCTHDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCTHDon.Size = new System.Drawing.Size(535, 434);
            this.dgvCTHDon.TabIndex = 113;
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AllowUserToResizeColumns = false;
            this.dgvHoaDon.AllowUserToResizeRows = false;
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoaDon.Location = new System.Drawing.Point(68, 234);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Size = new System.Drawing.Size(535, 434);
            this.dgvHoaDon.TabIndex = 112;
            // 
            // lbTTHD
            // 
            this.lbTTHD.AutoSize = true;
            this.lbTTHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTTHD.Location = new System.Drawing.Point(557, 9);
            this.lbTTHD.Name = "lbTTHD";
            this.lbTTHD.Size = new System.Drawing.Size(231, 31);
            this.lbTTHD.TabIndex = 111;
            this.lbTTHD.Text = "Thông tin hóa đơn";
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Image = global::GUI.Properties.Resources.delete;
            this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoa.Location = new System.Drawing.Point(619, 136);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(104, 47);
            this.btnXoa.TabIndex = 122;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // frm_HoaDonNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 794);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.lbCTHDN);
            this.Controls.Add(this.lbHDNhap);
            this.Controls.Add(this.dgvCTHDon);
            this.Controls.Add(this.dgvHoaDon);
            this.Controls.Add(this.lbTTHD);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_HoaDonNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_HoaDonNhap";
            this.Load += new System.EventHandler(this.frm_HoaDonNhap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTHDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbCTHDN;
        private System.Windows.Forms.Label lbHDNhap;
        private System.Windows.Forms.DataGridView dgvCTHDon;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.Label lbTTHD;
        private System.Windows.Forms.Button btnXoa;
    }
}