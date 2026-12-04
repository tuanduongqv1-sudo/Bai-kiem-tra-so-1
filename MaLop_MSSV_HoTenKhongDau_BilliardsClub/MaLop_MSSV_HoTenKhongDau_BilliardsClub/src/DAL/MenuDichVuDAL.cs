using System;
using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAll()
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu ORDER BY LoaiDV, TenDV");
            List<MenuDichVuDTO> ds = new List<MenuDichVuDTO>();
            foreach (DataRow r in dt.Rows) ds.Add(Map(r));
            return ds;
        }

        public MenuDichVuDTO GetById(int maDV)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu WHERE MaDV = @MaDV",
                DBConnection.P("@MaDV", maDV));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public int Insert(MenuDichVuDTO dv)
        {
            object id = DBConnection.ExecuteScalar(
                @"INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DBConnection.P("@TenDV", dv.TenDV),
                DBConnection.P("@LoaiDV", dv.LoaiDV),
                DBConnection.P("@DonGia", dv.DonGia),
                DBConnection.P("@TonKho", dv.TonKho));
            return Convert.ToInt32(id);
        }

        public bool Update(MenuDichVuDTO dv)
        {
            return DBConnection.ExecuteNonQuery(
                "UPDATE MenuDichVu SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho WHERE MaDV = @MaDV",
                DBConnection.P("@TenDV", dv.TenDV),
                DBConnection.P("@LoaiDV", dv.LoaiDV),
                DBConnection.P("@DonGia", dv.DonGia),
                DBConnection.P("@TonKho", dv.TonKho),
                DBConnection.P("@MaDV", dv.MaDV)) > 0;
        }

        public bool Delete(int maDV)
        {
            return DBConnection.ExecuteNonQuery("DELETE FROM MenuDichVu WHERE MaDV = @MaDV",
                DBConnection.P("@MaDV", maDV)) > 0;
        }

        /// <summary>Nhập thêm hàng vào kho: TonKho = TonKho + soLuong.</summary>
        public bool NhapKho(int maDV, int soLuong)
        {
            return DBConnection.ExecuteNonQuery(
                "UPDATE MenuDichVu SET TonKho = ISNULL(TonKho, 0) + @SoLuong WHERE MaDV = @MaDV",
                DBConnection.P("@SoLuong", soLuong),
                DBConnection.P("@MaDV", maDV)) > 0;
        }

        /// <summary>
        /// Tổng số lượng món này đang được các hóa đơn CHƯA thanh toán khác "giữ chỗ"
        /// (kho chỉ bị trừ thật khi thanh toán, nên phải tính phần này để tránh bán vượt kho).
        /// </summary>
        public int GetSoLuongDangGiu(int maDV, int boQuaMaHD)
        {
            object kq = DBConnection.ExecuteScalar(
                @"SELECT ISNULL(SUM(ct.SoLuong), 0)
                  FROM ChiTietHoaDon ct INNER JOIN HoaDon h ON h.MaHD = ct.MaHD
                  WHERE ct.MaDV = @MaDV AND h.TrangThai = 0 AND h.MaHD <> @MaHD",
                DBConnection.P("@MaDV", maDV),
                DBConnection.P("@MaHD", boQuaMaHD));
            return Convert.ToInt32(kq);
        }

        private static MenuDichVuDTO Map(DataRow r)
        {
            return new MenuDichVuDTO
            {
                MaDV = Convert.ToInt32(r["MaDV"]),
                TenDV = r["TenDV"].ToString(),
                LoaiDV = r["LoaiDV"] == DBNull.Value ? "" : r["LoaiDV"].ToString(),
                DonGia = Convert.ToDecimal(r["DonGia"]),
                TonKho = r["TonKho"] == DBNull.Value ? 0 : Convert.ToInt32(r["TonKho"])
            };
        }
    }
}
