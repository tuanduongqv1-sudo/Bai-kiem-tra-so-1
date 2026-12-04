using System;
using System.Data;
using System.Data.SqlClient;
using DAL;
using DTO;

namespace BUS
{
    public enum KieuGiamGia
    {
        KhongGiam = 0,
        PhanTram = 1,   // giảm theo % trên tổng tạm tính (giờ vàng, khách VIP...)
        SoTien = 2      // giảm thẳng một số tiền
    }

    public class HoaDonBUS
    {
        private readonly HoaDonDAL _hoaDonDAL = new HoaDonDAL();
        private readonly ChiTietHoaDonDAL _chiTietDAL = new ChiTietHoaDonDAL();
        private readonly MenuDichVuDAL _menuDAL = new MenuDichVuDAL();
        private readonly BanBidaDAL _banDAL = new BanBidaDAL();

        // =====================================================================
        //  MỞ BÀN / CHUYỂN BÀN
        // =====================================================================
        public int MoBan(BanBidaDTO ban)
        {
            if (ban == null) throw new NghiepVuException("Vui lòng chọn bàn cần mở.");
            if (ban.LaBaoTri) throw new NghiepVuException("Bàn đang bảo trì, không thể mở bàn.");
            if (!ban.LaTrong) throw new NghiepVuException("Chỉ mở được bàn đang \"Trống\".");
            try
            {
                return _hoaDonDAL.MoBan(ban.MaBan);
            }
            catch (InvalidOperationException ex)
            {
                throw new NghiepVuException(ex.Message, ex);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627) // trùng UX_HoaDon_BanDangMo
                    throw new NghiepVuException("Bàn này đã có hóa đơn đang mở.", ex);
                throw;
            }
        }

        public void ChuyenBan(BanBidaDTO tuBan, BanBidaDTO denBan)
        {
            if (tuBan == null || !tuBan.LaDangChoi || !tuBan.MaHDDangMo.HasValue)
                throw new NghiepVuException("Chỉ chuyển được bàn đang chơi.");
            if (denBan == null) throw new NghiepVuException("Vui lòng chọn bàn trống để chuyển đến.");
            if (denBan.MaBan == tuBan.MaBan) throw new NghiepVuException("Bàn chuyển đến phải khác bàn hiện tại.");
            if (!denBan.LaTrong) throw new NghiepVuException("Bàn chuyển đến phải đang \"Trống\".");
            try
            {
                _hoaDonDAL.ChuyenBan(tuBan.MaHDDangMo.Value, tuBan.MaBan, denBan.MaBan);
            }
            catch (InvalidOperationException ex)
            {
                throw new NghiepVuException(ex.Message, ex);
            }
        }

        public HoaDonDTO LayHoaDonDangMo(int maBan)
        {
            return _hoaDonDAL.GetHoaDonDangMo(maBan);
        }

        // =====================================================================
        //  GỌI MÓN (Disconnected model: thao tác trên DataTable rồi Update)
        // =====================================================================
        public DataTable LayChiTiet(int maHD)
        {
            return _chiTietDAL.GetByMaHD(maHD);
        }

        /// <summary>
        /// Thêm món vào hóa đơn: đã có thì cộng dồn số lượng, chưa có thì thêm dòng mới.
        /// Đồ ăn/đồ uống được kiểm tra tồn kho khả dụng = TonKho - phần các bàn khác đang gọi.
        /// </summary>
        public void ThemMon(DataTable dtChiTiet, int maHD, int maDV, int soLuong)
        {
            if (dtChiTiet == null) throw new NghiepVuException("Vui lòng chọn bàn đang chơi.");
            if (soLuong <= 0) throw new NghiepVuException("Số lượng phải lớn hơn 0.");

            MenuDichVuDTO dv = _menuDAL.GetById(maDV);   // đọc lại để có tồn kho mới nhất
            if (dv == null) throw new NghiepVuException("Dịch vụ không tồn tại.");

            DataRow row = dtChiTiet.Rows.Find(new object[] { maHD, maDV });
            int soLuongMoi = (row == null ? 0 : Convert.ToInt32(row["SoLuong"])) + soLuong;

            if (dv.CoTruKho)
            {
                int dangGiu = _menuDAL.GetSoLuongDangGiu(maDV, maHD);
                int khaDung = dv.TonKho - dangGiu;
                if (soLuongMoi > khaDung)
                {
                    throw new NghiepVuException(string.Format(
                        "Không đủ hàng cho \"{0}\".\nTồn kho: {1} | Bàn khác đang gọi: {2} | Khả dụng: {3}\nSố lượng trên hóa đơn sau khi thêm: {4}",
                        dv.TenDV, dv.TonKho, dangGiu, Math.Max(0, khaDung), soLuongMoi));
                }
            }

            if (row == null)
            {
                row = dtChiTiet.NewRow();
                row["MaHD"] = maHD;
                row["MaDV"] = maDV;
                row["TenDV"] = dv.TenDV;
                row["LoaiDV"] = dv.LoaiDV;
                row["SoLuong"] = soLuong;
                row["DonGia"] = dv.DonGia;          // chốt đơn giá tại thời điểm gọi
                dtChiTiet.Rows.Add(row);
            }
            else
            {
                row["SoLuong"] = soLuongMoi;         // cộng dồn, giữ nguyên đơn giá lúc gọi lần đầu
            }
            LuuThayDoi(dtChiTiet);
        }

