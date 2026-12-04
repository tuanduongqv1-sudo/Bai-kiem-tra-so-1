using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> LayTatCa()
        {
            return _dal.GetAll();
        }

        public List<MenuDichVuDTO> TimKiem(string tuKhoa)
        {
            List<MenuDichVuDTO> ds = _dal.GetAll();
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            string k = tuKhoa.Trim().ToLower();
            return ds.Where(x => x.TenDV.ToLower().Contains(k) || x.LoaiDV.ToLower().Contains(k)).ToList();
        }

        public int Them(MenuDichVuDTO dv)
        {
            KiemTra(dv);
            return _dal.Insert(dv);
        }

        public void Sua(MenuDichVuDTO dv)
        {
            if (dv.MaDV <= 0) throw new NghiepVuException("Vui lòng chọn dịch vụ cần sửa.");
            KiemTra(dv);
            if (!_dal.Update(dv)) throw new NghiepVuException("Dịch vụ không còn tồn tại.");
        }

        public void Xoa(int maDV)
        {
            if (maDV <= 0) throw new NghiepVuException("Vui lòng chọn dịch vụ cần xóa.");
            try
            {
                _dal.Delete(maDV);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // vi phạm khóa ngoại
                    throw new NghiepVuException("Dịch vụ đã phát sinh trong hóa đơn nên không thể xóa (giữ lịch sử doanh thu).", ex);
                throw;
            }
        }

        public void NhapKho(int maDV, int soLuong)
        {
            if (maDV <= 0) throw new NghiepVuException("Vui lòng chọn mặt hàng cần nhập kho.");
            if (soLuong <= 0) throw new NghiepVuException("Số lượng nhập phải lớn hơn 0.");
            _dal.NhapKho(maDV, soLuong);
        }

        private static void KiemTra(MenuDichVuDTO dv)
        {
            if (dv == null) throw new NghiepVuException("Thiếu thông tin dịch vụ.");
            dv.TenDV = (dv.TenDV ?? "").Trim();
            if (dv.TenDV.Length == 0) throw new NghiepVuException("Tên dịch vụ không được để trống.");
            if (dv.TenDV.Length > 100) throw new NghiepVuException("Tên dịch vụ tối đa 100 ký tự.");
            if (Array.IndexOf(LoaiDichVu.TatCa, dv.LoaiDV) < 0)
                throw new NghiepVuException("Loại dịch vụ phải là: " + string.Join(", ", LoaiDichVu.TatCa));
            if (dv.DonGia <= 0) throw new NghiepVuException("Đơn giá phải lớn hơn 0.");
            if (dv.TonKho < 0) throw new NghiepVuException("Tồn kho không được âm.");
        }
    }
}
