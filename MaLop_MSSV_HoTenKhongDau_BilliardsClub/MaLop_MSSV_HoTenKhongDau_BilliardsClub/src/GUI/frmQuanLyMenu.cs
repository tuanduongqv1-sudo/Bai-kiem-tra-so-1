using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    /// <summary>Quản lý danh mục đồ ăn / đồ uống / phụ kiện và nhập kho.</summary>
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _bus = new MenuDichVuBUS();

        public frmQuanLyMenu()
        {
            InitializeComponent();

            GiaoDien.DinhDangLuoi(dgvMenu);
            GiaoDien.ThemCot(dgvMenu, "colMaDV", "Mã DV", "MaDV", null, 50);
            GiaoDien.ThemCot(dgvMenu, "colTenDV", "Tên dịch vụ", "TenDV", null, 200);
            GiaoDien.ThemCot(dgvMenu, "colLoaiDV", "Loại", "LoaiDV", null, 90);
            GiaoDien.ThemCot(dgvMenu, "colDonGia", "Đơn giá", "DonGia", "N0", 90, true);
            GiaoDien.ThemCot(dgvMenu, "colTonKho", "Tồn kho", "TonKho", "N0", 70, true);

            cboLoaiDV.Items.AddRange(LoaiDichVu.TatCa.Cast<object>().ToArray());
        }

        private void frmQuanLyMenu_Load(object sender, EventArgs e)
        {
            TaiDuLieu(null);
        }

        private void TaiDuLieu(int? chonMaDV)
        {
            try
            {
                dgvMenu.DataSource = _bus.TimKiem(txtTimKiem.Text);
                if (chonMaDV.HasValue)
                {
                    foreach (DataGridViewRow r in dgvMenu.Rows)
                    {
                        if (((MenuDichVuDTO)r.DataBoundItem).MaDV == chonMaDV.Value)
                        {
                            dgvMenu.CurrentCell = r.Cells[1];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private MenuDichVuDTO DongDangChon()
        {
            return dgvMenu.CurrentRow == null ? null : dgvMenu.CurrentRow.DataBoundItem as MenuDichVuDTO;
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            MenuDichVuDTO dv = DongDangChon();
            if (dv == null) return;
            txtMaDV.Text = dv.MaDV.ToString();
            txtTenDV.Text = dv.TenDV;
            cboLoaiDV.SelectedItem = dv.LoaiDV;
            nudDonGia.Value = Math.Min(nudDonGia.Maximum, dv.DonGia);
            nudTonKho.Value = Math.Min(nudTonKho.Maximum, dv.TonKho);
        }

        private void dgvMenu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MenuDichVuDTO dv = dgvMenu.Rows[e.RowIndex].DataBoundItem as MenuDichVuDTO;
            if (dv != null && dv.CoTruKho && dv.TonKho <= CauHinh.NguongCanhBaoTonKho)
            {
                e.CellStyle.BackColor = Color.FromArgb(253, 226, 228);
                e.CellStyle.ForeColor = Color.FromArgb(160, 20, 30);
            }
        }

        private MenuDichVuDTO DocO()
        {
            int ma;
            int.TryParse(txtMaDV.Text, out ma);
            return new MenuDichVuDTO
            {
                MaDV = ma,
                TenDV = txtTenDV.Text,
                LoaiDV = cboLoaiDV.SelectedItem as string,
                DonGia = nudDonGia.Value,
                TonKho = (int)nudTonKho.Value
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm dịch vụ mới (Mã " + ma + ").");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                MenuDichVuDTO dv = DocO();
                _bus.Sua(dv);
                ThongBao.ThanhCong("Đã cập nhật dịch vụ.\nLưu ý: các món đã gọi trước đó vẫn giữ đơn giá cũ.");
                TaiDuLieu(dv.MaDV);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                MenuDichVuDTO dv = DongDangChon();
                if (dv == null) throw new NghiepVuException("Vui lòng chọn dịch vụ cần xóa.");
                if (!ThongBao.XacNhan("Xóa dịch vụ \"" + dv.TenDV + "\"?")) return;
                _bus.Xoa(dv.MaDV);
                btnLamMoi_Click(sender, e);
                TaiDuLieu(null);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                MenuDichVuDTO dv = DongDangChon();
                if (dv == null) throw new NghiepVuException("Vui lòng chọn mặt hàng cần nhập kho.");
                int sl = (int)nudNhapThem.Value;
                _bus.NhapKho(dv.MaDV, sl);
                ThongBao.ThanhCong(string.Format("Đã nhập thêm {0} \"{1}\". Tồn kho mới: {2}", sl, dv.TenDV, dv.TonKho + sl));
                TaiDuLieu(dv.MaDV);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            cboLoaiDV.SelectedIndex = 0;
            nudDonGia.Value = 0;
            nudTonKho.Value = 0;
            txtTenDV.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TaiDuLieu(null);
        }
    }
}
