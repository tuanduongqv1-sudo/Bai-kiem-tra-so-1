using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;
using DTO;

namespace GUI
{
    /// <summary>Phân hệ Báo cáo & Thống kê vận hành theo khoảng thời gian (Từ ngày - Đến ngày).</summary>
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private DataTable _dtTonKho;
        private bool _dangDatNgay;   // đang đổi ngày bằng "Chọn nhanh" -> không coi là tùy chọn
        private readonly Font _fontDam = new Font("Segoe UI", 9F, FontStyle.Bold);   // dùng lại trong CellFormatting

        private static readonly Color[] BangMau =
        {
            ColorTranslator.FromHtml("#2F5597"), ColorTranslator.FromHtml("#ED7D31"),
            ColorTranslator.FromHtml("#70AD47"), ColorTranslator.FromHtml("#FFC000"),
            ColorTranslator.FromHtml("#6F42C1"), ColorTranslator.FromHtml("#DC3545")
        };

        public frmStatistics()
        {
            InitializeComponent();
            CauHinhLuoi();
            CauHinhBieuDo();
            dtpTu.ValueChanged += (s, e) => { if (!_dangDatNgay) cboNhanh.SelectedIndex = 0; };
            dtpDen.ValueChanged += (s, e) => { if (!_dangDatNgay) cboNhanh.SelectedIndex = 0; };
        }

        private void frmStatistics_Load(object sender, EventArgs e)
        {
            cboNhanh.SelectedIndex = 3;   // mặc định 30 ngày qua -> tự chạy thống kê
        }

