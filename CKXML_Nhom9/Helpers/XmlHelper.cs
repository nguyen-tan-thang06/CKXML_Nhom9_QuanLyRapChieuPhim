using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Schema;

namespace CKXML_Nhom9.Helpers
{
    // Lớp hỗ trợ thao tác với file XML: đọc, ghi, tìm kiếm, validate XSD
    public static class XmlHelper
    {
        // Lấy đường dẫn file trong thư mục Data hoặc Xslt
        public static string LayDuongDan(string tenFile, string thuMuc = "Data")
        {
            if (Path.IsPathRooted(tenFile))
                return tenFile;
            string duongDan = Path.Combine(Application.StartupPath, thuMuc);
            if (!Directory.Exists(duongDan))
                Directory.CreateDirectory(duongDan);
            return Path.Combine(duongDan, tenFile);
        }

        // Xử lý ký tự đặc biệt khi tạo XPath để tránh lỗi
        public static string XuLyKyTuDacBiet(string value)
        {
            if (value == null)
                return "''";

            // Nếu không chứa dấu nháy đơn thì bọc trong '...'
            if (!value.Contains("'"))
                return "'" + value + "'";

            // Nếu chứa nháy đơn nhưng không chứa nháy kép thì bọc trong "..."
            if (!value.Contains("\""))
                return "\"" + value + "\"";

            // Nếu chứa cả hai thì dùng hàm concat() của XPath
            string[] parts = value.Split('\'');
            StringBuilder sb = new StringBuilder("concat(");
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0)
                    sb.Append(", \"'\", ");
                sb.Append("'").Append(parts[i]).Append("'");
            }
            sb.Append(")");
            return sb.ToString();
        }

        // Bộ chữ cái tiếng Việt dùng cho tìm kiếm không phân biệt hoa thường
        private const string CHU_HOA = "ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẠẢÃÂẦẤẬẨẪĂẰẮẶẲẴÈÉẸẺẼÊỀẾỆỂỄÌÍỊỈĨÒÓỌỎÕÔỒỐỘỔỖƠỜỚỢỞỠÙÚỤỦŨƯỪỨỰỬỮỲÝỴỶỸĐ";
        private const string CHU_THUONG = "abcdefghijklmnopqrstuvwxyzàáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ";

        // Tạo biểu thức XPath tìm kiếm không phân biệt hoa thường (hỗ trợ tiếng Việt)
        public static string TaoBieuThucTimKiem(string tenTruong, string tuKhoa)
        {
            string tuKhoaThuong = (tuKhoa ?? string.Empty).Trim().ToLowerInvariant();
            string escaped = XuLyKyTuDacBiet(tuKhoaThuong);
            return $"contains(translate({tenTruong}, '{CHU_HOA}', '{CHU_THUONG}'), {escaped})";
        }

        // Mã hóa mật khẩu bằng SHA256
        public static string MaHoaMatKhau(string matKhau)
        {
            if (matKhau == null)
                matKhau = string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(matKhau);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder(64);
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        // Đọc file XML thành XmlDocument
        public static XmlDocument DocFileXML(string tenFile)
        {
            string duongDan = LayDuongDan(tenFile);
            if (!File.Exists(duongDan))
                throw new FileNotFoundException("Không tìm thấy file XML: " + duongDan);

            XmlDocument doc = new XmlDocument();
            doc.Load(duongDan);
            return doc;
        }

        // Đọc toàn bộ dữ liệu XML vào DataTable
        public static DataTable DocDuLieu(string tenFile)
        {
            XmlDocument doc = DocFileXML(tenFile);
            if (doc.DocumentElement == null)
                return new DataTable();

            return ChuyenThanhDataTable(doc.DocumentElement.ChildNodes, doc.DocumentElement.Name);
        }

        // Chuyển danh sách XmlNode thành DataTable
        public static DataTable ChuyenThanhDataTable(XmlNodeList? nodeList, string tenBang = "DuLieu")
        {
            DataTable dt = new DataTable(tenBang);
            if (nodeList == null || nodeList.Count == 0)
                return dt;

            // Tạo các cột từ thẻ con của bản ghi đầu tiên là Element
            XmlNode? firstRecord = null;
            foreach (XmlNode node in nodeList)
            {
                if (node.NodeType == XmlNodeType.Element)
                {
                    firstRecord = node;
                    break;
                }
            }

            if (firstRecord == null)
                return dt;

            foreach (XmlNode child in firstRecord.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element && !dt.Columns.Contains(child.Name))
                {
                    dt.Columns.Add(child.Name, typeof(string));
                }
            }

            // Đổ dữ liệu từng dòng
            foreach (XmlNode record in nodeList)
            {
                if (record.NodeType != XmlNodeType.Element)
                    continue;

                DataRow row = dt.NewRow();
                foreach (XmlNode field in record.ChildNodes)
                {
                    if (field.NodeType == XmlNodeType.Element)
                    {
                        if (!dt.Columns.Contains(field.Name))
                            dt.Columns.Add(field.Name, typeof(string));

                        row[field.Name] = field.InnerText;
                    }
                }
                dt.Rows.Add(row);
            }

            return dt;
        }

        // Tìm kiếm theo biểu thức XPath và trả về DataTable
        public static DataTable TimKiem(string tenFile, string bieuThucXPath)
        {
            XmlDocument doc = DocFileXML(tenFile);
            XmlNodeList? nodes = doc.SelectNodes(bieuThucXPath);
            return ChuyenThanhDataTable(nodes, doc.DocumentElement?.Name ?? "KetQua");
        }

        // Kiểm tra xem giá trị có bị trùng trong file XML không
        public static bool KiemTraTrung(string tenFile, string tenTheBanGhi, string tenCot, string giaTri)
        {
            XmlDocument doc = DocFileXML(tenFile);
            string xpath = $"//{tenTheBanGhi}[{tenCot}={XuLyKyTuDacBiet(giaTri)}]";
            XmlNode? node = doc.SelectSingleNode(xpath);
            return node != null;
        }

        // Kiểm tra node có tồn tại theo XPath không
        public static bool KiemTraTonTai(string tenFile, string bieuThucXPath)
        {
            XmlDocument doc = DocFileXML(tenFile);
            XmlNode? node = doc.SelectSingleNode(bieuThucXPath);
            return node != null;
        }

        // Lấy giá trị của node đầu tiên khớp XPath
        public static string LayGiaTri(string tenFile, string bieuThucXPath)
        {
            XmlDocument doc = DocFileXML(tenFile);
            XmlNode? node = doc.SelectSingleNode(bieuThucXPath);
            return node != null ? node.InnerText : string.Empty;
        }

        // Tạo mã tự động (ví dụ: P001, P002...)
        public static string TaoMaTuDong(string tienTo, string tenFile, string tenCot, int doDaiSo = 3)
        {
            XmlDocument doc = DocFileXML(tenFile);
            XmlNodeList? nodes = doc.SelectNodes($"//{tenCot}");

            int soLonNhat = 0;
            int doDai = doDaiSo;

            if (nodes != null && nodes.Count > 0)
            {
                foreach (XmlNode node in nodes)
                {
                    string ma = node.InnerText.Trim();
                    if (ma.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase))
                    {
                        string phanSo = ma.Substring(tienTo.Length);
                        if (phanSo.Length > 0 && int.TryParse(phanSo, out int so))
                        {
                            if (phanSo.Length > doDai || soLonNhat == 0)
                                doDai = phanSo.Length;
                            if (so > soLonNhat)
                                soLonNhat = so;
                        }
                    }
                }
            }
            else
            {
                if (string.Equals(tienTo, "PC", StringComparison.OrdinalIgnoreCase))
                    doDai = 2;
                else if (string.Equals(tienTo, "V", StringComparison.OrdinalIgnoreCase))
                    doDai = 4;
                else
                    doDai = 3;
            }

            int maMoi = soLonNhat + 1;
            return tienTo + maMoi.ToString(new string('0', doDai));
        }

        // Thứ tự thẻ XML chuẩn theo XSD
        private static readonly Dictionary<string, string[]> ThuTuThe = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "TaiKhoan", new[] { "tenDangNhap", "matKhau", "quyenHan", "maNV" } },
            { "NhanVien", new[] { "maNV", "hoTen", "gioiTinh", "ngaySinh", "diaChi", "soDienThoai", "chucVu" } },
            { "Phim", new[] { "maPhim", "tenPhim", "theLoai", "thoiLuong", "daoDien", "apPhich" } },
            { "PhongChieu", new[] { "maPhong", "tenPhong", "soHang", "soCot", "tongSoGhe" } },
            { "SuatChieu", new[] { "maSuat", "maPhim", "maPhong", "ngayChieu", "gioBatDau", "giaVe" } },
            { "Ve", new[] { "maVe", "maSuat", "maNV", "viTriGhe", "giaVe", "ngayBan" } }
        };

        // Thêm bản ghi mới vào file XML
        public static void Them(string tenFile, string tenTheBanGhi, Dictionary<string, string> duLieu)
        {
            XmlDocument doc = DocFileXML(tenFile);
            if (doc.DocumentElement == null)
                throw new InvalidOperationException("File XML không có phần tử gốc.");

            XmlElement newElement = doc.CreateElement(tenTheBanGhi);

            if (ThuTuThe.TryGetValue(tenTheBanGhi, out string[]? thuTu))
            {
                // Ghi các thẻ theo đúng thứ tự đặc tả XSD
                foreach (string tenThe in thuTu)
                {
                    if (duLieu.TryGetValue(tenThe, out string? giaTri))
                    {
                        XmlElement child = doc.CreateElement(tenThe);
                        child.InnerText = giaTri ?? string.Empty;
                        newElement.AppendChild(child);
                    }
                }
            }
            else
            {
                foreach (KeyValuePair<string, string> kvp in duLieu)
                {
                    XmlElement child = doc.CreateElement(kvp.Key);
                    child.InnerText = kvp.Value ?? string.Empty;
                    newElement.AppendChild(child);
                }
            }

            doc.DocumentElement.AppendChild(newElement);
            LuuVaKiemTra(doc, tenFile);
            DongBoSqlSauKhiLuu(() => DatabaseHelper.ThemBanGhi(tenTheBanGhi, duLieu));
        }

        // Sửa bản ghi trong file XML
        public static bool Sua(string tenFile, string tenTheBanGhi, string tenCotKhoa, string giaTriKhoa, Dictionary<string, string> duLieuMoi)
        {
            XmlDocument doc = DocFileXML(tenFile);
            string xpath = $"//{tenTheBanGhi}[{tenCotKhoa}={XuLyKyTuDacBiet(giaTriKhoa)}]";
            XmlNode? recordNode = doc.SelectSingleNode(xpath);
            if (recordNode == null)
                return false;

            foreach (KeyValuePair<string, string> kvp in duLieuMoi)
            {
                XmlNode? fieldNode = recordNode.SelectSingleNode(kvp.Key);
                if (fieldNode != null)
                {
                    fieldNode.InnerText = kvp.Value ?? string.Empty;
                }
                else
                {
                    XmlElement newChild = doc.CreateElement(kvp.Key);
                    newChild.InnerText = kvp.Value ?? string.Empty;
                    recordNode.AppendChild(newChild);
                }
            }

            LuuVaKiemTra(doc, tenFile);
            DongBoSqlSauKhiLuu(() => DatabaseHelper.SuaBanGhi(tenTheBanGhi, tenCotKhoa, giaTriKhoa, duLieuMoi));
            return true;
        }

        // Xóa bản ghi trong file XML
        public static bool Xoa(string tenFile, string tenTheBanGhi, string tenCotKhoa, string giaTriKhoa)
        {
            XmlDocument doc = DocFileXML(tenFile);
            string xpath = $"//{tenTheBanGhi}[{tenCotKhoa}={XuLyKyTuDacBiet(giaTriKhoa)}]";
            XmlNode? recordNode = doc.SelectSingleNode(xpath);
            if (recordNode == null || recordNode.ParentNode == null)
                return false;

            recordNode.ParentNode.RemoveChild(recordNode);
            LuuVaKiemTra(doc, tenFile);
            DongBoSqlSauKhiLuu(() => DatabaseHelper.XoaBanGhi(tenTheBanGhi, tenCotKhoa, giaTriKhoa));
            return true;
        }

        // Đồng bộ thay đổi xuống SQL Server ngay sau khi ghi XML hợp lệ
        private static void DongBoSqlSauKhiLuu(Action thaoTacSql)
        {
            if (!DatabaseHelper.KiemTraKetNoi(out _))
                return;

            try
            {
                thaoTacSql();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đã lưu XML thành công nhưng chưa đồng bộ tức thời được lên SQL Server:\n" + ex.Message +
                    "\n\nBạn có thể dùng nút 'Cập nhật XML → SQL' ở Trang chủ để đồng bộ lại.",
                    "Cảnh báo đồng bộ SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Lưu file XML và kiểm tra XSD
        private static void LuuVaKiemTra(XmlDocument doc, string tenFileXml)
        {
            string tenFileXsd = Path.ChangeExtension(tenFileXml, ".xsd");
            string duongDanXsd = LayDuongDan(tenFileXsd);

            if (File.Exists(duongDanXsd))
            {
                List<string> loi = KiemTraXSD(doc, tenFileXsd);
                if (loi.Count > 0)
                {
                    throw new XmlSchemaValidationException(
                        "Dữ liệu không hợp lệ (" + Path.GetFileName(tenFileXsd) + "):\n- " +
                        string.Join("\n- ", loi));
                }
            }

            string duongDanXml = LayDuongDan(tenFileXml);
            doc.Save(duongDanXml);
        }

        // Kiểm tra XmlDocument với file XSD
        public static List<string> KiemTraXSD(XmlDocument doc, string tenFileXsd)
        {
            List<string> dsLoi = new List<string>();
            string duongDanXsd = LayDuongDan(tenFileXsd);

            if (!File.Exists(duongDanXsd))
            {
                dsLoi.Add("Không tìm thấy file XSD: " + duongDanXsd);
                return dsLoi;
            }

            XmlReaderSettings settings = new XmlReaderSettings();
            settings.Schemas.Add(null, duongDanXsd);
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessIdentityConstraints;
            settings.ValidationEventHandler += (sender, args) =>
            {
                dsLoi.Add(args.Message);
            };

            using (StringReader sr = new StringReader(doc.OuterXml))
            using (XmlReader reader = XmlReader.Create(sr, settings))
            {
                while (reader.Read()) { }
            }

            return dsLoi;
        }

        // Kiểm tra file XML trên đĩa với file XSD
        public static List<string> ValidateXSD(string tenFileXml, string tenFileXsd)
        {
            List<string> dsLoi = new List<string>();
            string duongDanXml = LayDuongDan(tenFileXml);
            string duongDanXsd = LayDuongDan(tenFileXsd);

            if (!File.Exists(duongDanXml))
            {
                dsLoi.Add("Không tìm thấy file XML: " + duongDanXml);
                return dsLoi;
            }

            if (!File.Exists(duongDanXsd))
            {
                dsLoi.Add("Không tìm thấy file XSD: " + duongDanXsd);
                return dsLoi;
            }

            XmlReaderSettings settings = new XmlReaderSettings();
            settings.Schemas.Add(null, duongDanXsd);
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessIdentityConstraints;
            settings.ValidationEventHandler += (sender, args) =>
            {
                dsLoi.Add($"[Dòng {args.Exception?.LineNumber}] {args.Message}");
            };

            using (XmlReader reader = XmlReader.Create(duongDanXml, settings))
            {
                while (reader.Read()) { }
            }

            return dsLoi;
        }

        // Đọc danh sách khóa chính vào HashSet để kiểm tra nhanh
        public static HashSet<string> DocDanhSachKhoa(string tenFile, string tenTheBanGhi, string tenCotKhoa)
        {
            HashSet<string> tapKhoa = new HashSet<string>(StringComparer.Ordinal);
            XmlDocument doc = DocFileXML(tenFile);
            XmlNodeList? nodes = doc.SelectNodes($"//{tenTheBanGhi}/{tenCotKhoa}");
            if (nodes != null)
            {
                foreach (XmlNode node in nodes)
                {
                    string giaTri = node.InnerText.Trim();
                    if (!string.IsNullOrEmpty(giaTri))
                    {
                        tapKhoa.Add(giaTri);
                    }
                }
            }
            return tapKhoa;
        }

        // Kiểm tra toàn vẹn khóa ngoại giữa các bảng
        public static List<string> KiemTraKhoaNgoai()
        {
            List<string> dsLoi = new List<string>();

            HashSet<string> dsMaNV = DocDanhSachKhoa("NhanVien.xml", "NhanVien", "maNV");
            HashSet<string> dsMaPhim = DocDanhSachKhoa("Phim.xml", "Phim", "maPhim");
            HashSet<string> dsMaPhong = DocDanhSachKhoa("PhongChieu.xml", "PhongChieu", "maPhong");
            HashSet<string> dsMaSuat = DocDanhSachKhoa("SuatChieu.xml", "SuatChieu", "maSuat");

            XmlDocument docTaiKhoan = DocFileXML("TaiKhoan.xml");
            XmlNodeList? listTaiKhoan = docTaiKhoan.SelectNodes("//TaiKhoan");
            if (listTaiKhoan != null)
            {
                foreach (XmlNode tk in listTaiKhoan)
                {
                    string tenDN = tk.SelectSingleNode("tenDangNhap")?.InnerText.Trim() ?? "(rỗng)";
                    string maNV = tk.SelectSingleNode("maNV")?.InnerText.Trim() ?? string.Empty;
                    if (!dsMaNV.Contains(maNV))
                    {
                        dsLoi.Add($"TaiKhoan [tenDangNhap={tenDN}] trỏ tới maNV='{maNV}' không tồn tại trong NhanVien.xml");
                    }
                }
            }

            XmlDocument docSuatChieu = DocFileXML("SuatChieu.xml");
            XmlNodeList? listSuatChieu = docSuatChieu.SelectNodes("//SuatChieu");
            if (listSuatChieu != null)
            {
                foreach (XmlNode sc in listSuatChieu)
                {
                    string maSuat = sc.SelectSingleNode("maSuat")?.InnerText.Trim() ?? "(rỗng)";
                    string maPhim = sc.SelectSingleNode("maPhim")?.InnerText.Trim() ?? string.Empty;
                    string maPhong = sc.SelectSingleNode("maPhong")?.InnerText.Trim() ?? string.Empty;

                    if (!dsMaPhim.Contains(maPhim))
                    {
                        dsLoi.Add($"SuatChieu [maSuat={maSuat}] trỏ tới maPhim='{maPhim}' không tồn tại trong Phim.xml");
                    }
                    if (!dsMaPhong.Contains(maPhong))
                    {
                        dsLoi.Add($"SuatChieu [maSuat={maSuat}] trỏ tới maPhong='{maPhong}' không tồn tại trong PhongChieu.xml");
                    }
                }
            }

            XmlDocument docVe = DocFileXML("Ve.xml");
            XmlNodeList? listVe = docVe.SelectNodes("//Ve");
            if (listVe != null)
            {
                foreach (XmlNode ve in listVe)
                {
                    string maVe = ve.SelectSingleNode("maVe")?.InnerText.Trim() ?? "(rỗng)";
                    string maSuat = ve.SelectSingleNode("maSuat")?.InnerText.Trim() ?? string.Empty;
                    string maNV = ve.SelectSingleNode("maNV")?.InnerText.Trim() ?? string.Empty;

                    if (!dsMaSuat.Contains(maSuat))
                    {
                        dsLoi.Add($"Ve [maVe={maVe}] trỏ tới maSuat='{maSuat}' không tồn tại trong SuatChieu.xml");
                    }
                    if (!dsMaNV.Contains(maNV))
                    {
                        dsLoi.Add($"Ve [maVe={maVe}] trỏ tới maNV='{maNV}' không tồn tại trong NhanVien.xml");
                    }
                }
            }

            return dsLoi;
        }
    }
}

