namespace DTO
{
    /// <summary>Các giá trị trạng thái bàn (khớp CHECK constraint trong CSDL).</summary>
    public static class TrangThaiBan
    {
        public const string Trong = "Trống";
        public const string DangChoi = "Đang chơi";
        public const string BaoTri = "Bảo trì";
    }

    /// <summary>Các nhóm dịch vụ. Nhóm "Phụ kiện" là đồ cho thuê nên không trừ tồn kho.</summary>
    public static class LoaiDichVu
    {
        public const string DoUong = "Đồ uống";
        public const string DoAn = "Đồ ăn";
        public const string PhuKien = "Phụ kiện";

        public static readonly string[] TatCa = { DoUong, DoAn, PhuKien };
    }

    /// <summary>Cách tính tiền giờ chơi (cấu hình trong App.config, key "CheDoTinhGio").</summary>
    public enum CheDoTinhGio
    {
        Block15Phut,   // làm tròn lên theo block 15 phút, tối thiểu 15 phút
        TheoPhut       // tính chính xác theo từng phút (phút lẻ làm tròn lên)
    }
}
