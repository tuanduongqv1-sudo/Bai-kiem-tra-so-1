namespace GUI
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLamMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLyMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.lblDongHo = new System.Windows.Forms.Label();
            this.lblTomTat = new System.Windows.Forms.Label();
            this.lblLegendBaoTri = new System.Windows.Forms.Label();
            this.lblLegendDangChoi = new System.Windows.Forms.Label();
            this.lblLegendTrong = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.grpGoiMon = new System.Windows.Forms.GroupBox();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colTenDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlGoiMonBottom = new System.Windows.Forms.Panel();
            this.lblTongDichVu = new System.Windows.Forms.Label();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnGiamMon = new System.Windows.Forms.Button();
            this.pnlGoiMonTop = new System.Windows.Forms.Panel();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.cboDichVu = new System.Windows.Forms.ComboBox();
            this.lblDichVu = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.btnChuyenBan = new System.Windows.Forms.Button();
            this.cboBanChuyen = new System.Windows.Forms.ComboBox();
            this.lblChuyenDen = new System.Windows.Forms.Label();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnMoBan = new System.Windows.Forms.Button();
            this.lblTamTinhGio = new System.Windows.Forms.Label();
            this.lblThoiGianChoi = new System.Windows.Forms.Label();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblGiaGio = new System.Windows.Forms.Label();
            this.lblLoaiBan = new System.Windows.Forms.Label();
            this.lblTenBan = new System.Windows.Forms.Label();
            this.timerDongHo = new System.Windows.Forms.Timer(this.components);
            this.cmsBan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDatBaoTri = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHetBaoTri = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlLegend.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.grpGoiMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlGoiMonBottom.SuspendLayout();
            this.pnlGoiMonTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.grpThongTin.SuspendLayout();
            this.cmsBan.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuQuanLyMenu,
            this.mnuThongKe});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1280, 28);
            this.menuStrip1.TabIndex = 0;
            //
            // mnuHeThong
            //
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLamMoi,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(85, 24);
            this.mnuHeThong.Text = "&Hệ thống";
            //
            // mnuLamMoi
            //
            this.mnuLamMoi.Name = "mnuLamMoi";
            this.mnuLamMoi.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuLamMoi.Size = new System.Drawing.Size(220, 26);
            this.mnuLamMoi.Text = "Làm mới sơ đồ bàn";
            this.mnuLamMoi.Click += new System.EventHandler(this.mnuLamMoi_Click);
            //
            // mnuThoat
            //
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(220, 26);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            //
            // mnuQuanLyMenu
            //
            this.mnuQuanLyMenu.Name = "mnuQuanLyMenu";
            this.mnuQuanLyMenu.Size = new System.Drawing.Size(170, 24);
            this.mnuQuanLyMenu.Text = "&Quản lý Menu dịch vụ";
            this.mnuQuanLyMenu.Click += new System.EventHandler(this.mnuQuanLyMenu_Click);
            //
            // mnuThongKe
            //
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(170, 24);
            this.mnuThongKe.Text = "&Báo cáo && Thống kê";
            this.mnuThongKe.Click += new System.EventHandler(this.mnuThongKe_Click);
            //
            // pnlLeft
            //
            this.pnlLeft.Controls.Add(this.flpBan);
            this.pnlLeft.Controls.Add(this.pnlLegend);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 28);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(770, 732);
            this.pnlLeft.TabIndex = 1;
            //
            // flpBan
            //
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBan.Location = new System.Drawing.Point(0, 46);
            this.flpBan.Name = "flpBan";
            this.flpBan.Padding = new System.Windows.Forms.Padding(10);
            this.flpBan.Size = new System.Drawing.Size(770, 686);
            this.flpBan.TabIndex = 1;
            //
            // pnlLegend
            //
            this.pnlLegend.BackColor = System.Drawing.Color.White;
            this.pnlLegend.Controls.Add(this.lblDongHo);
            this.pnlLegend.Controls.Add(this.lblTomTat);
            this.pnlLegend.Controls.Add(this.lblLegendBaoTri);
            this.pnlLegend.Controls.Add(this.lblLegendDangChoi);
            this.pnlLegend.Controls.Add(this.lblLegendTrong);
            this.pnlLegend.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLegend.Location = new System.Drawing.Point(0, 0);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(770, 46);
            this.pnlLegend.TabIndex = 0;
            //
            // lblDongHo
            //
            this.lblDongHo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDongHo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblDongHo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblDongHo.Location = new System.Drawing.Point(560, 11);
            this.lblDongHo.Name = "lblDongHo";
            this.lblDongHo.Size = new System.Drawing.Size(200, 24);
            this.lblDongHo.TabIndex = 4;
            this.lblDongHo.Text = "00:00:00";
            this.lblDongHo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTomTat
            //
            this.lblTomTat.AutoSize = true;
            this.lblTomTat.Location = new System.Drawing.Point(370, 14);
            this.lblTomTat.Name = "lblTomTat";
            this.lblTomTat.Size = new System.Drawing.Size(0, 20);
            this.lblTomTat.TabIndex = 3;
            //
            // lblLegendBaoTri
            //
            this.lblLegendBaoTri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblLegendBaoTri.ForeColor = System.Drawing.Color.White;
            this.lblLegendBaoTri.Location = new System.Drawing.Point(250, 10);
            this.lblLegendBaoTri.Name = "lblLegendBaoTri";
            this.lblLegendBaoTri.Size = new System.Drawing.Size(110, 26);
            this.lblLegendBaoTri.TabIndex = 2;
            this.lblLegendBaoTri.Text = "Bảo trì";
            this.lblLegendBaoTri.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLegendDangChoi
            //
            this.lblLegendDangChoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblLegendDangChoi.ForeColor = System.Drawing.Color.White;
            this.lblLegendDangChoi.Location = new System.Drawing.Point(130, 10);
            this.lblLegendDangChoi.Name = "lblLegendDangChoi";
            this.lblLegendDangChoi.Size = new System.Drawing.Size(110, 26);
            this.lblLegendDangChoi.TabIndex = 1;
            this.lblLegendDangChoi.Text = "Đang chơi";
            this.lblLegendDangChoi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLegendTrong
            //
            this.lblLegendTrong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblLegendTrong.ForeColor = System.Drawing.Color.White;
            this.lblLegendTrong.Location = new System.Drawing.Point(10, 10);
            this.lblLegendTrong.Name = "lblLegendTrong";
            this.lblLegendTrong.Size = new System.Drawing.Size(110, 26);
            this.lblLegendTrong.TabIndex = 0;
            this.lblLegendTrong.Text = "Trống";
            this.lblLegendTrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlRight
            //
            this.pnlRight.Controls.Add(this.grpGoiMon);
            this.pnlRight.Controls.Add(this.grpThongTin);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(770, 28);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(6);
            this.pnlRight.Size = new System.Drawing.Size(510, 732);
            this.pnlRight.TabIndex = 2;
            //
            // grpGoiMon
            //
            this.grpGoiMon.Controls.Add(this.dgvChiTiet);
            this.grpGoiMon.Controls.Add(this.pnlGoiMonBottom);
            this.grpGoiMon.Controls.Add(this.pnlGoiMonTop);
            this.grpGoiMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGoiMon.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpGoiMon.Location = new System.Drawing.Point(6, 248);
            this.grpGoiMon.Name = "grpGoiMon";
            this.grpGoiMon.Size = new System.Drawing.Size(498, 478);
            this.grpGoiMon.TabIndex = 1;
            this.grpGoiMon.TabStop = false;
            this.grpGoiMon.Text = "Gọi đồ uống / Thuê phụ kiện";
            //
            // dgvChiTiet
            //
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenDV,
            this.colLoaiDV,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien});
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(3, 104);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.Size = new System.Drawing.Size(492, 321);
            this.dgvChiTiet.TabIndex = 1;
            //
            // colTenDV
            //
            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.FillWeight = 170F;
            this.colTenDV.HeaderText = "Tên dịch vụ";
            this.colTenDV.Name = "colTenDV";
            this.colTenDV.ReadOnly = true;
            //
            // colLoaiDV
            //
            this.colLoaiDV.DataPropertyName = "LoaiDV";
            this.colLoaiDV.FillWeight = 80F;
            this.colLoaiDV.HeaderText = "Loại";
            this.colLoaiDV.Name = "colLoaiDV";
            this.colLoaiDV.ReadOnly = true;
            //
            // colSoLuong
            //
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.FillWeight = 50F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            //
            // colDonGia
            //
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.FillWeight = 80F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            //
            // colThanhTien
            //
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.FillWeight = 90F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            //
            // pnlGoiMonBottom
            //
            this.pnlGoiMonBottom.Controls.Add(this.lblTongDichVu);
            this.pnlGoiMonBottom.Controls.Add(this.btnXoaMon);
            this.pnlGoiMonBottom.Controls.Add(this.btnGiamMon);
            this.pnlGoiMonBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlGoiMonBottom.Location = new System.Drawing.Point(3, 425);
            this.pnlGoiMonBottom.Name = "pnlGoiMonBottom";
            this.pnlGoiMonBottom.Size = new System.Drawing.Size(492, 50);
            this.pnlGoiMonBottom.TabIndex = 2;
            //
            // lblTongDichVu
            //
            this.lblTongDichVu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongDichVu.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.lblTongDichVu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblTongDichVu.Location = new System.Drawing.Point(232, 12);
            this.lblTongDichVu.Name = "lblTongDichVu";
            this.lblTongDichVu.Size = new System.Drawing.Size(254, 26);
            this.lblTongDichVu.TabIndex = 2;
            this.lblTongDichVu.Text = "Tiền dịch vụ: 0 đ";
            this.lblTongDichVu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnXoaMon
            //
            this.btnXoaMon.Location = new System.Drawing.Point(114, 9);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(100, 32);
            this.btnXoaMon.TabIndex = 1;
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.UseVisualStyleBackColor = true;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            //
            // btnGiamMon
            //
            this.btnGiamMon.Location = new System.Drawing.Point(6, 9);
            this.btnGiamMon.Name = "btnGiamMon";
            this.btnGiamMon.Size = new System.Drawing.Size(100, 32);
            this.btnGiamMon.TabIndex = 0;
            this.btnGiamMon.Text = "Giảm SL";
            this.btnGiamMon.UseVisualStyleBackColor = true;
            this.btnGiamMon.Click += new System.EventHandler(this.btnGiamMon_Click);
            //
            // pnlGoiMonTop
            //
            this.pnlGoiMonTop.Controls.Add(this.lblTonKho);
            this.pnlGoiMonTop.Controls.Add(this.btnThemMon);
            this.pnlGoiMonTop.Controls.Add(this.nudSoLuong);
            this.pnlGoiMonTop.Controls.Add(this.lblSoLuong);
            this.pnlGoiMonTop.Controls.Add(this.cboDichVu);
            this.pnlGoiMonTop.Controls.Add(this.lblDichVu);
            this.pnlGoiMonTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGoiMonTop.Location = new System.Drawing.Point(3, 23);
            this.pnlGoiMonTop.Name = "pnlGoiMonTop";
            this.pnlGoiMonTop.Size = new System.Drawing.Size(492, 81);
            this.pnlGoiMonTop.TabIndex = 0;
            //
            // lblTonKho
            //
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.ForeColor = System.Drawing.Color.DimGray;
            this.lblTonKho.Location = new System.Drawing.Point(284, 48);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(0, 23);
            this.lblTonKho.TabIndex = 5;
            //
            // btnThemMon
            //
            this.btnThemMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(85)))), ((int)(((byte)(151)))));
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThemMon.ForeColor = System.Drawing.Color.White;
            this.btnThemMon.Location = new System.Drawing.Point(172, 42);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(104, 32);
            this.btnThemMon.TabIndex = 4;
            this.btnThemMon.Text = "+ Thêm món";
            this.btnThemMon.UseVisualStyleBackColor = false;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            //
            // nudSoLuong
            //
            this.nudSoLuong.Location = new System.Drawing.Point(84, 45);
            this.nudSoLuong.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudSoLuong.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(78, 29);
            this.nudSoLuong.TabIndex = 3;
            this.nudSoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudSoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lblSoLuong
            //
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(6, 48);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(73, 23);
            this.lblSoLuong.TabIndex = 2;
            this.lblSoLuong.Text = "Số lượng:";
            //
            // cboDichVu
            //
            this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDichVu.FormattingEnabled = true;
            this.cboDichVu.Location = new System.Drawing.Point(84, 8);
            this.cboDichVu.Name = "cboDichVu";
            this.cboDichVu.Size = new System.Drawing.Size(402, 29);
            this.cboDichVu.TabIndex = 1;
            this.cboDichVu.SelectedIndexChanged += new System.EventHandler(this.cboDichVu_SelectedIndexChanged);
            //
            // lblDichVu
            //
            this.lblDichVu.AutoSize = true;
            this.lblDichVu.Location = new System.Drawing.Point(6, 11);
            this.lblDichVu.Name = "lblDichVu";
            this.lblDichVu.Size = new System.Drawing.Size(65, 23);
            this.lblDichVu.TabIndex = 0;
            this.lblDichVu.Text = "Dịch vụ:";
            //
            // grpThongTin
            //
            this.grpThongTin.Controls.Add(this.btnChuyenBan);
            this.grpThongTin.Controls.Add(this.cboBanChuyen);
            this.grpThongTin.Controls.Add(this.lblChuyenDen);
            this.grpThongTin.Controls.Add(this.btnThanhToan);
            this.grpThongTin.Controls.Add(this.btnMoBan);
            this.grpThongTin.Controls.Add(this.lblTamTinhGio);
            this.grpThongTin.Controls.Add(this.lblThoiGianChoi);
            this.grpThongTin.Controls.Add(this.lblGioBatDau);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.lblGiaGio);
            this.grpThongTin.Controls.Add(this.lblLoaiBan);
            this.grpThongTin.Controls.Add(this.lblTenBan);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpThongTin.Location = new System.Drawing.Point(6, 6);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(498, 242);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin bàn";
            //
            // btnChuyenBan
            //
            this.btnChuyenBan.Location = new System.Drawing.Point(348, 199);
            this.btnChuyenBan.Name = "btnChuyenBan";
            this.btnChuyenBan.Size = new System.Drawing.Size(140, 32);
            this.btnChuyenBan.TabIndex = 11;
            this.btnChuyenBan.Text = "⇄ Chuyển bàn";
            this.btnChuyenBan.UseVisualStyleBackColor = true;
            this.btnChuyenBan.Click += new System.EventHandler(this.btnChuyenBan_Click);
            //
            // cboBanChuyen
            //
            this.cboBanChuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBanChuyen.FormattingEnabled = true;
            this.cboBanChuyen.Location = new System.Drawing.Point(100, 201);
            this.cboBanChuyen.Name = "cboBanChuyen";
            this.cboBanChuyen.Size = new System.Drawing.Size(240, 29);
            this.cboBanChuyen.TabIndex = 10;
            //
            // lblChuyenDen
            //
            this.lblChuyenDen.AutoSize = true;
            this.lblChuyenDen.Location = new System.Drawing.Point(10, 204);
            this.lblChuyenDen.Name = "lblChuyenDen";
            this.lblChuyenDen.Size = new System.Drawing.Size(91, 23);
            this.lblChuyenDen.TabIndex = 9;
            this.lblChuyenDen.Text = "Chuyển đến:";
            //
            // btnThanhToan
            //
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(125)))), ((int)(((byte)(49)))));
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(328, 80);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(160, 46);
            this.btnThanhToan.TabIndex = 8;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            //
            // btnMoBan
            //
            this.btnMoBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnMoBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoBan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnMoBan.ForeColor = System.Drawing.Color.White;
            this.btnMoBan.Location = new System.Drawing.Point(328, 26);
            this.btnMoBan.Name = "btnMoBan";
            this.btnMoBan.Size = new System.Drawing.Size(160, 46);
            this.btnMoBan.TabIndex = 7;
            this.btnMoBan.Text = "Mở bàn";
            this.btnMoBan.UseVisualStyleBackColor = false;
            this.btnMoBan.Click += new System.EventHandler(this.btnMoBan_Click);
            //
            // lblTamTinhGio
            //
            this.lblTamTinhGio.AutoSize = true;
            this.lblTamTinhGio.Location = new System.Drawing.Point(12, 170);
            this.lblTamTinhGio.Name = "lblTamTinhGio";
            this.lblTamTinhGio.Size = new System.Drawing.Size(150, 23);
            this.lblTamTinhGio.TabIndex = 6;
            this.lblTamTinhGio.Text = "Tạm tính tiền giờ: -";
            //
            // lblThoiGianChoi
            //
            this.lblThoiGianChoi.AutoSize = true;
            this.lblThoiGianChoi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblThoiGianChoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblThoiGianChoi.Location = new System.Drawing.Point(10, 140);
            this.lblThoiGianChoi.Name = "lblThoiGianChoi";
            this.lblThoiGianChoi.Size = new System.Drawing.Size(162, 28);
            this.lblThoiGianChoi.TabIndex = 5;
            this.lblThoiGianChoi.Text = "Đã chơi: --:--:--";
            //
            // lblGioBatDau
            //
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Location = new System.Drawing.Point(12, 116);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(110, 23);
            this.lblGioBatDau.TabIndex = 4;
            this.lblGioBatDau.Text = "Giờ bắt đầu: -";
            //
            // lblTrangThai
            //
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.Location = new System.Drawing.Point(12, 93);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(98, 23);
            this.lblTrangThai.TabIndex = 3;
            this.lblTrangThai.Text = "Trạng thái: -";
            //
            // lblGiaGio
            //
            this.lblGiaGio.AutoSize = true;
            this.lblGiaGio.Location = new System.Drawing.Point(12, 70);
            this.lblGiaGio.Name = "lblGiaGio";
            this.lblGiaGio.Size = new System.Drawing.Size(76, 23);
            this.lblGiaGio.TabIndex = 2;
            this.lblGiaGio.Text = "Giá giờ: -";
            //
            // lblLoaiBan
            //
            this.lblLoaiBan.AutoSize = true;
            this.lblLoaiBan.Location = new System.Drawing.Point(12, 47);
            this.lblLoaiBan.Name = "lblLoaiBan";
            this.lblLoaiBan.Size = new System.Drawing.Size(83, 23);
            this.lblLoaiBan.TabIndex = 1;
            this.lblLoaiBan.Text = "Loại bàn: -";
            //
            // lblTenBan
            //
            this.lblTenBan.AutoSize = true;
            this.lblTenBan.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblTenBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblTenBan.Location = new System.Drawing.Point(10, 16);
            this.lblTenBan.Name = "lblTenBan";
            this.lblTenBan.Size = new System.Drawing.Size(167, 31);
            this.lblTenBan.TabIndex = 0;
            this.lblTenBan.Text = "Chưa chọn bàn";
            //
            // timerDongHo
            //
            this.timerDongHo.Interval = 1000;
            this.timerDongHo.Tick += new System.EventHandler(this.timerDongHo_Tick);
            //
            // cmsBan
            //
            this.cmsBan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDatBaoTri,
            this.mnuHetBaoTri});
            this.cmsBan.Name = "cmsBan";
            this.cmsBan.Size = new System.Drawing.Size(200, 52);
            this.cmsBan.Opening += new System.ComponentModel.CancelEventHandler(this.cmsBan_Opening);
            //
            // mnuDatBaoTri
            //
            this.mnuDatBaoTri.Name = "mnuDatBaoTri";
            this.mnuDatBaoTri.Size = new System.Drawing.Size(199, 24);
            this.mnuDatBaoTri.Text = "Đặt bàn bảo trì";
            this.mnuDatBaoTri.Click += new System.EventHandler(this.mnuDatBaoTri_Click);
            //
            // mnuHetBaoTri
            //
            this.mnuHetBaoTri.Name = "mnuHetBaoTri";
            this.mnuHetBaoTri.Size = new System.Drawing.Size(199, 24);
            this.mnuHetBaoTri.Text = "Kết thúc bảo trì";
            this.mnuHetBaoTri.Click += new System.EventHandler(this.mnuHetBaoTri_Click);
            //
            // frmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billiards Club Management System - Sơ đồ bàn";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLegend.ResumeLayout(false);
            this.pnlLegend.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.grpGoiMon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlGoiMonBottom.ResumeLayout(false);
            this.pnlGoiMonTop.ResumeLayout(false);
            this.pnlGoiMonTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.cmsBan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuLamMoi;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLyMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.FlowLayoutPanel flpBan;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Label lblDongHo;
        private System.Windows.Forms.Label lblTomTat;
        private System.Windows.Forms.Label lblLegendBaoTri;
        private System.Windows.Forms.Label lblLegendDangChoi;
        private System.Windows.Forms.Label lblLegendTrong;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.GroupBox grpGoiMon;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Panel pnlGoiMonBottom;
        private System.Windows.Forms.Label lblTongDichVu;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnGiamMon;
        private System.Windows.Forms.Panel pnlGoiMonTop;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.ComboBox cboDichVu;
        private System.Windows.Forms.Label lblDichVu;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Button btnChuyenBan;
        private System.Windows.Forms.ComboBox cboBanChuyen;
        private System.Windows.Forms.Label lblChuyenDen;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnMoBan;
        private System.Windows.Forms.Label lblTamTinhGio;
        private System.Windows.Forms.Label lblThoiGianChoi;
        private System.Windows.Forms.Label lblGioBatDau;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblGiaGio;
        private System.Windows.Forms.Label lblLoaiBan;
        private System.Windows.Forms.Label lblTenBan;
        private System.Windows.Forms.Timer timerDongHo;
        private System.Windows.Forms.ContextMenuStrip cmsBan;
        private System.Windows.Forms.ToolStripMenuItem mnuDatBaoTri;
        private System.Windows.Forms.ToolStripMenuItem mnuHetBaoTri;
    }
}
