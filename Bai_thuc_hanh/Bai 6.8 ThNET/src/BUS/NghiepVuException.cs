using System;

namespace BUS
{
    /// <summary>
    /// Lỗi nghiệp vụ / validate: thông điệp thân thiện, GUI hiển thị trực tiếp cho người dùng.
    /// Các lỗi khác (mất kết nối, lỗi SQL...) GUI sẽ báo là lỗi hệ thống.
    /// </summary>
    public class NghiepVuException : Exception
    {
        public NghiepVuException(string message) : base(message) { }
        public NghiepVuException(string message, Exception inner) : base(message, inner) { }
    }
}
