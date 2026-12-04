namespace GUI
{
    partial class frmThanhToan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblBan = new System.Windows.Forms.Label();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.lblGioKetThuc = new System.Windows.Forms.Label();
            this.lblThoiGianThucTe = new System.Windows.Forms.Label();
            this.lblThoiGianTinh = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colTenDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCapTienGio = new System.Windows.Forms.Label();
            this.lblTienGio = new System.Windows.Forms.Label();
            this.lblCapTienDV = new System.Windows.Forms.Label();
            this.lblTienDV = new System.Windows.Forms.Label();
            this.lblCapTamTinh = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblCapGiamGia = new System.Windows.Forms.Label();
            this.cboKieuGiam = new System.Windows.Forms.ComboBox();
            this.nudGiaTriGiam = new System.Windows.Forms.NumericUpDown();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.lblCapTongTien = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblGhiChu = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaTriGiam)).BeginInit();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblTieuDe.Location = new System.Drawing.Point(12, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(516, 36);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "XÁC NHẬN THANH TOÁN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBan
            //
            this.lblBan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.lblBan.Location = new System.Drawing.Point(16, 50);
            this.lblBan.Name = "lblBan";
            this.lblBan.Size = new System.Drawing.Size(508, 26);
            this.lblBan.TabIndex = 1;
            this.lblBan.Text = "Bàn: -";
            //
            // lblGioBatDau
            //
            this.lblGioBatDau.Location = new System.Drawing.Point(16, 80);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(508, 22);
            this.lblGioBatDau.TabIndex = 2;
            this.lblGioBatDau.Text = "Giờ bắt đầu: -";
            //
            // lblGioKetThuc
            //
            this.lblGioKetThuc.Location = new System.Drawing.Point(16, 104);
            this.lblGioKetThuc.Name = "lblGioKetThuc";
            this.lblGioKetThuc.Size = new System.Drawing.Size(508, 22);
            this.lblGioKetThuc.TabIndex = 3;
            this.lblGioKetThuc.Text = "Giờ kết thúc: -";
            //
            // lblThoiGianThucTe
            //
            this.lblThoiGianThucTe.Location = new System.Drawing.Point(16, 128);
            this.lblThoiGianThucTe.Name = "lblThoiGianThucTe";
            this.lblThoiGianThucTe.Size = new System.Drawing.Size(508, 22);
            this.lblThoiGianThucTe.TabIndex = 4;
            this.lblThoiGianThucTe.Text = "Thời gian chơi thực tế: -";
            //
            // lblThoiGianTinh
            //
            this.lblThoiGianTinh.Location = new System.Drawing.Point(16, 152);
            this.lblThoiGianTinh.Name = "lblThoiGianTinh";
            this.lblThoiGianTinh.Size = new System.Drawing.Size(508, 22);
            this.lblThoiGianTinh.TabIndex = 5;
            this.lblThoiGianTinh.Text = "Thời gian tính tiền: -";
            //
            // dgvChiTiet
            //
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenDV,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien});
            this.dgvChiTiet.Location = new System.Drawing.Point(16, 182);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.Size = new System.Drawing.Size(508, 150);
            this.dgvChiTiet.TabIndex = 6;
            this.dgvChiTiet.TabStop = false;
            //
            // colTenDV
            //
            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.FillWeight = 180F;
            this.colTenDV.HeaderText = "Dịch vụ";
            this.colTenDV.Name = "colTenDV";
            //
            // colSoLuong
            //
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.FillWeight = 50F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            //
            // colDonGia
            //
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.FillWeight = 80F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            //
            // colThanhTien
            //
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.FillWeight = 90F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            //
            // lblCapTienGio
            //
            this.lblCapTienGio.Location = new System.Drawing.Point(16, 344);
            this.lblCapTienGio.Name = "lblCapTienGio";
            this.lblCapTienGio.Size = new System.Drawing.Size(200, 24);
            this.lblCapTienGio.TabIndex = 7;
            this.lblCapTienGio.Text = "Tiền giờ chơi:";
            //
            // lblTienGio
            //
            this.lblTienGio.Location = new System.Drawing.Point(324, 344);
            this.lblTienGio.Name = "lblTienGio";
            this.lblTienGio.Size = new System.Drawing.Size(200, 24);
            this.lblTienGio.TabIndex = 8;
            this.lblTienGio.Text = "0 đ";
            this.lblTienGio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblCapTienDV
            //
            this.lblCapTienDV.Location = new System.Drawing.Point(16, 370);
            this.lblCapTienDV.Name = "lblCapTienDV";
            this.lblCapTienDV.Size = new System.Drawing.Size(200, 24);
            this.lblCapTienDV.TabIndex = 9;
            this.lblCapTienDV.Text = "Tiền dịch vụ:";
            //
            // lblTienDV
            //
            this.lblTienDV.Location = new System.Drawing.Point(324, 370);
            this.lblTienDV.Name = "lblTienDV";
            this.lblTienDV.Size = new System.Drawing.Size(200, 24);
            this.lblTienDV.TabIndex = 10;
            this.lblTienDV.Text = "0 đ";
            this.lblTienDV.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblCapTamTinh
            //
            this.lblCapTamTinh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCapTamTinh.Location = new System.Drawing.Point(16, 396);
            this.lblCapTamTinh.Name = "lblCapTamTinh";
            this.lblCapTamTinh.Size = new System.Drawing.Size(200, 24);
            this.lblCapTamTinh.TabIndex = 11;
            this.lblCapTamTinh.Text = "Tạm tính:";
            //
            // lblTamTinh
            //
            this.lblTamTinh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTamTinh.Location = new System.Drawing.Point(324, 396);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(200, 24);
            this.lblTamTinh.TabIndex = 12;
            this.lblTamTinh.Text = "0 đ";
            this.lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblCapGiamGia
            //
            this.lblCapGiamGia.Location = new System.Drawing.Point(16, 428);
            this.lblCapGiamGia.Name = "lblCapGiamGia";
            this.lblCapGiamGia.Size = new System.Drawing.Size(80, 24);
            this.lblCapGiamGia.TabIndex = 13;
            this.lblCapGiamGia.Text = "Giảm giá:";
            //
            // cboKieuGiam
            //
            this.cboKieuGiam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKieuGiam.FormattingEnabled = true;
            this.cboKieuGiam.Items.AddRange(new object[] {
            "Không giảm",
            "Giảm theo %",
            "Giảm số tiền"});
            this.cboKieuGiam.Location = new System.Drawing.Point(98, 425);
            this.cboKieuGiam.Name = "cboKieuGiam";
            this.cboKieuGiam.Size = new System.Drawing.Size(130, 28);
            this.cboKieuGiam.TabIndex = 14;
            this.cboKieuGiam.SelectedIndexChanged += new System.EventHandler(this.cboKieuGiam_SelectedIndexChanged);
            //
            // nudGiaTriGiam
            //
            this.nudGiaTriGiam.Location = new System.Drawing.Point(236, 426);
            this.nudGiaTriGiam.Name = "nudGiaTriGiam";
            this.nudGiaTriGiam.Size = new System.Drawing.Size(110, 27);
            this.nudGiaTriGiam.TabIndex = 15;
            this.nudGiaTriGiam.ThousandsSeparator = true;
            this.nudGiaTriGiam.ValueChanged += new System.EventHandler(this.nudGiaTriGiam_ValueChanged);
            //
            // lblGiamGia
            //
            this.lblGiamGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblGiamGia.Location = new System.Drawing.Point(354, 428);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Size = new System.Drawing.Size(170, 24);
            this.lblGiamGia.TabIndex = 16;
            this.lblGiamGia.Text = "- 0 đ";
            this.lblGiamGia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlLine
            //
            this.pnlLine.BackColor = System.Drawing.Color.Silver;
            this.pnlLine.Location = new System.Drawing.Point(16, 464);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Size = new System.Drawing.Size(508, 2);
            this.pnlLine.TabIndex = 17;
            //
            // lblCapTongTien
            //
            this.lblCapTongTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCapTongTien.Location = new System.Drawing.Point(16, 474);
            this.lblCapTongTien.Name = "lblCapTongTien";
            this.lblCapTongTien.Size = new System.Drawing.Size(240, 34);
            this.lblCapTongTien.TabIndex = 18;
            this.lblCapTongTien.Text = "KHÁCH CẦN TRẢ:";
            this.lblCapTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTongTien
            //
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblTongTien.Location = new System.Drawing.Point(262, 470);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(262, 40);
            this.lblTongTien.TabIndex = 19;
            this.lblTongTien.Text = "0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnXacNhan
            //
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(234, 548);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(180, 40);
            this.btnXacNhan.TabIndex = 20;
            this.btnXacNhan.Text = "Xác nhận thanh toán";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(424, 548);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 40);
            this.btnHuy.TabIndex = 21;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            //
            // lblGhiChu
            //
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblGhiChu.ForeColor = System.Drawing.Color.DimGray;
            this.lblGhiChu.Location = new System.Drawing.Point(16, 514);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(508, 28);
            this.lblGhiChu.TabIndex = 22;
            this.lblGhiChu.Text = "Giờ kết thúc được chốt theo đồng hồ SQL Server tại thời điểm mở phiếu.";
            //
            // frmThanhToan
            //
            this.AcceptButton = this.btnXacNhan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(540, 602);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.lblCapTongTien);
            this.Controls.Add(this.pnlLine);
            this.Controls.Add(this.lblGiamGia);
            this.Controls.Add(this.nudGiaTriGiam);
            this.Controls.Add(this.cboKieuGiam);
            this.Controls.Add(this.lblCapGiamGia);
            this.Controls.Add(this.lblTamTinh);
            this.Controls.Add(this.lblCapTamTinh);
            this.Controls.Add(this.lblTienDV);
            this.Controls.Add(this.lblCapTienDV);
            this.Controls.Add(this.lblTienGio);
            this.Controls.Add(this.lblCapTienGio);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.lblThoiGianTinh);
            this.Controls.Add(this.lblThoiGianThucTe);
            this.Controls.Add(this.lblGioKetThuc);
            this.Controls.Add(this.lblGioBatDau);
            this.Controls.Add(this.lblBan);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmThanhToan";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán hóa đơn";
            this.Load += new System.EventHandler(this.frmThanhToan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaTriGiam)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblBan;
        private System.Windows.Forms.Label lblGioBatDau;
        private System.Windows.Forms.Label lblGioKetThuc;
        private System.Windows.Forms.Label lblThoiGianThucTe;
        private System.Windows.Forms.Label lblThoiGianTinh;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Label lblCapTienGio;
        private System.Windows.Forms.Label lblTienGio;
        private System.Windows.Forms.Label lblCapTienDV;
        private System.Windows.Forms.Label lblTienDV;
        private System.Windows.Forms.Label lblCapTamTinh;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblCapGiamGia;
        private System.Windows.Forms.ComboBox cboKieuGiam;
        private System.Windows.Forms.NumericUpDown nudGiaTriGiam;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Label lblCapTongTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblGhiChu;
    }
}
