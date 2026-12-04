namespace DTO
{
    public class ChiTietHoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaDV { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        // Thông tin join từ MenuDichVu (phục vụ hiển thị / trừ kho)
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }

        public decimal ThanhTien { get { return SoLuong * DonGia; } }
    }
}
