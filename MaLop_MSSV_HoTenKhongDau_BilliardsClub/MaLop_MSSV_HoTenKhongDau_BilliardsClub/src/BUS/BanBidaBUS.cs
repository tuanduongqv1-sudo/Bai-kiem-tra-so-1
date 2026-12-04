using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _banDAL = new BanBidaDAL();

        public List<BanBidaDTO> LayDanhSachBan()
        {
            return _banDAL.GetAll();
        }

        public BanBidaDTO LayBan(int maBan)
        {
            return _banDAL.GetById(maBan);
        }

        public List<BanBidaDTO> LayBanTrong()
        {
            return _banDAL.GetBanTrong();
        }

        /// <summary>Chuyển bàn sang / ra khỏi trạng thái "Bảo trì". Không cho phép khi bàn đang có khách.</summary>
        public void DatBaoTri(BanBidaDTO ban, bool baoTri)
        {
            if (ban == null) throw new NghiepVuException("Vui lòng chọn bàn.");
            if (ban.LaDangChoi) throw new NghiepVuException("Bàn đang có khách chơi, không thể chuyển trạng thái bảo trì.");

            string cu = baoTri ? TrangThaiBan.Trong : TrangThaiBan.BaoTri;
            string moi = baoTri ? TrangThaiBan.BaoTri : TrangThaiBan.Trong;
            if (!_banDAL.DoiTrangThai(ban.MaBan, cu, moi))
                throw new NghiepVuException("Trạng thái bàn đã thay đổi, vui lòng tải lại sơ đồ bàn.");
        }

        /// <summary>Giờ của SQL Server - GUI dùng để tính độ lệch đồng hồ máy trạm.</summary>
        public DateTime LayGioServer()
        {
            return DBConnection.GetServerTime();
        }
    }
}
