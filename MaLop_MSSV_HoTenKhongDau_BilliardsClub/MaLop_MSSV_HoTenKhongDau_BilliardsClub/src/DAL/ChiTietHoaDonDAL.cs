using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    /// <summary>
    /// Mô hình dữ liệu NGẮT KẾT NỐI (Disconnected Model):
    ///  - GetByMaHD(): SqlDataAdapter.Fill() nạp chi tiết hóa đơn vào DataTable rồi đóng kết nối.
    ///  - GUI/BUS thêm/sửa/xóa dòng trực tiếp trên DataTable (trong bộ nhớ).
    ///  - SaveChanges(): SqlDataAdapter.Update() đẩy các dòng Added/Modified/Deleted xuống CSDL.
    /// </summary>
    public class ChiTietHoaDonDAL
    {
        private const string SelectSql = @"
            SELECT ct.MaHD, ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong, ct.DonGia
            FROM ChiTietHoaDon ct
            INNER JOIN MenuDichVu dv ON dv.MaDV = ct.MaDV
            WHERE ct.MaHD = @MaHD
            ORDER BY dv.TenDV";

        // Chỉ cho phép thay đổi chi tiết khi hóa đơn còn đang mở (TrangThai = 0).
        // Nếu hóa đơn đã thanh toán, lệnh ảnh hưởng 0 dòng -> SqlDataAdapter ném DBConcurrencyException.
        private const string InsertSql = @"
            INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
            SELECT @MaHD, @MaDV, @SoLuong, @DonGia
            WHERE EXISTS (SELECT 1 FROM HoaDon WHERE MaHD = @MaHD AND TrangThai = 0)";

        private const string UpdateSql = @"
            UPDATE ct SET ct.SoLuong = @SoLuong
            FROM ChiTietHoaDon ct INNER JOIN HoaDon h ON h.MaHD = ct.MaHD
            WHERE ct.MaHD = @MaHD AND ct.MaDV = @MaDV AND h.TrangThai = 0";

        private const string DeleteSql = @"
            DELETE ct
            FROM ChiTietHoaDon ct INNER JOIN HoaDon h ON h.MaHD = ct.MaHD
            WHERE ct.MaHD = @MaHD AND ct.MaDV = @MaDV AND h.TrangThai = 0";

        public DataTable GetByMaHD(int maHD)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(SelectSql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable("ChiTietHoaDon");
                da.Fill(dt);

                // Khóa chính tổ hợp để tìm nhanh món đã có (DataTable.Rows.Find)
                dt.PrimaryKey = new[] { dt.Columns["MaHD"], dt.Columns["MaDV"] };
                // Cột tính toán trong bộ nhớ, không lưu xuống CSDL
                dt.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");
                return dt;
            }
        }

        /// <summary>Đồng bộ mọi thay đổi trên DataTable xuống bảng ChiTietHoaDon. Trả về số dòng đã cập nhật.</summary>
        public int SaveChanges(DataTable dt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter())
            {
                da.InsertCommand = new SqlCommand(InsertSql, conn);
                da.InsertCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD");
                da.InsertCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV");
                da.InsertCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                SqlParameter pGia = da.InsertCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");
                pGia.Precision = 18;
                pGia.Scale = 2;

                da.UpdateCommand = new SqlCommand(UpdateSql, conn);
                da.UpdateCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                da.UpdateCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                da.UpdateCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

                da.DeleteCommand = new SqlCommand(DeleteSql, conn);
                da.DeleteCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                da.DeleteCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

                // Update() tự gọi AcceptChanges() cho các dòng thành công
                return da.Update(dt);
            }
        }
    }
}
