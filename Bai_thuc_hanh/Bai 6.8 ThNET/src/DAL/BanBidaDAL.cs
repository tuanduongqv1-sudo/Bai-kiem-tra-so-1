using System;
using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class BanBidaDAL
    {
        // LEFT JOIN để lấy luôn hóa đơn đang mở (nếu có) -> GUI hiển thị thời gian đã chơi
        private const string SelectSql = @"
            SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai, h.MaHD, h.GioBatDau
            FROM BanBida b
            LEFT JOIN HoaDon h ON h.MaBan = b.MaBan AND h.TrangThai = 0";

        public List<BanBidaDTO> GetAll()
        {
            DataTable dt = DBConnection.ExecuteQuery(SelectSql + " ORDER BY b.MaBan");
            return MapList(dt);
        }

        public BanBidaDTO GetById(int maBan)
        {
            DataTable dt = DBConnection.ExecuteQuery(SelectSql + " WHERE b.MaBan = @MaBan",
                DBConnection.P("@MaBan", maBan));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public List<BanBidaDTO> GetBanTrong()
        {
            DataTable dt = DBConnection.ExecuteQuery(SelectSql + " WHERE b.TrangThai = @TrangThai ORDER BY b.MaBan",
                DBConnection.P("@TrangThai", TrangThaiBan.Trong));
            return MapList(dt);
        }

        /// <summary>
        /// Đổi trạng thái bàn có điều kiện (chỉ đổi khi trạng thái hiện tại đúng như mong đợi)
        /// để tránh ghi đè khi nhiều máy thao tác cùng lúc. Trả về true nếu cập nhật thành công.
        /// </summary>
        public bool DoiTrangThai(int maBan, string trangThaiCu, string trangThaiMoi)
        {
            int n = DBConnection.ExecuteNonQuery(
                "UPDATE BanBida SET TrangThai = @Moi WHERE MaBan = @MaBan AND TrangThai = @Cu",
                DBConnection.P("@Moi", trangThaiMoi),
                DBConnection.P("@MaBan", maBan),
                DBConnection.P("@Cu", trangThaiCu));
            return n > 0;
        }

        private static List<BanBidaDTO> MapList(DataTable dt)
        {
            List<BanBidaDTO> ds = new List<BanBidaDTO>();
            foreach (DataRow r in dt.Rows) ds.Add(Map(r));
            return ds;
        }

        private static BanBidaDTO Map(DataRow r)
        {
            return new BanBidaDTO
            {
                MaBan = Convert.ToInt32(r["MaBan"]),
                TenBan = r["TenBan"].ToString(),
                LoaiBan = r["LoaiBan"] == DBNull.Value ? "" : r["LoaiBan"].ToString(),
                GiaTheoGio = Convert.ToDecimal(r["GiaTheoGio"]),
                TrangThai = r["TrangThai"] == DBNull.Value ? TrangThaiBan.Trong : r["TrangThai"].ToString(),
                MaHDDangMo = r["MaHD"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaHD"]),
                GioBatDau = r["GioBatDau"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["GioBatDau"])
            };
        }
    }
}