        // =====================================================================
        //  CẤU HÌNH LƯỚI & BIỂU ĐỒ
        // =====================================================================
        private void CauHinhLuoi()
        {
            GiaoDien.DinhDangLuoi(dgvDoanhThuNgay);
            GiaoDien.ThemCot(dgvDoanhThuNgay, "colNgay", "Ngày", "Ngay", "dd/MM/yyyy (ddd)", 110);
            GiaoDien.ThemCot(dgvDoanhThuNgay, "colSoHD", "Số hóa đơn", "SoHoaDon", "N0", 70, true);
            GiaoDien.ThemCot(dgvDoanhThuNgay, "colTienGio", "Tiền giờ chơi", "TienGioChoi", "N0", 100, true);
            GiaoDien.ThemCot(dgvDoanhThuNgay, "colTienDV", "Tiền dịch vụ", "TienDichVu", "N0", 100, true);
            GiaoDien.ThemCot(dgvDoanhThuNgay, "colGiam", "Giảm giá", "GiamGia", "N0", 80, true);
            GiaoDien.ThemCot(dgvDoanhThuNgay, "colDoanhThu", "Doanh thu", "DoanhThu", "N0", 110, true)
                .DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            GiaoDien.DinhDangLuoi(dgvHieuSuatBan);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colMaBan", "Mã", "MaBan", null, 40);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colTenBan", "Tên bàn", "TenBan", null, 130);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colLoaiBan", "Loại bàn", "LoaiBan", null, 100);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colSoLuot", "Số lượt", "SoLuot", "N0", 60, true);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colTongGio", "Tổng giờ chơi", "TongGioChoi", "N2", 80, true);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colTyLe", "Khai thác (%)", "TyLeKhaiThac", "N1", 75, true);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colHsTienGio", "Tiền giờ", "TienGioChoi", "N0", 95, true);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colHsTienDV", "Tiền dịch vụ", "TienDichVu", "N0", 95, true);
            GiaoDien.ThemCot(dgvHieuSuatBan, "colHsDoanhThu", "Tổng doanh thu", "DoanhThu", "N0", 105, true)
                .DefaultCellStyle.ForeColor = GiaoDien.MauTrong;

            GiaoDien.DinhDangLuoi(dgvTopDV);
            GiaoDien.ThemCot(dgvTopDV, "colTopTen", "Dịch vụ", "TenDV", null, 160);
            GiaoDien.ThemCot(dgvTopDV, "colTopLoai", "Loại", "LoaiDV", null, 80);
            GiaoDien.ThemCot(dgvTopDV, "colTopSL", "Số lượng bán", "SoLuongBan", "N0", 80, true);
            GiaoDien.ThemCot(dgvTopDV, "colTopDT", "Doanh thu", "DoanhThu", "N0", 100, true);

            GiaoDien.DinhDangLuoi(dgvTonKho);
            GiaoDien.ThemCot(dgvTonKho, "colTkMa", "Mã DV", "MaDV", null, 50);
            GiaoDien.ThemCot(dgvTonKho, "colTkTen", "Tên mặt hàng", "TenDV", null, 170);
            GiaoDien.ThemCot(dgvTonKho, "colTkLoai", "Nhóm hàng", "LoaiDV", null, 80);
            GiaoDien.ThemCot(dgvTonKho, "colTkGia", "Đơn giá", "DonGia", "N0", 80, true);
            GiaoDien.ThemCot(dgvTonKho, "colTkTon", "Tồn kho hiện tại", "TonKho", "N0", 80, true);
            GiaoDien.ThemCot(dgvTonKho, "colTkDinhMuc", "Định mức tối thiểu", "DinhMucToiThieu", "N0", 80, true);
            GiaoDien.ThemCot(dgvTonKho, "colTkDeXuat", "Đề xuất nhập", "SoLuongDeXuatNhap", "N0", 80, true);
            GiaoDien.ThemCot(dgvTonKho, "colTkMuc", "Trạng thái cảnh báo", "MucCanhBao", null, 150);
        }

        private void CauHinhBieuDo()
        {
            // --- Doanh thu theo ngày: cột chồng Tiền giờ vs Dịch vụ ---
            ChartArea ca1 = TaoVungVe("ca1");
            ca1.AxisY.LabelStyle.Format = "#,##0,K";   // hiển thị theo nghìn đồng
            ca1.AxisY.Title = "Nghìn đồng";
            ca1.AxisX.Interval = 1;
            chartDoanhThuNgay.ChartAreas.Add(ca1);
            chartDoanhThuNgay.Legends.Add(new Legend("lg") { Docking = Docking.Top, Alignment = StringAlignment.Center });
            chartDoanhThuNgay.Titles.Add(TaoTieuDe("BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ vs. DỊCH VỤ)"));
            chartDoanhThuNgay.Series.Add(TaoSeries("Tiền giờ chơi", SeriesChartType.StackedColumn, BangMau[0]));
            chartDoanhThuNgay.Series.Add(TaoSeries("Tiền dịch vụ (đồ uống/ăn/phụ kiện)", SeriesChartType.StackedColumn, BangMau[1]));

            // --- Tỷ trọng doanh thu theo loại bàn: biểu đồ tròn ---
            chartLoaiBan.ChartAreas.Add(TaoVungVe("ca2"));
            chartLoaiBan.Legends.Add(new Legend("lg") { Docking = Docking.Bottom, Alignment = StringAlignment.Center });
            chartLoaiBan.Titles.Add(TaoTieuDe("TỶ TRỌNG DOANH THU THEO LOẠI BÀN"));
            Series pie = TaoSeries("LoaiBan", SeriesChartType.Pie, Color.Empty);
            pie.Label = "#PERCENT{P1}";
            pie.LegendText = "#VALX";
            pie.ToolTip = "#VALX: #VAL{N0} đ (#PERCENT{P1})";
            pie["PieLabelStyle"] = "Inside";
            pie.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            pie.LabelForeColor = Color.White;
            chartLoaiBan.Series.Add(pie);

            // --- Khung giờ ---
            ChartArea ca3 = TaoVungVe("ca3");
            ca3.AxisY.Title = "Số lượt (hóa đơn)";
            ca3.AxisX.Interval = 1;
            chartKhungGio.ChartAreas.Add(ca3);
            chartKhungGio.Titles.Add(TaoTieuDe("PHÂN BỔ LƯỢT KHÁCH THEO KHUNG GIỜ"));
            Series sKhung = TaoSeries("Số lượt", SeriesChartType.Column, BangMau[0]);
            sKhung.IsValueShownAsLabel = true;
            sKhung["PointWidth"] = "0.6";
            chartKhungGio.Series.Add(sKhung);

            // --- Top dịch vụ: thanh ngang ---
            ChartArea ca4 = TaoVungVe("ca4");
            ca4.AxisY.Title = "Số lượng bán";
            ca4.AxisX.Interval = 1;
            chartTopDV.ChartAreas.Add(ca4);
            chartTopDV.Titles.Add(TaoTieuDe("TOP 5 DỊCH VỤ BÁN CHẠY NHẤT"));
            Series sTop = TaoSeries("Số lượng", SeriesChartType.Bar, BangMau[5]);
            sTop.IsValueShownAsLabel = true;
            sTop["PointWidth"] = "0.6";
            chartTopDV.Series.Add(sTop);
        }

        private static ChartArea TaoVungVe(string ten)
        {
            ChartArea ca = new ChartArea(ten);
            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            ca.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            ca.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            return ca;
        }

        private static Title TaoTieuDe(string noiDung)
        {
            return new Title(noiDung, Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), GiaoDien.MauChinh);
        }

        private static Series TaoSeries(string ten, SeriesChartType loai, Color mau)
        {
            Series s = new Series(ten) { ChartType = loai };
            if (mau != Color.Empty) s.Color = mau;
            s.ToolTip = "#SERIESNAME - #VALX: #VAL{N0}";
            return s;
        }

        // =====================================================================
        //  CHỌN KHOẢNG THỜI GIAN
        // =====================================================================
        private void cboNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            DateTime tu, den;
            switch (cboNhanh.SelectedIndex)
            {
                case 1: tu = homNay; den = homNay; break;
                case 2: tu = homNay.AddDays(-6); den = homNay; break;
                case 3: tu = homNay.AddDays(-29); den = homNay; break;
                case 4: tu = new DateTime(homNay.Year, homNay.Month, 1); den = homNay; break;
                case 5:
                    tu = new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-1);
                    den = tu.AddMonths(1).AddDays(-1);
                    break;
                default: return;   // "Tùy chọn": giữ nguyên ngày người dùng tự chọn
            }
            _dangDatNgay = true;
            dtpTu.Value = tu;
            dtpDen.Value = den;
            _dangDatNgay = false;
            ThongKe();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ThongKe();
        }

        // =====================================================================
        //  THỐNG KÊ
        // =====================================================================
        private void ThongKe()
        {
            DateTime tu = dtpTu.Value.Date, den = dtpDen.Value.Date;
            Cursor = Cursors.WaitCursor;
            try
            {
                HienThiDoanhThu(tu, den);
                HienThiHieuSuat(tu, den);
                HienThiTopVaTonKho(tu, den);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // ---------------- 3.1. Cơ cấu doanh thu ----------------
        private void HienThiDoanhThu(DateTime tu, DateTime den)
        {
            ThongKeTongQuanDTO tq = _bus.LayTongQuan(tu, den);
            lblKpiGiaTri1.Text = string.Format("{0:N0} đ", tq.TongDoanhThu);
            lblKpiPhu1.Text = string.Format("TB {0:N0} đ/hóa đơn", tq.TrungBinhMoiHoaDon);
            lblKpiGiaTri2.Text = string.Format("{0:N0} đ", tq.TongTienGio);
            lblKpiPhu2.Text = string.Format("Chiếm {0:N1}% doanh thu gộp", tq.TyLeTienGio);
            lblKpiGiaTri3.Text = string.Format("{0:N0} đ", tq.TongTienDichVu);
            lblKpiPhu3.Text = string.Format("Chiếm {0:N1}% doanh thu gộp", tq.TyLeDichVu);
            lblKpiGiaTri4.Text = string.Format("{0:N0} hóa đơn", tq.SoHoaDon);
            lblKpiPhu4.Text = string.Format("Đã giảm giá: {0:N0} đ", tq.TongGiamGia);

            DataTable dtNgay = _bus.LayDoanhThuTheoNgay(tu, den);
            dgvDoanhThuNgay.DataSource = dtNgay;

            Series sGio = chartDoanhThuNgay.Series[0], sDV = chartDoanhThuNgay.Series[1];
            sGio.Points.Clear();
            sDV.Points.Clear();
            foreach (DataRow r in dtNgay.Rows)
            {
                string nhan = ((DateTime)r["Ngay"]).ToString("dd/MM");
                sGio.Points.AddXY(nhan, Convert.ToDouble(r["TienGioChoi"]));
                sDV.Points.AddXY(nhan, Convert.ToDouble(r["TienDichVu"]));
            }
            chartDoanhThuNgay.ChartAreas[0].AxisX.LabelStyle.Angle = dtNgay.Rows.Count > 14 ? -45 : 0;

            DataTable dtLoai = _bus.LayDoanhThuTheoLoaiBan(tu, den);
            Series pie = chartLoaiBan.Series[0];
            pie.Points.Clear();
            int i = 0;
            foreach (DataRow r in dtLoai.Rows)
            {
                int idx = pie.Points.AddXY(r["LoaiBan"].ToString(), Convert.ToDouble(r["DoanhThu"]));
                pie.Points[idx].Color = BangMau[i++ % BangMau.Length];
            }
        }

        // ---------------- 3.2. Hiệu suất bàn & khung giờ ----------------
        private void HienThiHieuSuat(DateTime tu, DateTime den)
        {
            DataTable dtBan = _bus.LayHieuSuatBan(tu, den);
            dgvHieuSuatBan.DataSource = dtBan;

            DataTable dtKhung = _bus.LayThongKeKhungGio(tu, den);
            Series s = chartKhungGio.Series[0];
            s.Points.Clear();
            Color[] mauKhung = { BangMau[3], BangMau[0], BangMau[5], Color.Gray };
            int i = 0;
            foreach (DataRow r in dtKhung.Rows)
            {
                int idx = s.Points.AddXY(r["KhungGio"].ToString(), Convert.ToInt32(r["SoHoaDon"]));
                s.Points[idx].Color = mauKhung[i++ % mauKhung.Length];
            }

            string khungVang = ThongKeBUS.TimKhungGioVang(dtKhung);
            string banTot = dtBan.Rows.Count > 0 && Convert.ToDecimal(dtBan.Rows[0]["DoanhThu"]) > 0
                ? string.Format("{0} ({1})", dtBan.Rows[0]["TenBan"], dtBan.Rows[0]["LoaiBan"])
                : null;
            lblNhanXet.Text = khungVang == null
                ? "Chưa có dữ liệu trong khoảng thời gian đã chọn."
                : string.Format("Nhận xét: Khung giờ đông khách nhất là {0} -> tăng nhân sự phục vụ và chuẩn bị hàng trước khung giờ này; " +
                                "cân nhắc khuyến mãi giờ thấp điểm.{1}",
                    khungVang, banTot == null ? "" : "\nBàn đem lại doanh thu cao nhất: " + banTot + ".");
        }

        // ---------------- 3.3. Top dịch vụ & tồn kho ----------------
        private void HienThiTopVaTonKho(DateTime tu, DateTime den)
        {
            DataTable dtTop = _bus.LayTopDichVu(tu, den, 5);
            dgvTopDV.DataSource = dtTop;

            Series s = chartTopDV.Series[0];
            s.Points.Clear();
            // Biểu đồ Bar vẽ điểm đầu tiên ở dưới cùng -> thêm ngược để Top 1 nằm trên cùng
            for (int i = dtTop.Rows.Count - 1; i >= 0; i--)
                s.Points.AddXY(dtTop.Rows[i]["TenDV"].ToString(), Convert.ToInt32(dtTop.Rows[i]["SoLuongBan"]));

            _dtTonKho = _bus.LayCanhBaoTonKho();
            dgvTonKho.DataSource = _dtTonKho;
            lblCanhBao.Text = string.Format("DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (TonKho <= {0}) - {1} mặt hàng",
                CauHinh.NguongCanhBaoTonKho, _dtTonKho.Rows.Count);
        }

        /// <summary>Tô đỏ nổi bật các dòng sắp hết hàng; hết hàng hẳn thì nền đỏ đậm chữ trắng.</summary>
        private void dgvTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView drv = dgvTonKho.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            int tonKho = Convert.ToInt32(drv["TonKho"]);
            if (tonKho == 0)
            {
                e.CellStyle.BackColor = GiaoDien.MauDangChoi;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.DarkRed;
            }
            else if (tonKho <= CauHinh.NguongCanhBaoTonKho / 2)
            {
                e.CellStyle.BackColor = Color.FromArgb(248, 180, 186);
                e.CellStyle.ForeColor = Color.DarkRed;
                e.CellStyle.SelectionBackColor = Color.IndianRed;
            }
            else
            {
                e.CellStyle.BackColor = Color.FromArgb(253, 226, 228);
                e.CellStyle.ForeColor = Color.FromArgb(160, 20, 30);
                e.CellStyle.SelectionBackColor = Color.IndianRed;
            }

            string cot = dgvTonKho.Columns[e.ColumnIndex].Name;
            if (cot == "colTkTon" || cot == "colTkMuc")
                e.CellStyle.Font = _fontDam;
        }

        private void btnXuatCSV_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dtTonKho == null || _dtTonKho.Rows.Count == 0)
                    throw new NghiepVuException("Không có mặt hàng nào dưới định mức để xuất báo cáo.");

                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "CSV (*.csv)|*.csv";
                    dlg.FileName = string.Format("BaoCaoNhapHang_{0:yyyyMMdd_HHmm}.csv", DateTime.Now);
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    _bus.XuatCsv(_dtTonKho, dlg.FileName,
                        new[] { "MaDV", "TenDV", "LoaiDV", "DonGia", "TonKho", "DinhMucToiThieu", "SoLuongDeXuatNhap", "MucCanhBao" },
                        new[] { "Mã DV", "Tên mặt hàng", "Nhóm hàng", "Đơn giá", "Tồn kho hiện tại", "Định mức tối thiểu", "Số lượng đề xuất nhập", "Trạng thái cảnh báo" });

                    if (ThongBao.XacNhan("Đã xuất báo cáo nhập hàng:\n" + dlg.FileName + "\n\nMở file ngay?"))
                        Process.Start(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
