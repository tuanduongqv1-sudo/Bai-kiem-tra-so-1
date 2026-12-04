using System;
using System.Configuration;
using DTO;

namespace BUS
{
    /// <summary>Đọc các tham số nghiệp vụ trong App.config (appSettings) của project GUI.</summary>
    public static class CauHinh
    {
        /// <summary>"Block15Phut" (mặc định) hoặc "TheoPhut".</summary>
        public static CheDoTinhGio CheDoTinhGio
        {
            get
            {
                string s = ConfigurationManager.AppSettings["CheDoTinhGio"];
                CheDoTinhGio kq;
                return Enum.TryParse(s, true, out kq) ? kq : CheDoTinhGio.Block15Phut;
            }
        }

        /// <summary>Ngưỡng cảnh báo sắp hết hàng (TonKho &lt;= ngưỡng). Mặc định 10.</summary>
        public static int NguongCanhBaoTonKho { get { return DocSo("NguongCanhBaoTonKho", 10); } }

        /// <summary>Mức tồn kho chuẩn muốn đạt sau khi nhập hàng (để tính số lượng đề xuất nhập). Mặc định 50.</summary>
        public static int MucTonKhoChuan { get { return DocSo("MucTonKhoChuan", 50); } }

        /// <summary>Số giờ mở cửa mỗi ngày (08h-24h = 16), dùng tính tỷ lệ khai thác bàn.</summary>
        public static int SoGioMoCuaMoiNgay { get { return DocSo("SoGioMoCuaMoiNgay", 16); } }

        private static int DocSo(string key, int macDinh)
        {
            int kq;
            return int.TryParse(ConfigurationManager.AppSettings[key], out kq) && kq > 0 ? kq : macDinh;
        }
    }
}
