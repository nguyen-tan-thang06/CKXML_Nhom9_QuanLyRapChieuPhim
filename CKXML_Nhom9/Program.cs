global using System.Xml;
global using System.Xml.Schema;
using CKXML_Nhom9.Forms;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9
{
    internal static class Program
    {
        /// <summary>
        ///  Điểm khởi đầu của ứng dụng, tự động tải dữ liệu từ SQL Server (nếu khả dụng) rồi chạy form Đăng nhập.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Tự động đồng bộ SQL Server -> XML khi khởi động (nếu SQL đang chạy)
            DatabaseHelper.DongBoSqlSangXml(out _);

            Application.Run(new frmDangNhap());
        }
    }
}