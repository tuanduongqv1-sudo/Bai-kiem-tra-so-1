namespace GUI
{
    partial class frmQuanLyMenu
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
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.pnlNhap = new System.Windows.Forms.Panel();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.grpNhapKho = new System.Windows.Forms.GroupBox();
            this.btnNhapKho = new System.Windows.Forms.Button();
            this.nudNhapThem = new System.Windows.Forms.NumericUpDown();
            this.lblNhapThem = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.nudTonKho = new System.Windows.Forms.NumericUpDown();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.nudDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.cboLoaiDV = new System.Windows.Forms.ComboBox();
            this.lblLoaiDV = new System.Windows.Forms.Label();
            this.txtTenDV = new System.Windows.Forms.TextBox();
            this.lblTenDV = new System.Windows.Forms.Label();
            this.txtMaDV = new System.Windows.Forms.TextBox();
            this.lblMaDV = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.pnlNhap.SuspendLayout();
            this.grpNhapKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNhapThem)).BeginInit();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).BeginInit();
            this.SuspendLayout();
            //
            // dgvMenu
            //
            this.dgvMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMenu.Location = new System.Drawing.Point(0, 0);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.Size = new System.Drawing.Size(650, 580);
            this.dgvMenu.TabIndex = 0;
            this.dgvMenu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMenu_CellFormatting);
            this.dgvMenu.SelectionChanged += new System.EventHandler(this.dgvMenu_SelectionChanged);
            //
            // pnlNhap
            //
            this.pnlNhap.Controls.Add(this.lblGhiChu);
            this.pnlNhap.Controls.Add(this.grpNhapKho);
            this.pnlNhap.Controls.Add(this.btnLamMoi);
            this.pnlNhap.Controls.Add(this.btnXoa);
            this.pnlNhap.Controls.Add(this.btnSua);
            this.pnlNhap.Controls.Add(this.btnThem);
            this.pnlNhap.Controls.Add(this.grpThongTin);
            this.pnlNhap.Controls.Add(this.txtTimKiem);
            this.pnlNhap.Controls.Add(this.lblTimKiem);
            this.pnlNhap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNhap.Location = new System.Drawing.Point(650, 0);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Size = new System.Drawing.Size(340, 580);
            this.pnlNhap.TabIndex = 1;
            //
            // lblTimKiem
            //
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(12, 16);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(73, 20);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            //
            // txtTimKiem
            //
            this.txtTimKiem.Location = new System.Drawing.Point(96, 12);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(232, 27);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            //
            // grpThongTin
            //
            this.grpThongTin.Controls.Add(this.nudTonKho);
            this.grpThongTin.Controls.Add(this.lblTonKho);
            this.grpThongTin.Controls.Add(this.nudDonGia);
            this.grpThongTin.Controls.Add(this.lblDonGia);
            this.grpThongTin.Controls.Add(this.cboLoaiDV);
            this.grpThongTin.Controls.Add(this.lblLoaiDV);
            this.grpThongTin.Controls.Add(this.txtTenDV);
            this.grpThongTin.Controls.Add(this.lblTenDV);
            this.grpThongTin.Controls.Add(this.txtMaDV);
            this.grpThongTin.Controls.Add(this.lblMaDV);
            this.grpThongTin.Location = new System.Drawing.Point(12, 50);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(316, 210);
            this.grpThongTin.TabIndex = 2;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin dịch vụ";
            //
            // lblMaDV
            //
            this.lblMaDV.AutoSize = true;
            this.lblMaDV.Location = new System.Drawing.Point(12, 34);
            this.lblMaDV.Name = "lblMaDV";
            this.lblMaDV.Size = new System.Drawing.Size(53, 20);
            this.lblMaDV.TabIndex = 0;
            this.lblMaDV.Text = "Mã DV:";
            //
            // txtMaDV
            //
            this.txtMaDV.Location = new System.Drawing.Point(100, 30);
            this.txtMaDV.Name = "txtMaDV";
            this.txtMaDV.ReadOnly = true;
            this.txtMaDV.Size = new System.Drawing.Size(204, 27);
            this.txtMaDV.TabIndex = 1;
            this.txtMaDV.TabStop = false;
            //
            // lblTenDV
            //
            this.lblTenDV.AutoSize = true;
            this.lblTenDV.Location = new System.Drawing.Point(12, 68);
            this.lblTenDV.Name = "lblTenDV";
            this.lblTenDV.Size = new System.Drawing.Size(57, 20);
            this.lblTenDV.TabIndex = 2;
            this.lblTenDV.Text = "Tên DV:";
            //
            // txtTenDV
            //
            this.txtTenDV.Location = new System.Drawing.Point(100, 64);
            this.txtTenDV.MaxLength = 100;
            this.txtTenDV.Name = "txtTenDV";
            this.txtTenDV.Size = new System.Drawing.Size(204, 27);
            this.txtTenDV.TabIndex = 3;
            //
            // lblLoaiDV
            //
            this.lblLoaiDV.AutoSize = true;
            this.lblLoaiDV.Location = new System.Drawing.Point(12, 102);
            this.lblLoaiDV.Name = "lblLoaiDV";
            this.lblLoaiDV.Size = new System.Drawing.Size(61, 20);
            this.lblLoaiDV.TabIndex = 4;
            this.lblLoaiDV.Text = "Loại DV:";
            //
            // cboLoaiDV
            //
            this.cboLoaiDV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDV.FormattingEnabled = true;
            this.cboLoaiDV.Location = new System.Drawing.Point(100, 98);
            this.cboLoaiDV.Name = "cboLoaiDV";
            this.cboLoaiDV.Size = new System.Drawing.Size(204, 28);
            this.cboLoaiDV.TabIndex = 5;
            //
            // lblDonGia
            //
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Location = new System.Drawing.Point(12, 136);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(63, 20);
            this.lblDonGia.TabIndex = 6;
            this.lblDonGia.Text = "Đơn giá:";
            //
            // nudDonGia
            //
            this.nudDonGia.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudDonGia.Location = new System.Drawing.Point(100, 132);
            this.nudDonGia.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudDonGia.Name = "nudDonGia";
            this.nudDonGia.Size = new System.Drawing.Size(204, 27);
            this.nudDonGia.TabIndex = 7;
            this.nudDonGia.ThousandsSeparator = true;
            //
            // lblTonKho
            //
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.Location = new System.Drawing.Point(12, 170);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(64, 20);
            this.lblTonKho.TabIndex = 8;
            this.lblTonKho.Text = "Tồn kho:";
            //
            // nudTonKho
            //
            this.nudTonKho.Location = new System.Drawing.Point(100, 166);
            this.nudTonKho.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTonKho.Name = "nudTonKho";
            this.nudTonKho.Size = new System.Drawing.Size(204, 27);
            this.nudTonKho.TabIndex = 9;
            this.nudTonKho.ThousandsSeparator = true;
            //
            // btnThem
            //
            this.btnThem.Location = new System.Drawing.Point(12, 272);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 34);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.Location = new System.Drawing.Point(120, 272);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 34);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.Location = new System.Drawing.Point(228, 272);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 34);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.Location = new System.Drawing.Point(12, 314);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(316, 34);
            this.btnLamMoi.TabIndex = 6;
            this.btnLamMoi.Text = "Làm mới ô nhập (thêm dịch vụ mới)";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // grpNhapKho
            //
            this.grpNhapKho.Controls.Add(this.btnNhapKho);
            this.grpNhapKho.Controls.Add(this.nudNhapThem);
            this.grpNhapKho.Controls.Add(this.lblNhapThem);
            this.grpNhapKho.Location = new System.Drawing.Point(12, 362);
            this.grpNhapKho.Name = "grpNhapKho";
            this.grpNhapKho.Size = new System.Drawing.Size(316, 82);
            this.grpNhapKho.TabIndex = 7;
            this.grpNhapKho.TabStop = false;
            this.grpNhapKho.Text = "Nhập thêm hàng vào kho";
            //
            // lblNhapThem
            //
            this.lblNhapThem.AutoSize = true;
            this.lblNhapThem.Location = new System.Drawing.Point(12, 38);
            this.lblNhapThem.Name = "lblNhapThem";
            this.lblNhapThem.Size = new System.Drawing.Size(70, 20);
            this.lblNhapThem.TabIndex = 0;
            this.lblNhapThem.Text = "Số lượng:";
            //
            // nudNhapThem
            //
            this.nudNhapThem.Location = new System.Drawing.Point(100, 34);
            this.nudNhapThem.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudNhapThem.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNhapThem.Name = "nudNhapThem";
            this.nudNhapThem.Size = new System.Drawing.Size(90, 27);
            this.nudNhapThem.TabIndex = 1;
            this.nudNhapThem.Value = new decimal(new int[] {
            24,
            0,
            0,
            0});
            //
            // btnNhapKho
            //
            this.btnNhapKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnNhapKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapKho.ForeColor = System.Drawing.Color.White;
            this.btnNhapKho.Location = new System.Drawing.Point(200, 31);
            this.btnNhapKho.Name = "btnNhapKho";
            this.btnNhapKho.Size = new System.Drawing.Size(104, 32);
            this.btnNhapKho.TabIndex = 2;
            this.btnNhapKho.Text = "Nhập kho";
            this.btnNhapKho.UseVisualStyleBackColor = false;
            this.btnNhapKho.Click += new System.EventHandler(this.btnNhapKho_Click);
            //
            // lblGhiChu
            //
            this.lblGhiChu.ForeColor = System.Drawing.Color.DimGray;
            this.lblGhiChu.Location = new System.Drawing.Point(12, 456);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(316, 66);
            this.lblGhiChu.TabIndex = 8;
            this.lblGhiChu.Text = "Lưu ý: \"Phụ kiện\" là đồ cho thuê (gậy, găng tay, phấn) nên KHÔNG bị trừ tồn kho khi thanh toán. Dòng tô đỏ: đồ ăn/đồ uống sắp hết hàng.";
            //
            // frmQuanLyMenu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 580);
            this.Controls.Add(this.dgvMenu);
            this.Controls.Add(this.pnlNhap);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "frmQuanLyMenu";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý Menu dịch vụ (frmQuanLyMenu)";
            this.Load += new System.EventHandler(this.frmQuanLyMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.pnlNhap.ResumeLayout(false);
            this.pnlNhap.PerformLayout();
            this.grpNhapKho.ResumeLayout(false);
            this.grpNhapKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNhapThem)).EndInit();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.Panel pnlNhap;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.GroupBox grpNhapKho;
        private System.Windows.Forms.Button btnNhapKho;
        private System.Windows.Forms.NumericUpDown nudNhapThem;
        private System.Windows.Forms.Label lblNhapThem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.NumericUpDown nudTonKho;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.NumericUpDown nudDonGia;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.ComboBox cboLoaiDV;
        private System.Windows.Forms.Label lblLoaiDV;
        private System.Windows.Forms.TextBox txtTenDV;
        private System.Windows.Forms.Label lblTenDV;
        private System.Windows.Forms.TextBox txtMaDV;
        private System.Windows.Forms.Label lblMaDV;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
    }
}