        /// <summary>Giảm số lượng; nếu về 0 thì xóa món khỏi hóa đơn.</summary>
        public void GiamMon(DataTable dtChiTiet, int maHD, int maDV, int soLuongGiam)
        {
            if (soLuongGiam <= 0) throw new NghiepVuException("Số lượng giảm phải lớn hơn 0.");
            DataRow row = TimDong(dtChiTiet, maHD, maDV);

            int conLai = Convert.ToInt32(row["SoLuong"]) - soLuongGiam;
            if (conLai > 0) row["SoLuong"] = conLai;
            else row.Delete();
            LuuThayDoi(dtChiTiet);
        }

        public void XoaMon(DataTable dtChiTiet, int maHD, int maDV)
        {
            DataRow row = TimDong(dtChiTiet, maHD, maDV);
            row.Delete();
            LuuThayDoi(dtChiTiet);
        }

        public decimal TinhTongTienDichVu(DataTable dtChiTiet)
        {
            if (dtChiTiet == null) return 0;
            object kq = dtChiTiet.Compute("SUM(ThanhTien)", "");
            return kq == DBNull.Value ? 0 : Convert.ToDecimal(kq);
        }

        private static DataRow TimDong(DataTable dt, int maHD, int maDV)
        {
            if (dt == null) throw new NghiepVuException("Vui lòng chọn bàn đang chơi.");
            DataRow row = dt.Rows.Find(new object[] { maHD, maDV });
            if (row == null) throw new NghiepVuException("Vui lòng chọn món trong hóa đơn.");
            return row;
        }

        private void LuuThayDoi(DataTable dt)
        {
            try
            {
                _chiTietDAL.SaveChanges(dt);
            }
            catch (DBConcurrencyException ex)
            {
                dt.RejectChanges();
                throw new NghiepVuException("Hóa đơn đã được thanh toán hoặc dữ liệu đã thay đổi. Vui lòng tải lại bàn.", ex);
            }
            catch
            {
                dt.RejectChanges();   // hoàn tác thay đổi trong bộ nhớ để GUI khớp với CSDL
                throw;
            }
        }

        // =====================================================================
        //  TÍNH TIỀN & THANH TOÁN
        // =====================================================================
        /// <summary>
        /// Số phút được tính tiền.
        ///  - Block15Phut: làm tròn LÊN theo block 15 phút, tối thiểu 15 phút (vd 16 phút -> 30 phút).
        ///  - TheoPhut   : làm tròn lên phút lẻ, tối thiểu 1 phút.
        /// </summary>
        public static int TinhSoPhutTinhTien(DateTime gioBatDau, DateTime gioKetThuc, CheDoTinhGio cheDo)
        {
            double tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut < 0) tongPhut = 0;

