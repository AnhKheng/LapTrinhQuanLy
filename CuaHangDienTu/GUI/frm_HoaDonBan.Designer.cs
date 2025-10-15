namespace GUI
{
    partial class frm_HoaDonBan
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
            this.lbTTHD = new System.Windows.Forms.Label();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.dgvCTHDon = new System.Windows.Forms.DataGridView();
            this.lbHoaDon = new System.Windows.Forms.Label();
            this.lbCTHD = new System.Windows.Forms.Label();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnBaoCao = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTHDon)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTTHD
            // 
            this.lbTTHD.AutoSize = true;
            this.lbTTHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTTHD.Location = new System.Drawing.Point(557, 9);
            this.lbTTHD.Name = "lbTTHD";
            this.lbTTHD.Size = new System.Drawing.Size(231, 31);
            this.lbTTHD.TabIndex = 105;
            this.lbTTHD.Text = "Thông tin hóa đơn";
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AllowUserToResizeColumns = false;
            this.dgvHoaDon.AllowUserToResizeRows = false;
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoaDon.Location = new System.Drawing.Point(56, 156);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Size = new System.Drawing.Size(535, 434);
            this.dgvHoaDon.TabIndex = 106;
            // 
            // dgvCTHDon
            // 
            this.dgvCTHDon.AllowUserToAddRows = false;
            this.dgvCTHDon.AllowUserToResizeColumns = false;
            this.dgvCTHDon.AllowUserToResizeRows = false;
            this.dgvCTHDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCTHDon.Location = new System.Drawing.Point(733, 156);
            this.dgvCTHDon.Name = "dgvCTHDon";
            this.dgvCTHDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCTHDon.Size = new System.Drawing.Size(535, 434);
            this.dgvCTHDon.TabIndex = 107;
            // 
            // lbHoaDon
            // 
            this.lbHoaDon.AutoSize = true;
            this.lbHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHoaDon.Location = new System.Drawing.Point(158, 87);
            this.lbHoaDon.Name = "lbHoaDon";
            this.lbHoaDon.Size = new System.Drawing.Size(168, 31);
            this.lbHoaDon.TabIndex = 108;
            this.lbHoaDon.Text = "Hóa đơn bán";
            // 
            // lbCTHD
            // 
            this.lbCTHD.AutoSize = true;
            this.lbCTHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCTHD.Location = new System.Drawing.Point(885, 100);
            this.lbCTHD.Name = "lbCTHD";
            this.lbCTHD.Size = new System.Drawing.Size(203, 31);
            this.lbCTHD.TabIndex = 109;
            this.lbCTHD.Text = "Chi tiết hóa đơn";
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Image = global::GUI.Properties.Resources.delete;
            this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoa.Location = new System.Drawing.Point(548, 71);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(104, 47);
            this.btnXoa.TabIndex = 123;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCao.Image = global::GUI.Properties.Resources.report;
            this.btnBaoCao.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBaoCao.Location = new System.Drawing.Point(688, 71);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(141, 47);
            this.btnBaoCao.TabIndex = 111;
            this.btnBaoCao.Text = "Xuất báo cáo";
            this.btnBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBaoCao.UseVisualStyleBackColor = true;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // frm_HoaDonBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 794);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnBaoCao);
            this.Controls.Add(this.lbCTHD);
            this.Controls.Add(this.lbHoaDon);
            this.Controls.Add(this.dgvCTHDon);
            this.Controls.Add(this.dgvHoaDon);
            this.Controls.Add(this.lbTTHD);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_HoaDonBan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_HoaDonBan";
            this.Load += new System.EventHandler(this.frm_HoaDonBan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTHDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTTHD;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.DataGridView dgvCTHDon;
        private System.Windows.Forms.Label lbHoaDon;
        private System.Windows.Forms.Label lbCTHD;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnXoa;
    }
}