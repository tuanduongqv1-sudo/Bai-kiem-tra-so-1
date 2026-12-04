using System;

namespace DTO
{
    /// <summary>Phiếu tính tiền hiển thị trên hộp thoại xác nhận thanh toán.</summary>
    public class ThanhToanDTO
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }

        public DateTime GioBatDau { get; set; }
        public DateTime GioKetThuc { get; set; }
        public double TongPhutThucTe { get; set; }   // (GioKetThuc - GioBatDau).TotalMinutes
        public int SoPhutTinhTien { get; set; }      // sau khi làm tròn theo cấu hình
        public CheDoTinhGio CheDo { get; set; }

        public decimal TienGioChoi { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }

        public decimal SoGioTinhTien { get { return SoPhutTinhTien / 60m; } }
        public decimal TamTinh { get { return TienGioChoi + TienDichVu; } }
        public decimal TongTien { get { return TamTinh - GiamGia; } }
    }
}