            if (cheDo == CheDoTinhGio.Block15Phut)
            {
                int soBlock = (int)Math.Ceiling(tongPhut / 15.0);
                return Math.Max(1, soBlock) * 15;
            }
            return Math.Max(1, (int)Math.Ceiling(tongPhut));
        }

        /// <summary>TienGioChoi = SoGio * GiaTheoGio, làm tròn đến đồng.</summary>
        public static decimal TinhTienGio(int soPhutTinhTien, decimal giaTheoGio)
        {
            return Math.Round(soPhutTinhTien / 60m * giaTheoGio, 0, MidpointRounding.AwayFromZero);
        }

        /// <summary>Lập phiếu tính tiền tạm (chưa ghi CSDL). Giờ kết thúc = giờ hiện tại của SQL Server.</summary>
        public ThanhToanDTO LapPhieuThanhToan(int maHD)
        {
            HoaDonDTO hd = _hoaDonDAL.GetById(maHD);
            if (hd == null) throw new NghiepVuException("Không tìm thấy hóa đơn.");
            if (hd.TrangThai) throw new NghiepVuException("Hóa đơn này đã được thanh toán.");

            BanBidaDTO ban = _banDAL.GetById(hd.MaBan);
            if (ban == null) throw new NghiepVuException("Không tìm thấy bàn của hóa đơn.");

            DateTime gioKetThuc = DBConnection.GetServerTime();
            CheDoTinhGio cheDo = CauHinh.CheDoTinhGio;
            int soPhut = TinhSoPhutTinhTien(hd.GioBatDau, gioKetThuc, cheDo);

            return new ThanhToanDTO
            {
                MaHD = hd.MaHD,
                MaBan = ban.MaBan,
                TenBan = ban.TenBan,
                LoaiBan = ban.LoaiBan,
                GiaTheoGio = ban.GiaTheoGio,
                GioBatDau = hd.GioBatDau,
                GioKetThuc = gioKetThuc,
                TongPhutThucTe = Math.Max(0, (gioKetThuc - hd.GioBatDau).TotalMinutes),
                SoPhutTinhTien = soPhut,
                CheDo = cheDo,
                TienGioChoi = TinhTienGio(soPhut, ban.GiaTheoGio),
                TienDichVu = _hoaDonDAL.GetTongTienDichVu(maHD),
                GiamGia = 0
            };
        }

        /// <summary>Tính số tiền giảm và kiểm tra hợp lệ (không vượt quá tạm tính).</summary>
        public static decimal TinhGiamGia(KieuGiamGia kieu, decimal giaTri, decimal tamTinh)
        {
            if (giaTri < 0) throw new NghiepVuException("Giá trị giảm giá không được âm.");
            switch (kieu)
            {
                case KieuGiamGia.PhanTram:
                    if (giaTri > 100) throw new NghiepVuException("Giảm giá theo % tối đa 100%.");
                    return Math.Round(tamTinh * giaTri / 100m, 0, MidpointRounding.AwayFromZero);
                case KieuGiamGia.SoTien:
                    if (giaTri > tamTinh) throw new NghiepVuException("Số tiền giảm không được lớn hơn tổng tạm tính.");
                    return giaTri;
                default:
                    return 0;
            }
        }

        /// <summary>Thực hiện thanh toán (SqlTransaction ở tầng DAL).</summary>
        public void ThanhToan(ThanhToanDTO phieu)
        {
            if (phieu == null) throw new NghiepVuException("Thiếu thông tin thanh toán.");
            if (phieu.GiamGia < 0 || phieu.GiamGia > phieu.TamTinh)
                throw new NghiepVuException("Giảm giá không hợp lệ.");

            // Tiền dịch vụ đọc lại từ CSDL ngay trước khi chốt để chắc chắn khớp chi tiết hóa đơn
            decimal tienDVThucTe = _hoaDonDAL.GetTongTienDichVu(phieu.MaHD);
            if (tienDVThucTe != phieu.TienDichVu)
                throw new NghiepVuException("Danh sách món vừa thay đổi. Vui lòng mở lại hộp thoại thanh toán.");

            HoaDonDTO hd = new HoaDonDTO
            {
                MaHD = phieu.MaHD,
                MaBan = phieu.MaBan,
                GioBatDau = phieu.GioBatDau,
                GioKetThuc = phieu.GioKetThuc,
                TienGioChoi = phieu.TienGioChoi,
                TienDichVu = phieu.TienDichVu,
                GiamGia = phieu.GiamGia
            };
            try
            {
                _hoaDonDAL.ThanhToan(hd);
            }
            catch (InvalidOperationException ex)
            {
                throw new NghiepVuException(ex.Message, ex);
            }
        }
    }
}
