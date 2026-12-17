using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Data.SqlClient;

namespace CKXML_Nhom9.Helpers
{
    /// <summary>
    /// Quản lý kết nối SQL Server (QLRapChieuPhim) và đồng bộ 2 chiều SQL Server ↔ XML.
    /// Mọi câu lệnh SQL đều dùng SqlParameter và whitelist tên bảng/cột để chống SQL Injection.
    /// </summary>
    public static class DatabaseHelper
    {
        private sealed class CauHinhBang
        {
            public string TenBang { get; init; } = string.Empty;
            public string FileXml { get; init; } = string.Empty;
            public string TheGoc { get; init; } = string.Empty;
            public string TheBanGhi { get; init; } = string.Empty;
            public string KhoaChinh { get; init; } = string.Empty;
            public string[] CotXuatXml { get; init; } = Array.Empty<string>();
            public string[] CotGhiSql { get; init; } = Array.Empty<string>();
        }

        // Thứ tự cha -> con theo ràng buộc khóa ngoại
        private static readonly CauHinhBang[] DanhSachBang = new[]
        {
            new CauHinhBang
            {
                TenBang = "NhanVien",
                FileXml = "NhanVien.xml",
                TheGoc = "DanhSachNhanVien",
                TheBanGhi = "NhanVien",
                KhoaChinh = "maNV",
                CotXuatXml = new[] { "maNV", "hoTen", "gioiTinh", "ngaySinh", "diaChi", "soDienThoai", "chucVu" },
                CotGhiSql  = new[] { "maNV", "hoTen", "gioiTinh", "ngaySinh", "diaChi", "soDienThoai", "chucVu" }
            },
            new CauHinhBang
            {
                TenBang = "TaiKhoan",
                FileXml = "TaiKhoan.xml",
                TheGoc = "DanhSachTaiKhoan",
                TheBanGhi = "TaiKhoan",
                KhoaChinh = "tenDangNhap",
                CotXuatXml = new[] { "tenDangNhap", "matKhau", "quyenHan", "maNV" },
                CotGhiSql  = new[] { "tenDangNhap", "matKhau", "quyenHan", "maNV" }
            },
            new CauHinhBang
            {
                TenBang = "Phim",
                FileXml = "Phim.xml",
                TheGoc = "DanhSachPhim",
                TheBanGhi = "Phim",
                KhoaChinh = "maPhim",
                CotXuatXml = new[] { "maPhim", "tenPhim", "theLoai", "thoiLuong", "daoDien", "apPhich" },
                CotGhiSql  = new[] { "maPhim", "tenPhim", "theLoai", "thoiLuong", "daoDien", "apPhich" }
            },
            new CauHinhBang
            {
                TenBang = "PhongChieu",
                FileXml = "PhongChieu.xml",
                TheGoc = "DanhSachPhongChieu",
                TheBanGhi = "PhongChieu",
                KhoaChinh = "maPhong",
                CotXuatXml = new[] { "maPhong", "tenPhong", "soHang", "soCot", "tongSoGhe" },
                // Bỏ qua tongSoGhe vì là cột tính toán (PERSISTED) trong SQL Server
                CotGhiSql  = new[] { "maPhong", "tenPhong", "soHang", "soCot" }
            },
            new CauHinhBang
            {
                TenBang = "SuatChieu",
                FileXml = "SuatChieu.xml",
                TheGoc = "DanhSachSuatChieu",
                TheBanGhi = "SuatChieu",
                KhoaChinh = "maSuat",
                CotXuatXml = new[] { "maSuat", "maPhim", "maPhong", "ngayChieu", "gioBatDau", "giaVe" },
                CotGhiSql  = new[] { "maSuat", "maPhim", "maPhong", "ngayChieu", "gioBatDau", "giaVe" }
            },
            new CauHinhBang
            {
                TenBang = "Ve",
                FileXml = "Ve.xml",
                TheGoc = "DanhSachVe",
                TheBanGhi = "Ve",
                KhoaChinh = "maVe",
                CotXuatXml = new[] { "maVe", "maSuat", "maNV", "viTriGhe", "giaVe", "ngayBan" },
                CotGhiSql  = new[] { "maVe", "maSuat", "maNV", "viTriGhe", "giaVe", "ngayBan" }
            }
        };

