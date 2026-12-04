using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BUS;

namespace GUI
{
    /// <summary>Bảng màu & tiện ích định dạng dùng chung cho các form.</summary>
    internal static class GiaoDien
    {
        public static readonly Color MauTrong = ColorTranslator.FromHtml("#28A745");
        public static readonly Color MauDangChoi = ColorTranslator.FromHtml("#DC3545");
        public static readonly Color MauBaoTri = ColorTranslator.FromHtml("#6C757D");
        public static readonly Color MauChinh = ColorTranslator.FromHtml("#1F4E79");
        public static readonly Color MauCam = ColorTranslator.FromHtml("#ED7D31");
        public static readonly Color MauXanhDuong = ColorTranslator.FromHtml("#2F5597");

        /// <summary>Định dạng chung cho DataGridView chỉ đọc.</summary>
        public static void DinhDangLuoi(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MauChinh;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 28;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 246, 252);
        }

        /// <summary>Thêm 1 cột text gắn với thuộc tính/ cột dữ liệu (DataPropertyName).</summary>
        public static DataGridViewTextBoxColumn ThemCot(DataGridView dgv, string ten, string tieuDe,
            string thuocTinh, string dinhDang = null, float doRong = 100, bool canPhai = false)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn
            {
                Name = ten,
                HeaderText = tieuDe,
                DataPropertyName = thuocTinh,
                FillWeight = doRong,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            if (dinhDang != null) c.DefaultCellStyle.Format = dinhDang;
            if (canPhai) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns.Add(c);
            return c;
        }

        public static string DinhDangThoiLuong(TimeSpan t)
        {
            if (t < TimeSpan.Zero) t = TimeSpan.Zero;
            return string.Format("{0:00}:{1:00}:{2:00}", (int)t.TotalHours, t.Minutes, t.Seconds);
        }
    }

    /// <summary>Hộp thoại thông báo thống nhất.</summary>
    internal static class ThongBao
    {
        public static void Loi(Exception ex)
        {
            if (ex is NghiepVuException)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (ex is SqlException)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu:\n" + ex.Message +
                                "\n\nKiểm tra SQL Server đã chạy và chuỗi kết nối trong App.config.",
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ThanhCong(string noiDung)
        {
            MessageBox.Show(noiDung, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }
    }
}
