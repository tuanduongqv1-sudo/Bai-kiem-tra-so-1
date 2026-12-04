using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frmMain : Form
    {
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();

        // MaBan -> nút bàn tương ứng trên FlowLayoutPanel
        private readonly Dictionary<int, Button> _nutBan = new Dictionary<int, Button>();

        private BanBidaDTO _banDangChon;
        private DataTable _dtChiTiet;                  // chi tiết hóa đơn đang mở (disconnected)
        private TimeSpan _lechGio = TimeSpan.Zero;     // độ lệch giữa đồng hồ SQL Server và máy trạm

        public frmMain()
        {
            InitializeComponent();

            // Yêu cầu đề bài: tự khai báo cột, không để DataGridView tự sinh
            dgvChiTiet.AutoGenerateColumns = false;
            GiaoDien.DinhDangLuoi(dgvChiTiet);
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle.Format = "N0";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>Giờ hiện tại theo đồng hồ SQL Server (GioBatDau được lưu bằng GETDATE()).</summary>
        private DateTime GioHienTai
        {
            get { return DateTime.Now + _lechGio; }
        }

        // =====================================================================
        //  KHỞI TẠO
        // =====================================================================
        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                _lechGio = _banBUS.LayGioServer() - DateTime.Now;
                TaiMenuDichVu();
                TaiSoDoBan(null);
                timerDongHo.Start();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void TaiMenuDichVu()
        {
            object chon = cboDichVu.SelectedValue;
            cboDichVu.DataSource = _menuBUS.LayTatCa();
            cboDichVu.DisplayMember = "HienThi";
            cboDichVu.ValueMember = "MaDV";
            if (chon != null) cboDichVu.SelectedValue = chon;
        }

        // =====================================================================
        //  SƠ ĐỒ BÀN - SINH CONTROL ĐỘNG
        // =====================================================================
        /// <summary>Đọc danh sách bàn và sinh lại các nút. chonMaBan: bàn cần chọn sau khi tải (null = giữ bàn đang chọn).</summary>
        private void TaiSoDoBan(int? chonMaBan)
        {
            List<BanBidaDTO> ds = _banBUS.LayDanhSachBan();

            flpBan.SuspendLayout();
            List<Control> cu = flpBan.Controls.Cast<Control>().ToList();
            flpBan.Controls.Clear();
            foreach (Control c in cu) c.Dispose();
            _nutBan.Clear();

            foreach (BanBidaDTO ban in ds)
            {
                Button btn = TaoNutBan(ban);
                flpBan.Controls.Add(btn);
                _nutBan[ban.MaBan] = btn;
            }
            flpBan.ResumeLayout();

            lblTomTat.Text = string.Format("Tổng {0} bàn  |  Trống: {1}  |  Đang chơi: {2}  |  Bảo trì: {3}",
                ds.Count, ds.Count(b => b.LaTrong), ds.Count(b => b.LaDangChoi), ds.Count(b => b.LaBaoTri));

            int? ma = chonMaBan ?? (_banDangChon != null ? _banDangChon.MaBan : (int?)null);
            ChonBan(ma.HasValue ? ds.FirstOrDefault(b => b.MaBan == ma.Value) : null);
        }

        private Button TaoNutBan(BanBidaDTO ban)
        {
            Button btn = new Button
            {
                Width = 165,
                Height = 115,
                Margin = new Padding(8),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = MauTheoTrangThai(ban.TrangThai),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                ContextMenuStrip = cmsBan,
                Tag = ban
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.BorderColor = Color.Gold;
            btn.Text = NoiDungNut(ban);
            btn.Click += NutBan_Click;
            btn.MouseDown += NutBan_MouseDown;
            return btn;
        }

        private static Color MauTheoTrangThai(string trangThai)
        {
            if (trangThai == TrangThaiBan.DangChoi) return GiaoDien.MauDangChoi;
            if (trangThai == TrangThaiBan.BaoTri) return GiaoDien.MauBaoTri;
            return GiaoDien.MauTrong;
        }

        private string NoiDungNut(BanBidaDTO ban)
        {
            string dong3;
            if (ban.LaDangChoi && ban.GioBatDau.HasValue)
                dong3 = "Đã chơi: " + GiaoDien.DinhDangThoiLuong(GioHienTai - ban.GioBatDau.Value);
            else if (ban.LaBaoTri)
                dong3 = "BẢO TRÌ";
            else
                dong3 = string.Format("TRỐNG - {0:N0}đ/h", ban.GiaTheoGio);

            return ban.TenBan + "\n" + ban.LoaiBan + "\n" + dong3;
        }

        private void NutBan_Click(object sender, EventArgs e)
        {
            ChonBan(((Button)sender).Tag as BanBidaDTO);
        }

        // Chuột phải cũng chọn bàn để menu ngữ cảnh thao tác đúng bàn
        private void NutBan_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right) ChonBan(((Button)sender).Tag as BanBidaDTO);
        }

        // =====================================================================
        //  CHỌN BÀN -> HIỂN THỊ THÔNG TIN + NẠP CHI TIẾT HÓA ĐƠN
        // =====================================================================
        private void ChonBan(BanBidaDTO ban)
        {
            _banDangChon = ban;
            foreach (KeyValuePair<int, Button> kv in _nutBan)
                kv.Value.FlatAppearance.BorderSize = (ban != null && kv.Key == ban.MaBan) ? 5 : 0;

            bool dangChoi = ban != null && ban.LaDangChoi && ban.MaHDDangMo.HasValue;
            btnMoBan.Enabled = ban != null && ban.LaTrong;          // bàn Bảo trì: vô hiệu hóa mở bàn
            btnThanhToan.Enabled = dangChoi;
            btnChuyenBan.Enabled = dangChoi;
            cboBanChuyen.Enabled = dangChoi;
            grpGoiMon.Enabled = dangChoi;

            if (ban == null)
            {
                lblTenBan.Text = "Chưa chọn bàn";
                lblLoaiBan.Text = "Loại bàn: -";
                lblGiaGio.Text = "Giá giờ: -";
                lblTrangThai.Text = "Trạng thái: -";
                lblTrangThai.ForeColor = Color.Black;
            }
            else
            {
                lblTenBan.Text = ban.TenBan;
                lblLoaiBan.Text = "Loại bàn: " + ban.LoaiBan;
                lblGiaGio.Text = string.Format("Giá giờ: {0:N0} đ/giờ", ban.GiaTheoGio);
                lblTrangThai.Text = "Trạng thái: " + ban.TrangThai;
                lblTrangThai.ForeColor = MauTheoTrangThai(ban.TrangThai);
            }
            lblGioBatDau.Text = dangChoi
                ? "Giờ bắt đầu: " + ban.GioBatDau.Value.ToString("HH:mm:ss dd/MM/yyyy")
                : "Giờ bắt đầu: -";

            if (dangChoi)
            {
                grpGoiMon.Text = string.Format("Gọi đồ uống / Thuê phụ kiện - Hóa đơn #{0}", ban.MaHDDangMo.Value);
                try
                {
                    _dtChiTiet = _hoaDonBUS.LayChiTiet(ban.MaHDDangMo.Value);   // SqlDataAdapter -> DataTable
                    dgvChiTiet.DataSource = _dtChiTiet;
                    TaiBanTrongChoChuyen();
                }
                catch (Exception ex)
                {
                    ThongBao.Loi(ex);
                }
            }
            else
            {
                grpGoiMon.Text = "Gọi đồ uống / Thuê phụ kiện";
                _dtChiTiet = null;
                dgvChiTiet.DataSource = null;
                cboBanChuyen.DataSource = null;
            }

            CapNhatTongDichVu();
            CapNhatDongHo();
        }

        private void TaiBanTrongChoChuyen()
        {
            cboBanChuyen.DataSource = _banBUS.LayBanTrong();
            cboBanChuyen.DisplayMember = "HienThi";
            cboBanChuyen.ValueMember = "MaBan";
            cboBanChuyen.SelectedIndex = -1;
        }

        private void CapNhatTongDichVu()
        {
            lblTongDichVu.Text = string.Format("Tiền dịch vụ: {0:N0} đ", _hoaDonBUS.TinhTongTienDichVu(_dtChiTiet));
        }

        // =====================================================================
        //  TIMER: cập nhật thời gian đã chơi mỗi giây
        // =====================================================================
        private void timerDongHo_Tick(object sender, EventArgs e)
        {
            CapNhatDongHo();
        }

        private void CapNhatDongHo()
        {
            DateTime now = GioHienTai;
            lblDongHo.Text = now.ToString("HH:mm:ss  dd/MM/yyyy");

            foreach (Button btn in _nutBan.Values)
            {
                BanBidaDTO ban = (BanBidaDTO)btn.Tag;
                if (ban.LaDangChoi) btn.Text = NoiDungNut(ban);
            }

            BanBidaDTO b = _banDangChon;
            if (b != null && b.LaDangChoi && b.GioBatDau.HasValue)
            {
                lblThoiGianChoi.Text = "Đã chơi: " + GiaoDien.DinhDangThoiLuong(now - b.GioBatDau.Value);
                int soPhut = HoaDonBUS.TinhSoPhutTinhTien(b.GioBatDau.Value, now, CauHinh.CheDoTinhGio);
                lblTamTinhGio.Text = string.Format("Tạm tính tiền giờ: {0:N0} đ  ({1} phút tính tiền)",
                    HoaDonBUS.TinhTienGio(soPhut, b.GiaTheoGio), soPhut);
            }
            else
            {
                lblThoiGianChoi.Text = "Đã chơi: --:--:--";
                lblTamTinhGio.Text = "Tạm tính tiền giờ: -";
            }
        }

        // =====================================================================
        //  MỞ BÀN / CHUYỂN BÀN / THANH TOÁN
        // =====================================================================
        private void btnMoBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (_banDangChon == null) throw new NghiepVuException("Vui lòng chọn bàn.");
                int maBan = _banDangChon.MaBan;
                _hoaDonBUS.MoBan(_banDangChon);
                TaiSoDoBan(maBan);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                TaiLaiAnToan();
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            try
            {
                BanBidaDTO denBan = cboBanChuyen.SelectedItem as BanBidaDTO;
                if (denBan == null) throw new NghiepVuException("Vui lòng chọn bàn trống cần chuyển đến.");
                if (!ThongBao.XacNhan(string.Format("Chuyển hóa đơn từ \"{0}\" sang \"{1}\"?\n" +
                                                    "Lưu ý: giá giờ sẽ tính theo bàn mới cho toàn bộ thời gian chơi.",
                        _banDangChon.TenBan, denBan.TenBan))) return;

                _hoaDonBUS.ChuyenBan(_banDangChon, denBan);
                TaiSoDoBan(denBan.MaBan);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                TaiLaiAnToan();
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || !_banDangChon.MaHDDangMo.HasValue) return;
            int maBan = _banDangChon.MaBan;
            using (frmThanhToan f = new frmThanhToan(_banDangChon.MaHDDangMo.Value))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    TaiLaiAnToan(maBan);
                    try { TaiMenuDichVu(); } catch (Exception ex) { ThongBao.Loi(ex); }   // tồn kho đã thay đổi
                }
            }
        }

        // =====================================================================
        //  GỌI MÓN (thao tác trên DataTable - mô hình ngắt kết nối)
        // =====================================================================
        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            MenuDichVuDTO dv = cboDichVu.SelectedItem as MenuDichVuDTO;
            if (dv == null) { lblTonKho.Text = ""; return; }
            if (dv.CoTruKho)
            {
                lblTonKho.Text = "Tồn kho: " + dv.TonKho;
                lblTonKho.ForeColor = dv.TonKho <= CauHinh.NguongCanhBaoTonKho ? GiaoDien.MauDangChoi : Color.DimGray;
            }
            else
            {
                lblTonKho.Text = "Phụ kiện cho thuê (không trừ kho)";
                lblTonKho.ForeColor = Color.DimGray;
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            try
            {
                int maHD = LayMaHDDangChon();
                if (cboDichVu.SelectedValue == null) throw new NghiepVuException("Vui lòng chọn dịch vụ.");
                int maDV = (int)cboDichVu.SelectedValue;

                _hoaDonBUS.ThemMon(_dtChiTiet, maHD, maDV, (int)nudSoLuong.Value);
                CapNhatTongDichVu();
                ChonDongTheoMaDV(maDV);
                nudSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnGiamMon_Click(object sender, EventArgs e)
        {
            try
            {
                int maHD = LayMaHDDangChon();
                int maDV = LayMaDVDongDangChon();
                _hoaDonBUS.GiamMon(_dtChiTiet, maHD, maDV, (int)nudSoLuong.Value);
                CapNhatTongDichVu();
                ChonDongTheoMaDV(maDV);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            try
            {
                int maHD = LayMaHDDangChon();
                int maDV = LayMaDVDongDangChon();
                if (!ThongBao.XacNhan("Xóa món đã chọn khỏi hóa đơn?")) return;
                _hoaDonBUS.XoaMon(_dtChiTiet, maHD, maDV);
                CapNhatTongDichVu();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private int LayMaHDDangChon()
        {
            if (_banDangChon == null || !_banDangChon.MaHDDangMo.HasValue || _dtChiTiet == null)
                throw new NghiepVuException("Vui lòng chọn một bàn đang chơi.");
            return _banDangChon.MaHDDangMo.Value;
        }

        private int LayMaDVDongDangChon()
        {
            if (dgvChiTiet.CurrentRow == null) throw new NghiepVuException("Vui lòng chọn món trong hóa đơn.");
            DataRowView drv = dgvChiTiet.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) throw new NghiepVuException("Vui lòng chọn món trong hóa đơn.");
            return Convert.ToInt32(drv["MaDV"]);
        }

        private void ChonDongTheoMaDV(int maDV)
        {
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                DataRowView drv = r.DataBoundItem as DataRowView;
                if (drv != null && Convert.ToInt32(drv["MaDV"]) == maDV)
                {
                    dgvChiTiet.CurrentCell = r.Cells[0];
                    return;
                }
            }
        }

        // =====================================================================
        //  MENU NGỮ CẢNH: BẢO TRÌ
        // =====================================================================
        private void cmsBan_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            mnuDatBaoTri.Enabled = _banDangChon != null && _banDangChon.LaTrong;
            mnuHetBaoTri.Enabled = _banDangChon != null && _banDangChon.LaBaoTri;
        }

        private void mnuDatBaoTri_Click(object sender, EventArgs e)
        {
            DoiBaoTri(true);
        }

        private void mnuHetBaoTri_Click(object sender, EventArgs e)
        {
            DoiBaoTri(false);
        }

        private void DoiBaoTri(bool baoTri)
        {
            try
            {
                _banBUS.DatBaoTri(_banDangChon, baoTri);
                TaiSoDoBan(_banDangChon.MaBan);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                TaiLaiAnToan();
            }
        }

        // =====================================================================
        //  MENU CHÍNH
        // =====================================================================
        private void mnuLamMoi_Click(object sender, EventArgs e)
        {
            TaiLaiAnToan();
            try { TaiMenuDichVu(); } catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void mnuQuanLyMenu_Click(object sender, EventArgs e)
        {
            using (frmQuanLyMenu f = new frmQuanLyMenu())
            {
                f.ShowDialog(this);
            }
            try { TaiMenuDichVu(); } catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            frmStatistics f = new frmStatistics();
            f.Show(this);   // không modal: vừa xem báo cáo vừa phục vụ khách
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerDongHo.Stop();
        }

        /// <summary>Tải lại sơ đồ bàn, nuốt lỗi kết nối để không bật nhiều hộp thoại liên tiếp.</summary>
        private void TaiLaiAnToan(int? chonMaBan = null)
        {
            try
            {
                TaiSoDoBan(chonMaBan);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
