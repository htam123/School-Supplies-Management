using System;
using System.Windows.Forms;

namespace SalesApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 3 DÒNG NÀY SẼ GIẾT CHẾT LỖI KHÓA FILE .EXE MÃI MÃI!
            Application.ApplicationExit += (s, e) => Environment.Exit(0);

            try
            {
                Application.Run(new frmLogin());
            }
            finally
            {
                Environment.Exit(0);  // BẮT BUỘC THOÁT SẠCH
            }
        }
    }
}