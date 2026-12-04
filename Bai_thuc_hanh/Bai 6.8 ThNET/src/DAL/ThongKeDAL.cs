using System;
using System.Data;
using DTO;

namespace DAL
{
    /// <summary>
    /// Các truy vấn báo cáo. Khoảng thời gian luôn là [tuNgay 00:00, denNgay + 1 ngày) để lấy trọn ngày cuối.
    /// Doanh thu chỉ tính hóa đơn ĐÃ THANH TOÁN, ghi nhận theo GioKetThuc.
    /// </summary>
    public class ThongKeDAL
    {
        private const string DieuKienDaThanhToan =
            " h.TrangThai = 1 AND h.GioKetThuc >= @Tu AND h.GioKetThuc < @DenNext ";

        // ---------------------------------------------------------------
        // 3.1. Cơ cấu doanh thu
        // ---------------------------------------------------------------
        public ThongKeTongQuanDTO GetTongQuan(DateTime tu, DateTime den)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                @"SELECT ISNULL(SUM(h.TienGioChoi), 0) AS TienGio,
                         ISNULL(SUM(h.TienDichVu), 0)  AS TienDV,
                         ISNULL(SUM(h.GiamGia), 0)     AS GiamGia,
                         COUNT(h.MaHD)                 AS SoHoaDon
                  FROM HoaDon h WHERE" + DieuKienDaThanhToan,
                DBConnection.P("@Tu", tu.Date), DBConnection.P("@DenNext", den.Date.AddDays(1)));

