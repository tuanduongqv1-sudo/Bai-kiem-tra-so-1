namespace DTO
{
    /// <summary>Các thẻ KPI tổng quan của báo cáo doanh thu.</summary>
    public class ThongKeTongQuanDTO
    {
        public decimal TongTienGio { get; set; }
        public decimal TongTienDichVu { get; set; }
        public decimal TongGiamGia { get; set; }
        public int SoHoaDon { get; set; }

        public decimal TongDoanhThu { get { return TongTienGio + TongTienDichVu - TongGiamGia; } }

        public decimal TyLeTienGio
        {
            get { decimal t = TongTienGio + TongTienDichVu; return t == 0 ? 0 : TongTienGio * 100 / t; }
        }

        public decimal TyLeDichVu
        {
            get { decimal t = TongTienGio + TongTienDichVu; return t == 0 ? 0 : TongTienDichVu * 100 / t; }
        }

        public decimal TrungBinhMoiHoaDon { get { return SoHoaDon == 0 ? 0 : TongDoanhThu / SoHoaDon; } }
    }
}
