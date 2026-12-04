using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using DAL;
using DTO;

namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        private static void KiemTraKhoang(DateTime tu, DateTime den)
        {
            if (tu.Date > den.Date) throw new NghiepVuException("\"Từ ngày\" phải nhỏ hơn hoặc bằng \"Đến ngày\".");
            if ((den.Date - tu.Date).TotalDays > 366) throw new NghiepVuException("Khoảng thời gian thống kê tối đa 1 năm.");
        }

        // ---------------------------- 3.1 ----------------------------
        public ThongKeTongQuanDTO LayTongQuan(DateTime tu, DateTime den)
        {
            KiemTraKhoang(tu, den);
            return _dal.GetTongQuan(tu, den);
        }

        /// <summary>
        /// Doanh thu theo từng ngày, BỔ SUNG đủ các ngày không có doanh thu (giá trị 0)
        /// để biểu đồ cột liên tục, dễ so sánh.
        /// </summary>
        public DataTable LayDoanhThuTheoNgay(DateTime tu, DateTime den)
        {
            KiemTraKhoang(tu, den);
            DataTable goc = _dal.GetDoanhThuTheoNgay(tu, den);

            DataTable kq = new DataTable("DoanhThuTheoNgay");
            kq.Columns.Add("Ngay", typeof(DateTime));
            kq.Columns.Add("SoHoaDon", typeof(int));
            kq.Columns.Add("TienGioChoi", typeof(decimal));
            kq.Columns.Add("TienDichVu", typeof(decimal));
            kq.Columns.Add("GiamGia", typeof(decimal));
            kq.Columns.Add("DoanhThu", typeof(decimal));

            for (DateTime d = tu.Date; d <= den.Date; d = d.AddDays(1))
            {
                DataRow[] found = goc.Select(string.Format(CultureInfo.InvariantCulture, "Ngay = #{0:MM/dd/yyyy}#", d));
                if (found.Length > 0)
                {
                    DataRow r = found[0];
                    kq.Rows.Add(d, Convert.ToInt32(r["SoHoaDon"]), Convert.ToDecimal(r["TienGioChoi"]),
                        Convert.ToDecimal(r["TienDichVu"]), Convert.ToDecimal(r["GiamGia"]), Convert.ToDecimal(r["DoanhThu"]));
                }
                else
                {
                    kq.Rows.Add(d, 0, 0m, 0m, 0m, 0m);
                }
            }
            return kq;
        }

        public DataTable LayDoanhThuTheoLoaiBan(DateTime tu, DateTime den)
        {
            KiemTraKhoang(tu, den);
            return _dal.GetDoanhThuTheoLoaiBan(tu, den);
        }

        // ---------------------------- 3.2 ----------------------------
        public DataTable LayHieuSuatBan(DateTime tu, DateTime den)
        {
            KiemTraKhoang(tu, den);
            return _dal.GetHieuSuatBan(tu, den, CauHinh.SoGioMoCuaMoiNgay);
        }

        public DataTable LayThongKeKhungGio(DateTime tu, DateTime den)
        {
            KiemTraKhoang(tu, den);
            return _dal.GetThongKeKhungGio(tu, den);
        }

        /// <summary>Tên khung giờ đông khách nhất (nhiều hóa đơn mở nhất), dùng cho dòng nhận xét.</summary>
        public static string TimKhungGioVang(DataTable dtKhungGio)
        {
            string ten = null;
            int max = 0;
            foreach (DataRow r in dtKhungGio.Rows)
            {
                int so = Convert.ToInt32(r["SoHoaDon"]);
                if (so > max) { max = so; ten = r["KhungGio"].ToString(); }
            }
            return ten;
        }

        // ---------------------------- 3.3 ----------------------------
        public DataTable LayTopDichVu(DateTime tu, DateTime den, int top = 5)
        {
            KiemTraKhoang(tu, den);
            return _dal.GetTopDichVu(tu, den, top);
        }

        public DataTable LayCanhBaoTonKho()
        {
            return _dal.GetCanhBaoTonKho(CauHinh.NguongCanhBaoTonKho, CauHinh.MucTonKhoChuan);
        }

        /// <summary>
        /// Xuất DataTable ra CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt).
        /// cot: tên cột trong DataTable; tieuDe: tiêu đề cột trong file CSV.
        /// </summary>
        public void XuatCsv(DataTable dt, string duongDan, string[] cot, string[] tieuDe)
        {
            if (dt == null || dt.Rows.Count == 0) throw new NghiepVuException("Không có dữ liệu để xuất.");
            if (cot.Length != tieuDe.Length) throw new ArgumentException("Số cột và số tiêu đề không khớp.");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Join(",", Array.ConvertAll(tieuDe, CsvEscape)));
            foreach (DataRow r in dt.Rows)
            {
                string[] o = new string[cot.Length];
                for (int i = 0; i < cot.Length; i++)
                {
                    object v = r[cot[i]];
                    o[i] = CsvEscape(v is IFormattable
                        ? ((IFormattable)v).ToString(null, CultureInfo.InvariantCulture)
                        : Convert.ToString(v));
                }
                sb.AppendLine(string.Join(",", o));
            }
            File.WriteAllText(duongDan, sb.ToString(), new UTF8Encoding(true));
        }

        private static string CsvEscape(string s)
        {
            if (s == null) return "";
            if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
