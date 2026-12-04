using System;
using System.Windows.Forms;

namespace GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Lưới an toàn: mọi lỗi chưa bắt trên luồng giao diện đều được thông báo, không làm sập ứng dụng
            Application.ThreadException += (s, e) => ThongBao.Loi(e.Exception);

            Application.Run(new frmMain());
        }
    }
}
