namespace DTO
{
    public class MenuDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        /// <summary>Đồ ăn / đồ uống bị trừ kho; phụ kiện cho thuê thì không.</summary>
        public bool CoTruKho { get { return LoaiDV != LoaiDichVu.PhuKien; } }

        public string HienThi
        {
            get { return string.Format("{0} [{1}] - {2:N0}đ", TenDV, LoaiDV, DonGia); }
        }
    }
}