            DataRow r = dt.Rows[0];
            return new ThongKeTongQuanDTO
            {
                TongTienGio = Convert.ToDecimal(r["TienGio"]),
                TongTienDichVu = Convert.ToDecimal(r["TienDV"]),
                TongGiamGia = Convert.ToDecimal(r["GiamGia"]),
                SoHoaDon = Convert.ToInt32(r["SoHoaDon"])
            };
        }

        public DataTable GetDoanhThuTheoNgay(DateTime tu, DateTime den)
        {
            return DBConnection.ExecuteQuery(
                @"SELECT CAST(h.GioKetThuc AS DATE)            AS Ngay,
                         COUNT(h.MaHD)                         AS SoHoaDon,
                         SUM(h.TienGioChoi)                    AS TienGioChoi,
                         SUM(h.TienDichVu)                     AS TienDichVu,
                         SUM(h.GiamGia)                        AS GiamGia,
                         SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia) AS DoanhThu
                  FROM HoaDon h WHERE" + DieuKienDaThanhToan + @"
                  GROUP BY CAST(h.GioKetThuc AS DATE)
                  ORDER BY Ngay",
                DBConnection.P("@Tu", tu.Date), DBConnection.P("@DenNext", den.Date.AddDays(1)));
        }

        public DataTable GetDoanhThuTheoLoaiBan(DateTime tu, DateTime den)
        {
            return DBConnection.ExecuteQuery(
                @"SELECT ISNULL(b.LoaiBan, N'Khác') AS LoaiBan,
                         COUNT(h.MaHD) AS SoHoaDon,
                         SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia) AS DoanhThu
                  FROM HoaDon h INNER JOIN BanBida b ON b.MaBan = h.MaBan
                  WHERE" + DieuKienDaThanhToan + @"
                  GROUP BY b.LoaiBan
                  ORDER BY DoanhThu DESC",
                DBConnection.P("@Tu", tu.Date), DBConnection.P("@DenNext", den.Date.AddDays(1)));
        }

        // ---------------------------------------------------------------
        // 3.2. Hiệu suất khai thác bàn & khung giờ vàng
        // ---------------------------------------------------------------
        /// <summary>
        /// TyLeKhaiThac (%) = tổng giờ chơi / (số ngày * soGioMoCuaMoiNgay).
        /// </summary>
        public DataTable GetHieuSuatBan(DateTime tu, DateTime den, int soGioMoCuaMoiNgay)
        {
            int soNgay = (int)(den.Date - tu.Date).TotalDays + 1;
            return DBConnection.ExecuteQuery(
                @"SELECT b.MaBan, b.TenBan, b.LoaiBan,
                         COUNT(h.MaHD) AS SoLuot,
                         CAST(ISNULL(SUM(DATEDIFF(MINUTE, h.GioBatDau, h.GioKetThuc)), 0) / 60.0 AS DECIMAL(18,2)) AS TongGioChoi,
                         ISNULL(SUM(h.TienGioChoi), 0) AS TienGioChoi,
                         ISNULL(SUM(h.TienDichVu), 0)  AS TienDichVu,
                         ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS DoanhThu,
                         CAST(ISNULL(SUM(DATEDIFF(MINUTE, h.GioBatDau, h.GioKetThuc)), 0) * 100.0
                              / (@SoNgay * @SoGioMoCua * 60.0) AS DECIMAL(6,2)) AS TyLeKhaiThac
                  FROM BanBida b
                  LEFT JOIN HoaDon h ON h.MaBan = b.MaBan AND" + DieuKienDaThanhToan + @"
                  GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                  ORDER BY DoanhThu DESC, b.MaBan",
                DBConnection.P("@Tu", tu.Date), DBConnection.P("@DenNext", den.Date.AddDays(1)),
                DBConnection.P("@SoNgay", soNgay), DBConnection.P("@SoGioMoCua", soGioMoCuaMoiNgay));
        }

        /// <summary>Đếm số hóa đơn được MỞ trong từng khung giờ (theo GioBatDau).</summary>
        public DataTable GetThongKeKhungGio(DateTime tu, DateTime den)
        {
            return DBConnection.ExecuteQuery(
                @"SELECT k.ThuTu, k.KhungGio, COUNT(h.MaHD) AS SoHoaDon,
                         ISNULL(SUM(CASE WHEN h.TrangThai = 1 THEN h.TienGioChoi + h.TienDichVu - h.GiamGia ELSE 0 END), 0) AS DoanhThu
                  FROM (VALUES (1, N'Sáng (08h-12h)', 8, 12),
                               (2, N'Chiều (12h-18h)', 12, 18),
                               (3, N'Tối (18h-24h)', 18, 24),
                               (4, N'Đêm (00h-08h)', 0, 8)) AS k(ThuTu, KhungGio, TuGio, DenGio)
                  LEFT JOIN HoaDon h
                         ON DATEPART(HOUR, h.GioBatDau) >= k.TuGio
                        AND DATEPART(HOUR, h.GioBatDau) <  k.DenGio
                        AND h.GioBatDau >= @Tu AND h.GioBatDau < @DenNext
                  GROUP BY k.ThuTu, k.KhungGio
                  ORDER BY k.ThuTu",
                DBConnection.P("@Tu", tu.Date), DBConnection.P("@DenNext", den.Date.AddDays(1)));
        }

        // ---------------------------------------------------------------
        // 3.3. Top dịch vụ & cảnh báo tồn kho
        // ---------------------------------------------------------------
        public DataTable GetTopDichVu(DateTime tu, DateTime den, int top)
        {
            return DBConnection.ExecuteQuery(
                @"SELECT TOP (@Top) dv.MaDV, dv.TenDV, dv.LoaiDV,
                         SUM(ct.SoLuong) AS SoLuongBan,
                         SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
                  FROM ChiTietHoaDon ct
                  INNER JOIN HoaDon h ON h.MaHD = ct.MaHD
                  INNER JOIN MenuDichVu dv ON dv.MaDV = ct.MaDV
                  WHERE" + DieuKienDaThanhToan + @"
                  GROUP BY dv.MaDV, dv.TenDV, dv.LoaiDV
                  ORDER BY SoLuongBan DESC, DoanhThu DESC",
                DBConnection.P("@Top", top),
                DBConnection.P("@Tu", tu.Date), DBConnection.P("@DenNext", den.Date.AddDays(1)));
        }

        /// <summary>
        /// Đồ ăn / đồ uống có TonKho &lt;= ngưỡng. SoLuongDeXuatNhap = mức tồn chuẩn - tồn hiện tại.
        /// </summary>
        public DataTable GetCanhBaoTonKho(int nguong, int mucTonChuan)
        {
            return DBConnection.ExecuteQuery(
                @"SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho,
                         @Nguong AS DinhMucToiThieu,
                         CASE WHEN @MucChuan - TonKho > 0 THEN @MucChuan - TonKho ELSE 0 END AS SoLuongDeXuatNhap,
                         CASE WHEN TonKho = 0 THEN N'HẾT HÀNG'
                              WHEN TonKho <= @Nguong / 2 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                              ELSE N'SẮP HẾT HÀNG' END AS MucCanhBao
                  FROM MenuDichVu
                  WHERE LoaiDV IN (@DoAn, @DoUong) AND TonKho <= @Nguong
                  ORDER BY TonKho, TenDV",
                DBConnection.P("@Nguong", nguong),
                DBConnection.P("@MucChuan", mucTonChuan),
                DBConnection.P("@DoAn", LoaiDichVu.DoAn),
                DBConnection.P("@DoUong", LoaiDichVu.DoUong));
        }
    }
}
