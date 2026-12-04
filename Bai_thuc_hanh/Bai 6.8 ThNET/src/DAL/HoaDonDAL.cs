using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        // =====================================================================
        //  MỞ BÀN: tạo hóa đơn + đổi trạng thái bàn trong 1 transaction
        // =====================================================================
        /// <summary>Trả về MaHD vừa tạo. Ném InvalidOperationException nếu bàn không còn "Trống".</summary>
        public int MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // Đổi trạng thái có điều kiện -> nếu máy khác vừa mở bàn này thì ảnh hưởng 0 dòng
                    SqlCommand cmdBan = new SqlCommand(
                        "UPDATE BanBida SET TrangThai = @DangChoi WHERE MaBan = @MaBan AND TrangThai = @Trong", conn, tran);
                    cmdBan.Parameters.AddWithValue("@DangChoi", TrangThaiBan.DangChoi);
                    cmdBan.Parameters.AddWithValue("@Trong", TrangThaiBan.Trong);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    if (cmdBan.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Bàn không ở trạng thái \"Trống\" (có thể vừa được mở ở máy khác).");

                    SqlCommand cmdHD = new SqlCommand(
                        @"INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (@MaBan, GETDATE(), 0);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran);
                    cmdHD.Parameters.AddWithValue("@MaBan", maBan);
                    int maHD = Convert.ToInt32(cmdHD.ExecuteScalar());

                    tran.Commit();
                    return maHD;
                }
                catch
                {
                    RollbackAnToan(tran);
                    throw;
                }
            }
        }

        // =====================================================================
        //  CHUYỂN BÀN: chuyển hóa đơn đang mở sang bàn trống + đảo trạng thái 2 bàn
        // =====================================================================
        public void ChuyenBan(int maHD, int tuBan, int denBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Bàn đích phải đang Trống
                    SqlCommand cmd1 = new SqlCommand(
                        "UPDATE BanBida SET TrangThai = @DangChoi WHERE MaBan = @DenBan AND TrangThai = @Trong", conn, tran);
                    cmd1.Parameters.AddWithValue("@DangChoi", TrangThaiBan.DangChoi);
                    cmd1.Parameters.AddWithValue("@Trong", TrangThaiBan.Trong);
                    cmd1.Parameters.AddWithValue("@DenBan", denBan);
                    if (cmd1.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Bàn chuyển đến không còn trống.");

                    // 2. Chuyển hóa đơn (chỉ hóa đơn đang mở của đúng bàn nguồn)
                    SqlCommand cmd2 = new SqlCommand(
                        "UPDATE HoaDon SET MaBan = @DenBan WHERE MaHD = @MaHD AND MaBan = @TuBan AND TrangThai = 0", conn, tran);
                    cmd2.Parameters.AddWithValue("@DenBan", denBan);
                    cmd2.Parameters.AddWithValue("@MaHD", maHD);
                    cmd2.Parameters.AddWithValue("@TuBan", tuBan);
                    if (cmd2.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Hóa đơn không còn mở trên bàn nguồn.");

                    // 3. Trả bàn nguồn về Trống
                    SqlCommand cmd3 = new SqlCommand(
                        "UPDATE BanBida SET TrangThai = @Trong WHERE MaBan = @TuBan", conn, tran);
                    cmd3.Parameters.AddWithValue("@Trong", TrangThaiBan.Trong);
                    cmd3.Parameters.AddWithValue("@TuBan", tuBan);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                }
                catch
                {
                    RollbackAnToan(tran);
                    throw;
                }
            }
        }

        // =====================================================================
        //  THANH TOÁN (SqlTransaction - 4 bước theo đề bài)
        // =====================================================================
        /// <summary>
        /// hd chứa MaHD, MaBan, GioKetThuc, TienGioChoi, TienDichVu, GiamGia đã được BUS tính.
        /// GioKetThuc là GETDATE() của server lấy tại thời điểm mở hộp thoại xác nhận, để số tiền
        /// khách nhìn thấy trên phiếu khớp tuyệt đối với số tiền được lưu.
        /// </summary>
        public void ThanhToan(HoaDonDTO hd)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // ---- Bước 1: Chốt hóa đơn ----
                    SqlCommand cmd1 = new SqlCommand(
                        @"UPDATE HoaDon
                          SET GioKetThuc = @GioKetThuc, TienGioChoi = @TienGio, TienDichVu = @TienDV,
                              GiamGia = @GiamGia, TrangThai = 1
                          WHERE MaHD = @MaHD AND TrangThai = 0", conn, tran);
                    cmd1.Parameters.AddWithValue("@GioKetThuc", hd.GioKetThuc.HasValue ? (object)hd.GioKetThuc.Value : DBNull.Value);
                    cmd1.Parameters.AddWithValue("@TienGio", hd.TienGioChoi);
                    cmd1.Parameters.AddWithValue("@TienDV", hd.TienDichVu);
                    cmd1.Parameters.AddWithValue("@GiamGia", hd.GiamGia);
                    cmd1.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    if (cmd1.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");

                    // ---- Bước 2: Duyệt chi tiết và trừ tồn kho ----
                    List<ChiTietHoaDonDTO> chiTiet = new List<ChiTietHoaDonDTO>();
                    SqlCommand cmdDoc = new SqlCommand(
                        @"SELECT ct.MaDV, ct.SoLuong, dv.TenDV, dv.LoaiDV
                          FROM ChiTietHoaDon ct INNER JOIN MenuDichVu dv ON dv.MaDV = ct.MaDV
                          WHERE ct.MaHD = @MaHD", conn, tran);
                    cmdDoc.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    using (SqlDataReader rd = cmdDoc.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            chiTiet.Add(new ChiTietHoaDonDTO
                            {
                                MaHD = hd.MaHD,
                                MaDV = rd.GetInt32(0),
                                SoLuong = rd.GetInt32(1),
                                TenDV = rd.GetString(2),
                                LoaiDV = rd.IsDBNull(3) ? "" : rd.GetString(3)
                            });
                        }
                    } // phải đóng reader trước khi chạy lệnh khác trên cùng connection

                    foreach (ChiTietHoaDonDTO ct in chiTiet)
                    {
                        if (ct.LoaiDV == LoaiDichVu.PhuKien) continue;   // đồ cho thuê: không trừ kho

                        SqlCommand cmdKho = new SqlCommand(
                            "UPDATE MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV AND TonKho >= @SoLuong",
                            conn, tran);
                        cmdKho.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                        cmdKho.Parameters.AddWithValue("@MaDV", ct.MaDV);
                        if (cmdKho.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException(string.Format(
                                "Món \"{0}\" không đủ tồn kho (cần {1}). Giao dịch đã được hủy.", ct.TenDV, ct.SoLuong));
                    }

                    // ---- Bước 3: Trả bàn về Trống ----
                    SqlCommand cmd3 = new SqlCommand("UPDATE BanBida SET TrangThai = @Trong WHERE MaBan = @MaBan", conn, tran);
                    cmd3.Parameters.AddWithValue("@Trong", TrangThaiBan.Trong);
                    cmd3.Parameters.AddWithValue("@MaBan", hd.MaBan);
                    cmd3.ExecuteNonQuery();

                    // ---- Bước 4: Commit ----
                    tran.Commit();
                }
                catch
                {
                    RollbackAnToan(tran);   // bất kỳ lỗi nào -> hoàn tác toàn bộ
                    throw;
                }
            }
        }

        // =====================================================================
        //  TRUY VẤN
        // =====================================================================
        public HoaDonDTO GetHoaDonDangMo(int maBan)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT TOP 1 * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = 0 ORDER BY MaHD DESC",
                DBConnection.P("@MaBan", maBan));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public HoaDonDTO GetById(int maHD)
        {
            DataTable dt = DBConnection.ExecuteQuery("SELECT * FROM HoaDon WHERE MaHD = @MaHD",
                DBConnection.P("@MaHD", maHD));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        /// <summary>Tổng tiền dịch vụ tính trực tiếp từ CSDL (nguồn dữ liệu tin cậy khi lập phiếu).</summary>
        public decimal GetTongTienDichVu(int maHD)
        {
            object kq = DBConnection.ExecuteScalar(
                "SELECT ISNULL(SUM(SoLuong * DonGia), 0) FROM ChiTietHoaDon WHERE MaHD = @MaHD",
                DBConnection.P("@MaHD", maHD));
            return Convert.ToDecimal(kq);
        }

        private static void RollbackAnToan(SqlTransaction tran)
        {
            try
            {
                if (tran != null && tran.Connection != null) tran.Rollback();
            }
            catch
            {
                // Transaction có thể đã bị SQL Server tự hủy (vd: mất kết nối) -> bỏ qua để giữ lỗi gốc
            }
        }

        private static HoaDonDTO Map(DataRow r)
        {
            return new HoaDonDTO
            {
                MaHD = Convert.ToInt32(r["MaHD"]),
                MaBan = r["MaBan"] == DBNull.Value ? 0 : Convert.ToInt32(r["MaBan"]),
                GioBatDau = Convert.ToDateTime(r["GioBatDau"]),
                GioKetThuc = r["GioKetThuc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["GioKetThuc"]),
                TienGioChoi = r["TienGioChoi"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TienGioChoi"]),
                TienDichVu = r["TienDichVu"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TienDichVu"]),
                GiamGia = r["GiamGia"] == DBNull.Value ? 0 : Convert.ToDecimal(r["GiamGia"]),
                TrangThai = r["TrangThai"] != DBNull.Value && Convert.ToBoolean(r["TrangThai"])
            };
        }
    }
}
