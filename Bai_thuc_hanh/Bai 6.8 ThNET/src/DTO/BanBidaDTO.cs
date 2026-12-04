using System;

namespace DTO
{
    public class BanBidaDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; }

        // Thông tin hóa đơn đang mở của bàn (chỉ có khi bàn "Đang chơi")
        public int? MaHDDangMo { get; set; }
        public DateTime? GioBatDau { get; set; }

        public bool LaTrong { get { return TrangThai == TrangThaiBan.Trong; } }
        public bool LaDangChoi { get { return TrangThai == TrangThaiBan.DangChoi; } }
        public bool LaBaoTri { get { return TrangThai == TrangThaiBan.BaoTri; } }

        /// <summary>Chuỗi hiển thị trong ComboBox chọn bàn chuyển đến.</summary>
        public string HienThi
        {
            get { return string.Format("{0} - {1} ({2:N0}đ/giờ)", TenBan, LoaiBan, GiaTheoGio); }
        }
    }
}