        private static readonly Dictionary<string, CauHinhBang> MapBang =
            DanhSachBang.ToDictionary(b => b.TenBang, StringComparer.OrdinalIgnoreCase);

        private static readonly string[] DanhSachServerThu = new[]
        {
            @".\NGUYENTANTHANG",
            @".\SQLEXPRESS",
            @".\SQLEXPRESS02",
            @"(localdb)\MSSQLLocalDB",
            @"."
        };

        private static string? _chuoiKetNoiHienTai;
        private static bool _daThuKetNoi;

        public static bool DaKetNoi => !string.IsNullOrEmpty(_chuoiKetNoiHienTai);
        public static string TenServerHienTai { get; private set; } = string.Empty;

        /// <summary>
        /// Kiểm tra và tự động dò chuỗi kết nối SQL Server tới CSDL QLRapChieuPhim.
        /// Ưu tiên đọc từ Data/dbconfig.txt, nếu không kết nối được sẽ thử các instance cục bộ phổ biến.
        /// </summary>
        public static bool KiemTraKetNoi(out string thongBao, bool buocThuLai = false)
        {
            if (!buocThuLai && _daThuKetNoi)
            {
                thongBao = DaKetNoi
                    ? $"Đã kết nối SQL Server ({TenServerHienTai} / QLRapChieuPhim)."
                    : "Chưa kết nối được SQL Server (đang chạy chế độ XML cục bộ).";
                return DaKetNoi;
            }

            _daThuKetNoi = true;
            _chuoiKetNoiHienTai = null;
            TenServerHienTai = string.Empty;

            List<string> dsChuoiThu = new List<string>();

            // 1. Ưu tiên chuỗi kết nối trong Data/dbconfig.txt
            string? cauHinhFile = DocChuoiKetNoiTuFile();
            if (!string.IsNullOrWhiteSpace(cauHinhFile))
                dsChuoiThu.Add(cauHinhFile);

            // 2. Các SQL Server instance mặc định trên máy Windows
            foreach (string server in DanhSachServerThu)
            {
                string connStr = $"Data Source={server};Initial Catalog=QLRapChieuPhim;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;";
                if (!dsChuoiThu.Any(s => string.Equals(s, connStr, StringComparison.OrdinalIgnoreCase)))
                    dsChuoiThu.Add(connStr);
            }

            string loiCuoi = string.Empty;
            foreach (string connStr in dsChuoiThu)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        _chuoiKetNoiHienTai = connStr;
                        TenServerHienTai = conn.DataSource;
                        thongBao = $"Đã kết nối SQL Server ({conn.DataSource} / {conn.Database}).";
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    loiCuoi = ex.Message;
                }
            }

