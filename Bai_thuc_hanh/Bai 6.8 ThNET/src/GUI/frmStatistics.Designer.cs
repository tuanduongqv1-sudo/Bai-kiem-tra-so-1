namespace GUI
{
    partial class frmStatistics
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
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.cboNhanh = new System.Windows.Forms.ComboBox();
            this.lblNhanh = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblTu = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabDoanhThu = new System.Windows.Forms.TabPage();
            this.tlpDoanhThu = new System.Windows.Forms.TableLayoutPanel();
            this.flpKPI = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpiTen1 = new System.Windows.Forms.Label();
            this.lblKpiGiaTri1 = new System.Windows.Forms.Label();
            this.lblKpiPhu1 = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpiTen2 = new System.Windows.Forms.Label();
            this.lblKpiGiaTri2 = new System.Windows.Forms.Label();
            this.lblKpiPhu2 = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpiTen3 = new System.Windows.Forms.Label();
            this.lblKpiGiaTri3 = new System.Windows.Forms.Label();
            this.lblKpiPhu3 = new System.Windows.Forms.Label();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpiTen4 = new System.Windows.Forms.Label();
            this.lblKpiGiaTri4 = new System.Windows.Forms.Label();
            this.lblKpiPhu4 = new System.Windows.Forms.Label();
            this.chartDoanhThuNgay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartLoaiBan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvDoanhThuNgay = new System.Windows.Forms.DataGridView();
            this.tabHieuSuat = new System.Windows.Forms.TabPage();
            this.tlpHieuSuat = new System.Windows.Forms.TableLayoutPanel();
            this.dgvHieuSuatBan = new System.Windows.Forms.DataGridView();
            this.chartKhungGio = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblNhanXet = new System.Windows.Forms.Label();
            this.tabTonKho = new System.Windows.Forms.TabPage();
            this.tlpTonKho = new System.Windows.Forms.TableLayoutPanel();
            this.chartTopDV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvTopDV = new System.Windows.Forms.DataGridView();
            this.pnlCanhBaoHeader = new System.Windows.Forms.Panel();
            this.btnXuatCSV = new System.Windows.Forms.Button();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.pnlFilter.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabDoanhThu.SuspendLayout();
            this.tlpDoanhThu.SuspendLayout();
            this.flpKPI.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoaiBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNgay)).BeginInit();
            this.tabHieuSuat.SuspendLayout();
            this.tlpHieuSuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).BeginInit();
            this.tabTonKho.SuspendLayout();
            this.tlpTonKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopDV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDV)).BeginInit();
            this.pnlCanhBaoHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnThongKe);
            this.pnlFilter.Controls.Add(this.cboNhanh);
            this.pnlFilter.Controls.Add(this.lblNhanh);
            this.pnlFilter.Controls.Add(this.dtpDen);
            this.pnlFilter.Controls.Add(this.lblDen);
            this.pnlFilter.Controls.Add(this.dtpTu);
            this.pnlFilter.Controls.Add(this.lblTu);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1280, 54);
            this.pnlFilter.TabIndex = 0;
            //
            // lblTu
            //
            this.lblTu.AutoSize = true;
            this.lblTu.Location = new System.Drawing.Point(12, 17);
            this.lblTu.Name = "lblTu";
            this.lblTu.Size = new System.Drawing.Size(64, 20);
            this.lblTu.TabIndex = 0;
            this.lblTu.Text = "Từ ngày:";
            //
            // dtpTu
            //
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(82, 13);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Size = new System.Drawing.Size(130, 27);
            this.dtpTu.TabIndex = 1;
            //
            // lblDen
            //
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(228, 17);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(72, 20);
            this.lblDen.TabIndex = 2;
            this.lblDen.Text = "Đến ngày:";
            //
            // dtpDen
            //
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(306, 13);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Size = new System.Drawing.Size(130, 27);
            this.dtpDen.TabIndex = 3;
            //
            // lblNhanh
            //
            this.lblNhanh.AutoSize = true;
            this.lblNhanh.Location = new System.Drawing.Point(452, 17);
            this.lblNhanh.Name = "lblNhanh";
            this.lblNhanh.Size = new System.Drawing.Size(70, 20);
            this.lblNhanh.TabIndex = 4;
            this.lblNhanh.Text = "Chọn nhanh:";
            //
            // cboNhanh
            //
            this.cboNhanh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanh.FormattingEnabled = true;
            this.cboNhanh.Items.AddRange(new object[] {
            "Tùy chọn",
            "Hôm nay",
            "7 ngày qua",
            "30 ngày qua",
            "Tháng này",
            "Tháng trước"});
            this.cboNhanh.Location = new System.Drawing.Point(546, 13);
            this.cboNhanh.Name = "cboNhanh";
            this.cboNhanh.Size = new System.Drawing.Size(150, 28);
            this.cboNhanh.TabIndex = 5;
            this.cboNhanh.SelectedIndexChanged += new System.EventHandler(this.cboNhanh_SelectedIndexChanged);
            //
            // btnThongKe
            //
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(85)))), ((int)(((byte)(151)))));
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(712, 10);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(130, 34);
            this.btnThongKe.TabIndex = 6;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabDoanhThu);
            this.tabMain.Controls.Add(this.tabHieuSuat);
            this.tabMain.Controls.Add(this.tabTonKho);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 54);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1280, 726);
            this.tabMain.TabIndex = 1;
            //
            // tabDoanhThu
            //
            this.tabDoanhThu.Controls.Add(this.tlpDoanhThu);
            this.tabDoanhThu.Location = new System.Drawing.Point(4, 29);
            this.tabDoanhThu.Name = "tabDoanhThu";
            this.tabDoanhThu.Padding = new System.Windows.Forms.Padding(3);
            this.tabDoanhThu.Size = new System.Drawing.Size(1272, 693);
            this.tabDoanhThu.TabIndex = 0;
            this.tabDoanhThu.Text = "Cơ cấu doanh thu";
            this.tabDoanhThu.UseVisualStyleBackColor = true;
            //
            // tlpDoanhThu
            //
            this.tlpDoanhThu.ColumnCount = 2;
            this.tlpDoanhThu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpDoanhThu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpDoanhThu.Controls.Add(this.flpKPI, 0, 0);
            this.tlpDoanhThu.Controls.Add(this.chartDoanhThuNgay, 0, 1);
            this.tlpDoanhThu.Controls.Add(this.chartLoaiBan, 1, 1);
            this.tlpDoanhThu.Controls.Add(this.dgvDoanhThuNgay, 0, 2);
            this.tlpDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDoanhThu.Location = new System.Drawing.Point(3, 3);
            this.tlpDoanhThu.Name = "tlpDoanhThu";
            this.tlpDoanhThu.RowCount = 3;
            this.tlpDoanhThu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpDoanhThu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpDoanhThu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpDoanhThu.Size = new System.Drawing.Size(1266, 687);
            this.tlpDoanhThu.TabIndex = 0;
            this.tlpDoanhThu.SetColumnSpan(this.flpKPI, 2);
            this.tlpDoanhThu.SetColumnSpan(this.dgvDoanhThuNgay, 2);
            //
            // flpKPI
            //
            this.flpKPI.Controls.Add(this.pnlKpi1);
            this.flpKPI.Controls.Add(this.pnlKpi2);
            this.flpKPI.Controls.Add(this.pnlKpi3);
            this.flpKPI.Controls.Add(this.pnlKpi4);
            this.flpKPI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpKPI.Location = new System.Drawing.Point(3, 3);
            this.flpKPI.Name = "flpKPI";
            this.flpKPI.Size = new System.Drawing.Size(1260, 106);
            this.flpKPI.TabIndex = 0;
            // 
            // pnlKpi1
            // 
            this.pnlKpi1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi1.Controls.Add(this.lblKpiPhu1);
            this.pnlKpi1.Controls.Add(this.lblKpiGiaTri1);
            this.pnlKpi1.Controls.Add(this.lblKpiTen1);
            this.pnlKpi1.Margin = new System.Windows.Forms.Padding(6);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(290, 92);
            this.pnlKpi1.TabIndex = 0;
            // 
            // lblKpiTen1
            // 
            this.lblKpiTen1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTen1.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTen1.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTen1.Name = "lblKpiTen1";
            this.lblKpiTen1.Size = new System.Drawing.Size(270, 20);
            this.lblKpiTen1.TabIndex = 0;
            this.lblKpiTen1.Text = "TỔNG DOANH THU";
            // 
            // lblKpiGiaTri1
            // 
            this.lblKpiGiaTri1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblKpiGiaTri1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblKpiGiaTri1.Location = new System.Drawing.Point(8, 26);
            this.lblKpiGiaTri1.Name = "lblKpiGiaTri1";
            this.lblKpiGiaTri1.Size = new System.Drawing.Size(274, 38);
            this.lblKpiGiaTri1.TabIndex = 1;
            this.lblKpiGiaTri1.Text = "0";
            // 
            // lblKpiPhu1
            // 
            this.lblKpiPhu1.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiPhu1.Location = new System.Drawing.Point(10, 64);
            this.lblKpiPhu1.Name = "lblKpiPhu1";
            this.lblKpiPhu1.Size = new System.Drawing.Size(270, 20);
            this.lblKpiPhu1.TabIndex = 2;
            this.lblKpiPhu1.Text = "-";
            // 
            // pnlKpi2
            // 
            this.pnlKpi2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi2.Controls.Add(this.lblKpiPhu2);
            this.pnlKpi2.Controls.Add(this.lblKpiGiaTri2);
            this.pnlKpi2.Controls.Add(this.lblKpiTen2);
            this.pnlKpi2.Margin = new System.Windows.Forms.Padding(6);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(290, 92);
            this.pnlKpi2.TabIndex = 1;
            // 
            // lblKpiTen2
            // 
            this.lblKpiTen2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTen2.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTen2.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTen2.Name = "lblKpiTen2";
            this.lblKpiTen2.Size = new System.Drawing.Size(270, 20);
            this.lblKpiTen2.TabIndex = 0;
            this.lblKpiTen2.Text = "TỔNG TIỀN GIỜ CHƠI";
            // 
            // lblKpiGiaTri2
            // 
            this.lblKpiGiaTri2.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblKpiGiaTri2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblKpiGiaTri2.Location = new System.Drawing.Point(8, 26);
            this.lblKpiGiaTri2.Name = "lblKpiGiaTri2";
            this.lblKpiGiaTri2.Size = new System.Drawing.Size(274, 38);
            this.lblKpiGiaTri2.TabIndex = 1;
            this.lblKpiGiaTri2.Text = "0";
            // 
            // lblKpiPhu2
            // 
            this.lblKpiPhu2.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiPhu2.Location = new System.Drawing.Point(10, 64);
            this.lblKpiPhu2.Name = "lblKpiPhu2";
            this.lblKpiPhu2.Size = new System.Drawing.Size(270, 20);
            this.lblKpiPhu2.TabIndex = 2;
            this.lblKpiPhu2.Text = "-";
            // 
            // pnlKpi3
            // 
            this.pnlKpi3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi3.Controls.Add(this.lblKpiPhu3);
            this.pnlKpi3.Controls.Add(this.lblKpiGiaTri3);
            this.pnlKpi3.Controls.Add(this.lblKpiTen3);
            this.pnlKpi3.Margin = new System.Windows.Forms.Padding(6);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(290, 92);
            this.pnlKpi3.TabIndex = 2;
            // 
            // lblKpiTen3
            // 
            this.lblKpiTen3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTen3.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTen3.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTen3.Name = "lblKpiTen3";
            this.lblKpiTen3.Size = new System.Drawing.Size(270, 20);
            this.lblKpiTen3.TabIndex = 0;
            this.lblKpiTen3.Text = "TỔNG TIỀN DỊCH VỤ";
            // 
            // lblKpiGiaTri3
            // 
            this.lblKpiGiaTri3.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblKpiGiaTri3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(125)))), ((int)(((byte)(49)))));
            this.lblKpiGiaTri3.Location = new System.Drawing.Point(8, 26);
            this.lblKpiGiaTri3.Name = "lblKpiGiaTri3";
            this.lblKpiGiaTri3.Size = new System.Drawing.Size(274, 38);
            this.lblKpiGiaTri3.TabIndex = 1;
            this.lblKpiGiaTri3.Text = "0";
            // 
            // lblKpiPhu3
            // 
            this.lblKpiPhu3.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiPhu3.Location = new System.Drawing.Point(10, 64);
            this.lblKpiPhu3.Name = "lblKpiPhu3";
            this.lblKpiPhu3.Size = new System.Drawing.Size(270, 20);
            this.lblKpiPhu3.TabIndex = 2;
            this.lblKpiPhu3.Text = "-";
            // 
            // pnlKpi4
            // 
            this.pnlKpi4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(229)))), ((int)(((byte)(245)))));
            this.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi4.Controls.Add(this.lblKpiPhu4);
            this.pnlKpi4.Controls.Add(this.lblKpiGiaTri4);
            this.pnlKpi4.Controls.Add(this.lblKpiTen4);
            this.pnlKpi4.Margin = new System.Windows.Forms.Padding(6);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(290, 92);
            this.pnlKpi4.TabIndex = 3;
            // 
            // lblKpiTen4
            // 
            this.lblKpiTen4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTen4.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTen4.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTen4.Name = "lblKpiTen4";
            this.lblKpiTen4.Size = new System.Drawing.Size(270, 20);
            this.lblKpiTen4.TabIndex = 0;
            this.lblKpiTen4.Text = "SỐ LƯỢT KHÁCH (HÓA ĐƠN)";
            // 
            // lblKpiGiaTri4
            // 
            this.lblKpiGiaTri4.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblKpiGiaTri4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.lblKpiGiaTri4.Location = new System.Drawing.Point(8, 26);
            this.lblKpiGiaTri4.Name = "lblKpiGiaTri4";
            this.lblKpiGiaTri4.Size = new System.Drawing.Size(274, 38);
            this.lblKpiGiaTri4.TabIndex = 1;
            this.lblKpiGiaTri4.Text = "0";
            // 
            // lblKpiPhu4
            // 
            this.lblKpiPhu4.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiPhu4.Location = new System.Drawing.Point(10, 64);
            this.lblKpiPhu4.Name = "lblKpiPhu4";
            this.lblKpiPhu4.Size = new System.Drawing.Size(270, 20);
            this.lblKpiPhu4.TabIndex = 2;
            this.lblKpiPhu4.Text = "-";
            //
            // chartDoanhThuNgay
            //
            this.chartDoanhThuNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartDoanhThuNgay.Location = new System.Drawing.Point(3, 115);
            this.chartDoanhThuNgay.Name = "chartDoanhThuNgay";
            this.chartDoanhThuNgay.Size = new System.Drawing.Size(778, 322);
            this.chartDoanhThuNgay.TabIndex = 1;
            //
            // chartLoaiBan
            //
            this.chartLoaiBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLoaiBan.Location = new System.Drawing.Point(787, 115);
            this.chartLoaiBan.Name = "chartLoaiBan";
            this.chartLoaiBan.Size = new System.Drawing.Size(476, 322);
            this.chartLoaiBan.TabIndex = 2;
            //
            // dgvDoanhThuNgay
            //
            this.dgvDoanhThuNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThuNgay.Location = new System.Drawing.Point(3, 443);
            this.dgvDoanhThuNgay.Name = "dgvDoanhThuNgay";
            this.dgvDoanhThuNgay.Size = new System.Drawing.Size(1260, 241);
            this.dgvDoanhThuNgay.TabIndex = 3;
            //
            // tabHieuSuat
            //
            this.tabHieuSuat.Controls.Add(this.tlpHieuSuat);
            this.tabHieuSuat.Location = new System.Drawing.Point(4, 29);
            this.tabHieuSuat.Name = "tabHieuSuat";
            this.tabHieuSuat.Padding = new System.Windows.Forms.Padding(3);
            this.tabHieuSuat.Size = new System.Drawing.Size(1272, 693);
            this.tabHieuSuat.TabIndex = 1;
            this.tabHieuSuat.Text = "Hiệu suất bàn & Khung giờ vàng";
            this.tabHieuSuat.UseVisualStyleBackColor = true;
            //
            // tlpHieuSuat
            //
            this.tlpHieuSuat.ColumnCount = 2;
            this.tlpHieuSuat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpHieuSuat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpHieuSuat.Controls.Add(this.dgvHieuSuatBan, 0, 0);
            this.tlpHieuSuat.Controls.Add(this.chartKhungGio, 1, 0);
            this.tlpHieuSuat.Controls.Add(this.lblNhanXet, 0, 1);
            this.tlpHieuSuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHieuSuat.Location = new System.Drawing.Point(3, 3);
            this.tlpHieuSuat.Name = "tlpHieuSuat";
            this.tlpHieuSuat.RowCount = 2;
            this.tlpHieuSuat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHieuSuat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpHieuSuat.Size = new System.Drawing.Size(1266, 687);
            this.tlpHieuSuat.TabIndex = 0;
            this.tlpHieuSuat.SetColumnSpan(this.lblNhanXet, 2);
            //
            // dgvHieuSuatBan
            //
            this.dgvHieuSuatBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHieuSuatBan.Location = new System.Drawing.Point(3, 3);
            this.dgvHieuSuatBan.Name = "dgvHieuSuatBan";
            this.dgvHieuSuatBan.Size = new System.Drawing.Size(753, 617);
            this.dgvHieuSuatBan.TabIndex = 0;
            //
            // chartKhungGio
            //
            this.chartKhungGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartKhungGio.Location = new System.Drawing.Point(762, 3);
            this.chartKhungGio.Name = "chartKhungGio";
            this.chartKhungGio.Size = new System.Drawing.Size(501, 617);
            this.chartKhungGio.TabIndex = 1;
            //
            // lblNhanXet
            //
            this.lblNhanXet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.lblNhanXet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNhanXet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic);
            this.lblNhanXet.Location = new System.Drawing.Point(3, 623);
            this.lblNhanXet.Name = "lblNhanXet";
            this.lblNhanXet.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblNhanXet.Size = new System.Drawing.Size(1260, 64);
            this.lblNhanXet.TabIndex = 2;
            this.lblNhanXet.Text = "-";
            this.lblNhanXet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tabTonKho
            //
            this.tabTonKho.Controls.Add(this.tlpTonKho);
            this.tabTonKho.Location = new System.Drawing.Point(4, 29);
            this.tabTonKho.Name = "tabTonKho";
            this.tabTonKho.Padding = new System.Windows.Forms.Padding(3);
            this.tabTonKho.Size = new System.Drawing.Size(1272, 693);
            this.tabTonKho.TabIndex = 2;
            this.tabTonKho.Text = "Top dịch vụ & Cảnh báo tồn kho";
            this.tabTonKho.UseVisualStyleBackColor = true;
            //
            // tlpTonKho
            //
            this.tlpTonKho.ColumnCount = 2;
            this.tlpTonKho.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTonKho.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTonKho.Controls.Add(this.chartTopDV, 0, 0);
            this.tlpTonKho.Controls.Add(this.dgvTopDV, 1, 0);
            this.tlpTonKho.Controls.Add(this.pnlCanhBaoHeader, 0, 1);
            this.tlpTonKho.Controls.Add(this.dgvTonKho, 0, 2);
            this.tlpTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTonKho.Location = new System.Drawing.Point(3, 3);
            this.tlpTonKho.Name = "tlpTonKho";
            this.tlpTonKho.RowCount = 3;
            this.tlpTonKho.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTonKho.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpTonKho.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTonKho.Size = new System.Drawing.Size(1266, 687);
            this.tlpTonKho.TabIndex = 0;
            this.tlpTonKho.SetColumnSpan(this.pnlCanhBaoHeader, 2);
            this.tlpTonKho.SetColumnSpan(this.dgvTonKho, 2);
            //
            // chartTopDV
            //
            this.chartTopDV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTopDV.Location = new System.Drawing.Point(3, 3);
            this.chartTopDV.Name = "chartTopDV";
            this.chartTopDV.Size = new System.Drawing.Size(627, 313);
            this.chartTopDV.TabIndex = 0;
            //
            // dgvTopDV
            //
            this.dgvTopDV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopDV.Location = new System.Drawing.Point(636, 3);
            this.dgvTopDV.Name = "dgvTopDV";
            this.dgvTopDV.Size = new System.Drawing.Size(627, 313);
            this.dgvTopDV.TabIndex = 1;
            //
            // pnlCanhBaoHeader
            //
            this.pnlCanhBaoHeader.Controls.Add(this.btnXuatCSV);
            this.pnlCanhBaoHeader.Controls.Add(this.lblCanhBao);
            this.pnlCanhBaoHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCanhBaoHeader.Location = new System.Drawing.Point(3, 322);
            this.pnlCanhBaoHeader.Name = "pnlCanhBaoHeader";
            this.pnlCanhBaoHeader.Size = new System.Drawing.Size(1260, 42);
            this.pnlCanhBaoHeader.TabIndex = 2;
            //
            // btnXuatCSV
            //
            this.btnXuatCSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXuatCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatCSV.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXuatCSV.ForeColor = System.Drawing.Color.White;
            this.btnXuatCSV.Location = new System.Drawing.Point(1010, 5);
            this.btnXuatCSV.Name = "btnXuatCSV";
            this.btnXuatCSV.Size = new System.Drawing.Size(246, 34);
            this.btnXuatCSV.TabIndex = 1;
            this.btnXuatCSV.Text = "Xuất báo cáo nhập hàng (CSV)";
            this.btnXuatCSV.UseVisualStyleBackColor = false;
            this.btnXuatCSV.Click += new System.EventHandler(this.btnXuatCSV_Click);
            //
            // lblCanhBao
            //
            this.lblCanhBao.AutoSize = true;
            this.lblCanhBao.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.lblCanhBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblCanhBao.Location = new System.Drawing.Point(4, 10);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Size = new System.Drawing.Size(400, 25);
            this.lblCanhBao.TabIndex = 0;
            this.lblCanhBao.Text = "DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC";
            //
            // dgvTonKho
            //
            this.dgvTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTonKho.Location = new System.Drawing.Point(3, 370);
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.Size = new System.Drawing.Size(1260, 314);
            this.dgvTonKho.TabIndex = 3;
            this.dgvTonKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTonKho_CellFormatting);
            //
            // frmStatistics
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "frmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billiards Club Management System - Báo cáo & Thống kê (frmStatistics)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmStatistics_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabDoanhThu.ResumeLayout(false);
            this.tlpDoanhThu.ResumeLayout(false);
            this.flpKPI.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoaiBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNgay)).EndInit();
            this.tabHieuSuat.ResumeLayout(false);
            this.tlpHieuSuat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).EndInit();
            this.tabTonKho.ResumeLayout(false);
            this.tlpTonKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartTopDV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDV)).EndInit();
            this.pnlCanhBaoHeader.ResumeLayout(false);
            this.pnlCanhBaoHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.ComboBox cboNhanh;
        private System.Windows.Forms.Label lblNhanh;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabDoanhThu;
        private System.Windows.Forms.TableLayoutPanel tlpDoanhThu;
        private System.Windows.Forms.FlowLayoutPanel flpKPI;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpiTen1;
        private System.Windows.Forms.Label lblKpiGiaTri1;
        private System.Windows.Forms.Label lblKpiPhu1;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpiTen2;
        private System.Windows.Forms.Label lblKpiGiaTri2;
        private System.Windows.Forms.Label lblKpiPhu2;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpiTen3;
        private System.Windows.Forms.Label lblKpiGiaTri3;
        private System.Windows.Forms.Label lblKpiPhu3;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpiTen4;
        private System.Windows.Forms.Label lblKpiGiaTri4;
        private System.Windows.Forms.Label lblKpiPhu4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThuNgay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLoaiBan;
        private System.Windows.Forms.DataGridView dgvDoanhThuNgay;
        private System.Windows.Forms.TabPage tabHieuSuat;
        private System.Windows.Forms.TableLayoutPanel tlpHieuSuat;
        private System.Windows.Forms.DataGridView dgvHieuSuatBan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKhungGio;
        private System.Windows.Forms.Label lblNhanXet;
        private System.Windows.Forms.TabPage tabTonKho;
        private System.Windows.Forms.TableLayoutPanel tlpTonKho;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopDV;
        private System.Windows.Forms.DataGridView dgvTopDV;
        private System.Windows.Forms.Panel pnlCanhBaoHeader;
        private System.Windows.Forms.Button btnXuatCSV;
        private System.Windows.Forms.Label lblCanhBao;
        private System.Windows.Forms.DataGridView dgvTonKho;
    }
}
