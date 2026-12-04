using System;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    /// <summary>
    /// Hộp thoại xác nhận thanh toán: hiển thị tiền giờ, tiền dịch vụ, giảm giá, tổng tiền.
    /// Bấm "Xác nhận" -> HoaDonBUS.ThanhToan() -> SqlTransaction ở tầng DAL.
    /// </summary>
    public partial class frmThanhToan : Form
    {
        private readonly int _maHD;
        private readonly HoaDonBUS _bus = new HoaDonBUS();
        private ThanhToanDTO _phieu;
        private bool _dangCapNhat;   // chặn vòng lặp sự kiện khi đổi Maximum của NumericUpDown

        public frmThanhToan(int maHD)
        {
            InitializeComponent();
            _maHD = maHD;

            dgvChiTiet.AutoGenerateColumns = false;
            GiaoDien.DinhDangLuoi(dgvChiTiet);
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle.Format = "N0";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                _phieu = _bus.LapPhieuThanhToan(_maHD);
                dgvChiTiet.DataSource = _bus.LayChiTiet(_maHD);
                HienThiPhieu();
                cboKieuGiam.SelectedIndex = 0;   // kích hoạt CapNhatGiamGia()
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                DialogResult = DialogResult.Cancel;
                BeginInvoke(new Action(Close));   // không đóng form trực tiếp trong Load
            }
        }

        private void HienThiPhieu()
        {
            lblTieuDe.Text = "XÁC NHẬN THANH TOÁN - HĐ #" + _phieu.MaHD;
            lblBan.Text = string.Format("Bàn: {0} ({1}) - {2:N0} đ/giờ", _phieu.TenBan, _phieu.LoaiBan, _phieu.GiaTheoGio);
            lblGioBatDau.Text = "Giờ bắt đầu:   " + _phieu.GioBatDau.ToString("HH:mm:ss dd/MM/yyyy");
            lblGioKetThuc.Text = "Giờ kết thúc:  " + _phieu.GioKetThuc.ToString("HH:mm:ss dd/MM/yyyy");
            lblThoiGianThucTe.Text = string.Format("Thời gian chơi thực tế: {0} ({1:N1} phút)",
                GiaoDien.DinhDangThoiLuong(TimeSpan.FromMinutes(_phieu.TongPhutThucTe)), _phieu.TongPhutThucTe);

            string cheDo = _phieu.CheDo == CheDoTinhGio.Block15Phut
                ? "làm tròn block 15 phút"
                : "tính theo từng phút";
            lblThoiGianTinh.Text = string.Format("Thời gian tính tiền: {0} phút = {1:0.##} giờ ({2})",
                _phieu.SoPhutTinhTien, _phieu.SoGioTinhTien, cheDo);

            lblCapTienGio.Text = string.Format("Tiền giờ ({0:0.##} giờ x {1:N0}):", _phieu.SoGioTinhTien, _phieu.GiaTheoGio);
            lblTienGio.Text = string.Format("{0:N0} đ", _phieu.TienGioChoi);
            lblTienDV.Text = string.Format("{0:N0} đ", _phieu.TienDichVu);
            lblTamTinh.Text = string.Format("{0:N0} đ", _phieu.TamTinh);
        }

        private void cboKieuGiam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_phieu == null) return;
            KieuGiamGia kieu = (KieuGiamGia)cboKieuGiam.SelectedIndex;

            _dangCapNhat = true;
            nudGiaTriGiam.Value = 0;
            nudGiaTriGiam.Enabled = kieu != KieuGiamGia.KhongGiam;
            nudGiaTriGiam.DecimalPlaces = 0;
            nudGiaTriGiam.Maximum = kieu == KieuGiamGia.PhanTram ? 100 : Math.Max(0, _phieu.TamTinh);
            nudGiaTriGiam.Increment = kieu == KieuGiamGia.PhanTram ? 5 : 1000;
            _dangCapNhat = false;

            CapNhatGiamGia();
        }

        private void nudGiaTriGiam_ValueChanged(object sender, EventArgs e)
        {
            if (!_dangCapNhat) CapNhatGiamGia();
        }

        private void CapNhatGiamGia()
        {
            if (_phieu == null) return;
            try
            {
                _phieu.GiamGia = HoaDonBUS.TinhGiamGia((KieuGiamGia)Math.Max(0, cboKieuGiam.SelectedIndex),
                    nudGiaTriGiam.Value, _phieu.TamTinh);
            }
            catch (NghiepVuException)
            {
                _phieu.GiamGia = 0;
            }
            lblGiamGia.Text = string.Format("- {0:N0} đ", _phieu.GiamGia);
            lblTongTien.Text = string.Format("{0:N0} đ", _phieu.TongTien);
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (_phieu == null) return;
            try
            {
                _bus.ThanhToan(_phieu);
                ThongBao.ThanhCong(string.Format("Thanh toán thành công hóa đơn #{0}.\nĐã thu: {1:N0} đ",
                    _phieu.MaHD, _phieu.TongTien));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);   // DAL đã Rollback, dữ liệu không bị ghi dở dang
            }
        }
    }
}