            thongBao = "Không kết nối được SQL Server QLRapChieuPhim. Chi tiết: " + loiCuoi;
            return false;
        }

        private static string? DocChuoiKetNoiTuFile()
        {
            try
            {
                string duongDan = XmlHelper.LayDuongDan("dbconfig.txt");
                if (!File.Exists(duongDan))
                    return null;

                foreach (string rawLine in File.ReadAllLines(duongDan, Encoding.UTF8))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#") || line.StartsWith("//"))
                        continue;
                    return line;
                }
            }
            catch
            {
                // Bỏ qua lỗi đọc file cấu hình để chuyển sang tự động dò
            }
            return null;
        }

        private static SqlConnection MoKetNoi()
        {
            if (string.IsNullOrEmpty(_chuoiKetNoiHienTai))
            {
                if (!KiemTraKetNoi(out string loi, buocThuLai: true))
                    throw new InvalidOperationException(loi);
            }

            SqlConnection conn = new SqlConnection(_chuoiKetNoiHienTai!);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Đồng bộ toàn bộ 6 bảng từ SQL Server (QLRapChieuPhim) ra 6 file XML chuẩn XSD trong thư mục Data.
        /// </summary>
        public static bool DongBoSqlSangXml(out string thongBao)
        {
            if (!KiemTraKetNoi(out string loiKetNoi, buocThuLai: true))
            {
                thongBao = loiKetNoi;
                return false;
            }

            try
            {
                int tongBanGhi = 0;
                List<string> chiTiet = new List<string>();

                using (SqlConnection conn = MoKetNoi())
                {
                    foreach (CauHinhBang bang in DanhSachBang)
                    {
                        string cotSelect = string.Join(", ", bang.CotXuatXml.Select(c => $"[{c}]"));
                        string sql = $"SELECT {cotSelect} FROM dbo.[{bang.TenBang}] ORDER BY [{bang.KhoaChinh}]";

                        XmlDocument doc = new XmlDocument();
                        XmlDeclaration decl = doc.CreateXmlDeclaration("1.0", "utf-8", null);
                        doc.AppendChild(decl);
                        XmlElement root = doc.CreateElement(bang.TheGoc);
                        doc.AppendChild(root);

                        int dem = 0;
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                XmlElement rec = doc.CreateElement(bang.TheBanGhi);
                                for (int i = 0; i < bang.CotXuatXml.Length; i++)
                                {
                                    string tenCot = bang.CotXuatXml[i];
                                    object val = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                                    XmlElement child = doc.CreateElement(tenCot);
                                    child.InnerText = DinhDangGiaTriXml(tenCot, val);
                                    rec.AppendChild(child);
                                }
                                root.AppendChild(rec);
                                dem++;
                            }
                        }

                        // Kiểm tra XSD trước khi lưu xuống đĩa
                        string fileXsd = Path.ChangeExtension(bang.FileXml, ".xsd");
                        string duongDanXsd = XmlHelper.LayDuongDan(fileXsd);
                        if (File.Exists(duongDanXsd))
                        {
                            List<string> dsLoi = XmlHelper.KiemTraXSD(doc, fileXsd);
                            if (dsLoi.Count > 0)
                            {
                                throw new XmlSchemaValidationException(
                                    $"Bảng {bang.TenBang} không khớp {fileXsd}:\n- " + string.Join("\n- ", dsLoi));
                            }
                        }

                        doc.Save(XmlHelper.LayDuongDan(bang.FileXml));
                        tongBanGhi += dem;
                        chiTiet.Add($"{bang.TenBang}: {dem}");
                    }
                }

                thongBao = $"Tải dữ liệu SQL Server ({TenServerHienTai}) → XML thành công ({tongBanGhi} bản ghi).\n" +
                           string.Join("  |  ", chiTiet);
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi đồng bộ SQL → XML: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Đồng bộ toàn bộ 6 file XML lên SQL Server (QLRapChieuPhim) trong 1 Transaction an toàn.
        /// </summary>
        public static bool DongBoXmlSangSql(out string thongBao)
        {
            if (!KiemTraKetNoi(out string loiKetNoi, buocThuLai: true))
            {
                thongBao = loiKetNoi;
                return false;
            }

            // Kiểm tra toàn vẹn khóa ngoại XML trước khi đẩy lên SQL
            List<string> loiFK = XmlHelper.KiemTraKhoaNgoai();
            if (loiFK.Count > 0)
            {
                thongBao = "Dữ liệu XML đang vi phạm khóa ngoại, không thể cập nhật SQL:\n- " + string.Join("\n- ", loiFK);
                return false;
            }

            try
            {
                int tongBanGhi = 0;
                List<string> chiTiet = new List<string>();

                using (SqlConnection conn = MoKetNoi())
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Xóa bảng con trước -> cha sau
                        for (int i = DanhSachBang.Length - 1; i >= 0; i--)
                        {
                            using (SqlCommand delCmd = new SqlCommand($"DELETE FROM dbo.[{DanhSachBang[i].TenBang}]", conn, tran))
                            {
                                delCmd.ExecuteNonQuery();
                            }
                        }

                        // 2. Chèn bảng cha trước -> con sau bằng câu lệnh có tham số
                        foreach (CauHinhBang bang in DanhSachBang)
                        {
                            XmlDocument doc = XmlHelper.DocFileXML(bang.FileXml);
                            XmlNodeList? nodes = doc.SelectNodes($"//{bang.TheBanGhi}");
                            int dem = 0;

                            if (nodes != null)
                            {
                                string cotSql = string.Join(", ", bang.CotGhiSql.Select(c => $"[{c}]"));
                                string paramSql = string.Join(", ", bang.CotGhiSql.Select(c => $"@{c}"));
                                string insertSql = $"INSERT INTO dbo.[{bang.TenBang}] ({cotSql}) VALUES ({paramSql})";

                                foreach (XmlNode node in nodes)
                                {
                                    using (SqlCommand insCmd = new SqlCommand(insertSql, conn, tran))
                                    {
                                        foreach (string cot in bang.CotGhiSql)
                                        {
                                            string giaTri = node.SelectSingleNode(cot)?.InnerText.Trim() ?? string.Empty;
                                            insCmd.Parameters.AddWithValue("@" + cot, ChuyenGiaTriSql(cot, giaTri));
                                        }
                                        insCmd.ExecuteNonQuery();
                                        dem++;
                                    }
                                }
                            }

                            tongBanGhi += dem;
                            chiTiet.Add($"{bang.TenBang}: {dem}");
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }

                thongBao = $"Cập nhật dữ liệu XML → SQL Server ({TenServerHienTai}) thành công ({tongBanGhi} bản ghi).\n" +
                           string.Join("  |  ", chiTiet);
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi đồng bộ XML → SQL: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Đồng bộ tức thời lệnh Thêm 1 bản ghi vào SQL Server (gọi sau khi XmlHelper.Them thành công).
        /// </summary>
        public static void ThemBanGhi(string tenBang, Dictionary<string, string> duLieu)
        {
            if (!MapBang.TryGetValue(tenBang, out CauHinhBang? bang))
                return;
            if (!KiemTraKetNoi(out _))
                return;

            using (SqlConnection conn = MoKetNoi())
            {
                string cotSql = string.Join(", ", bang.CotGhiSql.Select(c => $"[{c}]"));
                string paramSql = string.Join(", ", bang.CotGhiSql.Select(c => $"@{c}"));
                string sql = $"INSERT INTO dbo.[{bang.TenBang}] ({cotSql}) VALUES ({paramSql})";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    foreach (string cot in bang.CotGhiSql)
                    {
                        duLieu.TryGetValue(cot, out string? giaTri);
                        cmd.Parameters.AddWithValue("@" + cot, ChuyenGiaTriSql(cot, giaTri ?? string.Empty));
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Đồng bộ tức thời lệnh Sửa 1 bản ghi vào SQL Server (gọi sau khi XmlHelper.Sua thành công).
        /// </summary>
        public static void SuaBanGhi(string tenBang, string tenCotKhoa, string giaTriKhoa, Dictionary<string, string> duLieuMoi)
        {
            if (!MapBang.TryGetValue(tenBang, out CauHinhBang? bang))
                return;
            if (!string.Equals(tenCotKhoa, bang.KhoaChinh, StringComparison.OrdinalIgnoreCase))
                return;
            if (!KiemTraKetNoi(out _))
                return;

            List<string> cotCapNhat = bang.CotGhiSql
                .Where(c => !string.Equals(c, bang.KhoaChinh, StringComparison.OrdinalIgnoreCase) && duLieuMoi.ContainsKey(c))
                .ToList();

            if (cotCapNhat.Count == 0)
                return;

            using (SqlConnection conn = MoKetNoi())
            {
                string setClause = string.Join(", ", cotCapNhat.Select(c => $"[{c}] = @{c}"));
                string sql = $"UPDATE dbo.[{bang.TenBang}] SET {setClause} WHERE [{bang.KhoaChinh}] = @__khoaChinh";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    foreach (string cot in cotCapNhat)
                    {
                        cmd.Parameters.AddWithValue("@" + cot, ChuyenGiaTriSql(cot, duLieuMoi[cot] ?? string.Empty));
                    }
                    cmd.Parameters.AddWithValue("@__khoaChinh", ChuyenGiaTriSql(bang.KhoaChinh, giaTriKhoa));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Đồng bộ tức thời lệnh Xóa 1 bản ghi vào SQL Server (gọi sau khi XmlHelper.Xoa thành công).
        /// </summary>
        public static void XoaBanGhi(string tenBang, string tenCotKhoa, string giaTriKhoa)
        {
            if (!MapBang.TryGetValue(tenBang, out CauHinhBang? bang))
                return;
            if (!string.Equals(tenCotKhoa, bang.KhoaChinh, StringComparison.OrdinalIgnoreCase))
                return;
            if (!KiemTraKetNoi(out _))
                return;

            using (SqlConnection conn = MoKetNoi())
            {
                string sql = $"DELETE FROM dbo.[{bang.TenBang}] WHERE [{bang.KhoaChinh}] = @__khoaChinh";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@__khoaChinh", ChuyenGiaTriSql(bang.KhoaChinh, giaTriKhoa));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Đồng bộ danh sách vé vừa bán trong 1 Transaction vào bảng Ve của SQL Server.
        /// </summary>
        public static void ThemNhieuVe(List<Dictionary<string, string>> dsVe)
        {
            if (dsVe == null || dsVe.Count == 0)
                return;
            if (!KiemTraKetNoi(out _))
                return;

            CauHinhBang bang = MapBang["Ve"];
            string cotSql = string.Join(", ", bang.CotGhiSql.Select(c => $"[{c}]"));
            string paramSql = string.Join(", ", bang.CotGhiSql.Select(c => $"@{c}"));
            string sql = $"INSERT INTO dbo.[Ve] ({cotSql}) VALUES ({paramSql})";

            using (SqlConnection conn = MoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    foreach (Dictionary<string, string> ve in dsVe)
                    {
                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            foreach (string cot in bang.CotGhiSql)
                            {
                                ve.TryGetValue(cot, out string? giaTri);
                                cmd.Parameters.AddWithValue("@" + cot, ChuyenGiaTriSql(cot, giaTri ?? string.Empty));
                            }
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        private static string DinhDangGiaTriXml(string tenCot, object val)
        {
            if (val == null || val == DBNull.Value)
                return string.Empty;

            if (val is DateTime dt)
            {
                if (string.Equals(tenCot, "ngayBan", StringComparison.OrdinalIgnoreCase))
                    return dt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                return dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            if (val is TimeSpan ts)
                return ts.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);

            if (val is decimal dec)
                return dec.ToString("0", CultureInfo.InvariantCulture);

            return Convert.ToString(val, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static object ChuyenGiaTriSql(string tenCot, string giaTri)
        {
            string s = (giaTri ?? string.Empty).Trim();

            switch (tenCot.ToLowerInvariant())
            {
                case "quyenhan":
                case "thoiluong":
                case "sohang":
                case "socot":
                    return int.Parse(s, CultureInfo.InvariantCulture);

                case "giave":
                    return decimal.Parse(s, NumberStyles.Any, CultureInfo.InvariantCulture);

                case "ngaysinh":
                case "ngaychieu":
                    if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                        return d.Date;
                    return DateTime.Parse(s, CultureInfo.InvariantCulture).Date;

                case "giobatdau":
                    return TimeSpan.Parse(s, CultureInfo.InvariantCulture);

                case "ngayban":
                    return DateTime.Parse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

                default:
                    return s;
            }
        }
    }
}
