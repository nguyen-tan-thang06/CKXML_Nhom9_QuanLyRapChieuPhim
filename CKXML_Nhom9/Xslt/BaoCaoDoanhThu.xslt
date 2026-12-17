<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" doctype-system="about:legacy-compat" encoding="utf-8" indent="yes" />
  <xsl:decimal-format name="vn" grouping-separator="." decimal-separator="," />

  <!-- Tham số truyền qua XsltArgumentList (giữ nguyên tên tham số) -->
  <xsl:param name="tuNgay" select="''" />
  <xsl:param name="denNgay" select="''" />
  <xsl:param name="tuNgayVN" select="$tuNgay" />
  <xsl:param name="denNgayVN" select="$denNgay" />
  <xsl:param name="ngayLap" select="''" />

  <!-- Muenchian Grouping theo Mã phim và theo Ngày bán -->
  <xsl:key name="kVeTheoPhim" match="/DuLieuTongHop/DanhSachVe/Ve" use="maPhim" />
  <xsl:key name="kVeTheoNgay" match="/DuLieuTongHop/DanhSachVe/Ve" use="ngayBanDate" />

  <xsl:template match="/">
    <xsl:variable name="dsVe" select="/DuLieuTongHop/DanhSachVe/Ve" />
    <xsl:variable name="tongSoVe" select="count($dsVe)" />
    <xsl:variable name="tongDoanhThu" select="sum($dsVe/giaVe)" />
    <xsl:variable name="giaVeTrungBinh">
      <xsl:choose>
        <xsl:when test="$tongSoVe &gt; 0">
          <xsl:value-of select="round($tongDoanhThu div $tongSoVe)" />
        </xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo Doanh Thu Rạp Chiếu Phim - Cinema XML</title>
        <style>
          * {
            box-sizing: border-box;
          }
          body {
            font-family: 'Segoe UI', -apple-system, BlinkMacSystemFont, Arial, sans-serif;
            background-color: #F7F5F0;
            color: #1C1917;
            margin: 0;
            padding: 28px 20px 44px 20px;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
          }
          .sheet {
            max-width: 1020px;
            margin: 0 auto;
            background-color: #FFFFFF;
            border: 1px solid #E5E2DC;
            border-top: 4px solid #B91C1C;
            padding: 32px 38px 28px 38px;
          }
          .masthead {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            border-bottom: 1px solid #E5E2DC;
            padding-bottom: 20px;
            margin-bottom: 24px;
          }
          .kicker {
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 1.5px;
            text-transform: uppercase;
            color: #B91C1C;
            margin-bottom: 6px;
          }
          .masthead h1 {
            font-family: Georgia, 'Times New Roman', serif;
            font-size: 26px;
            font-weight: 700;
            color: #1C1917;
            margin: 0 0 8px 0;
          }
          .period-text {
            font-size: 13.5px;
            color: #57534E;
          }
          .period-text strong {
            color: #1C1917;
          }
          .btn-print {
            background-color: #B91C1C;
            color: #FFFFFF;
            border: none;
            padding: 10px 20px;
            font-family: 'Segoe UI', sans-serif;
            font-size: 13px;
            font-weight: 700;
            border-radius: 4px;
            cursor: pointer;
          }
          .btn-print:hover {
            background-color: #991B1B;
          }

          /* 3 ô KPI Tổng quan trên cùng */
          .kpi-grid {
            display: flex;
            gap: 16px;
            margin-bottom: 28px;
          }
          .kpi-card {
            flex: 1;
            background-color: #FAF9F6;
            border: 1px solid #E5E2DC;
            padding: 16px 20px;
          }
          .kpi-card.primary {
            border-top: 3px solid #D97706;
            background-color: #FFFFFF;
          }
          .kpi-label {
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 1px;
            text-transform: uppercase;
            color: #57534E;
            margin-bottom: 8px;
          }
          .kpi-value {
            font-family: Consolas, 'Segoe UI', monospace;
            font-size: 24px;
            font-weight: 700;
            color: #1C1917;
          }
          .kpi-value.amber {
            color: #D97706;
          }
          .kpi-note {
            font-size: 12px;
            color: #57534E;
            margin-top: 4px;
          }

          /* Tiêu đề từng phân mục */
          .section-title {
            font-size: 15.5px;
            font-weight: 700;
            color: #1C1917;
            margin: 26px 0 14px 0;
            padding-left: 11px;
            border-left: 3px solid #B91C1C;
          }

          /* Biểu đồ cột ngang thuần HTML/CSS tính tỷ trọng doanh thu theo phim */
          .chart-card {
            background-color: #FAF9F6;
            border: 1px solid #E5E2DC;
            padding: 18px 22px 10px 22px;
            margin-bottom: 26px;
          }
          .chart-row {
            margin-bottom: 14px;
            page-break-inside: avoid;
            break-inside: avoid;
          }
          .chart-row-head {
            display: flex;
            justify-content: space-between;
            align-items: baseline;
            font-size: 13px;
            margin-bottom: 5px;
          }
          .chart-film {
            font-weight: 700;
            color: #1C1917;
          }
          .chart-film span {
            font-family: Consolas, 'Courier New', monospace;
            font-weight: 400;
            font-size: 12px;
            color: #57534E;
            margin-left: 6px;
          }
          .chart-figure {
            font-family: Consolas, 'Courier New', monospace;
            font-size: 13px;
            color: #1C1917;
            font-weight: 700;
          }
          .chart-share {
            color: #B91C1C;
            margin-left: 8px;
          }
          .chart-track {
            width: 100%;
            height: 12px;
            background-color: #E7E5E4;
            border-radius: 2px;
            overflow: hidden;
          }
          .chart-fill {
            height: 100%;
            background-color: #1C1917;
            border-radius: 2px;
          }
          .chart-fill.rank-1 {
            background-color: #B91C1C;
          }
          .chart-fill.rank-2 {
            background-color: #D97706;
          }

          /* Bảng chi tiết dữ liệu */
          table.report-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
          }
          table.report-table thead th {
            background-color: #F2EFE9;
            color: #1C1917;
            font-size: 11.5px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.6px;
            padding: 11px 14px;
            border-top: 1px solid #E5E2DC;
            border-bottom: 1px solid #E5E2DC;
            text-align: left;
          }
          table.report-table tbody td {
            padding: 11px 14px;
            border-bottom: 1px solid #E5E2DC;
            font-size: 13.5px;
          }
          .text-center {
            text-align: center !important;
          }
          .text-right {
            text-align: right !important;
          }
          .mono {
            font-family: Consolas, 'Courier New', monospace;
            font-weight: 700;
          }
          .total-row td {
            background-color: #FEF2F2 !important;
            border-top: 1px solid #B91C1C;
            border-bottom: 1px solid #B91C1C;
            font-weight: 700;
            color: #991B1B;
          }
          .badge-top {
            display: inline-block;
            background-color: #D97706;
            color: #FFFFFF;
            padding: 2px 9px;
            border-radius: 3px;
            font-family: Consolas, monospace;
            font-size: 11.5px;
            font-weight: 700;
            letter-spacing: 0.5px;
          }
          .badge-top.first {
            background-color: #B91C1C;
          }

          .empty-box {
            background-color: #FEF2F2;
            border: 1px solid #E5E2DC;
            border-left: 4px solid #B91C1C;
            padding: 28px;
            text-align: center;
            color: #991B1B;
            font-weight: 700;
            margin: 20px 0;
          }
          .footer {
            display: flex;
            justify-content: space-between;
            margin-top: 26px;
            padding-top: 14px;
            border-top: 1px solid #E5E2DC;
            font-size: 12px;
            color: #57534E;
          }

          @media print {
            body {
              background-color: #FFFFFF;
              padding: 0;
            }
            .sheet {
              border: none;
              border-top: 3px solid #B91C1C;
              padding: 0;
              max-width: 100%;
            }
            .no-print {
              display: none !important;
            }
          }
        </style>
      </head>
      <body>
        <div class="sheet">
          <div class="masthead">
            <div>
              <div class="kicker">CINEMA XML &#183; BÁO CÁO QUẢN TRỊ DOANH THU</div>
              <h1>Báo cáo tổng hợp doanh thu bán vé</h1>
              <div class="period-text">
                Kỳ thống kê: Từ ngày <strong><xsl:value-of select="$tuNgayVN" /></strong>
                đến ngày <strong><xsl:value-of select="$denNgayVN" /></strong>
              </div>
            </div>
            <div class="no-print">
              <button class="btn-print" onclick="window.print()">In báo cáo</button>
            </div>
          </div>

          <xsl:choose>
            <xsl:when test="$tongSoVe &gt; 0">
              <!-- 3 Ô KPI Tổng quan: Tổng doanh thu, Tổng số vé bán ra, Giá vé trung bình -->
              <div class="kpi-grid">
                <div class="kpi-card primary">
                  <div class="kpi-label">Tổng doanh thu</div>
                  <div class="kpi-value amber">
                    <xsl:value-of select="format-number($tongDoanhThu, '#.##0', 'vn')" /> đ
                  </div>
                  <div class="kpi-note">Tổng giá trị giao dịch vé hợp lệ trong kỳ</div>
                </div>

                <div class="kpi-card">
                  <div class="kpi-label">Tổng số vé bán ra</div>
                  <div class="kpi-value">
                    <xsl:value-of select="format-number($tongSoVe, '#.##0', 'vn')" /> vé
                  </div>
                  <div class="kpi-note">Số ghế đã thanh toán &amp; xuất vé</div>
                </div>

                <div class="kpi-card">
                  <div class="kpi-label">Giá vé trung bình</div>
                  <div class="kpi-value">
                    <xsl:value-of select="format-number($giaVeTrungBinh, '#.##0', 'vn')" /> đ
                  </div>
                  <div class="kpi-note">Bình quân doanh thu trên mỗi vé bán ra</div>
                </div>
              </div>

              <!-- Biểu đồ cột ngang thuần HTML/CSS tính tỷ trọng doanh thu theo phim bằng XSLT -->
              <div class="section-title">Tỷ trọng đóng góp doanh thu theo bộ phim</div>
              <div class="chart-card">
                <xsl:for-each select="$dsVe[generate-id() = generate-id(key('kVeTheoPhim', maPhim)[1])]">
                  <xsl:sort select="sum(key('kVeTheoPhim', maPhim)/giaVe)" data-type="number" order="descending" />
                  <xsl:variable name="nhomPhim" select="key('kVeTheoPhim', maPhim)" />
                  <xsl:variable name="doanhThuPhim" select="sum($nhomPhim/giaVe)" />
                  <xsl:variable name="tyTrongPhanTram">
                    <xsl:choose>
                      <xsl:when test="$tongDoanhThu &gt; 0">
                        <xsl:value-of select="($doanhThuPhim div $tongDoanhThu) * 100" />
                      </xsl:when>
                      <xsl:otherwise>0</xsl:otherwise>
                    </xsl:choose>
                  </xsl:variable>
                  <!-- Định dạng dấu chấm chuẩn CSS cho thuộc tính width -->
                  <xsl:variable name="doRongCss" select="format-number(number($tyTrongPhanTram), '0.00')" />
                  <xsl:variable name="hienThiTyTrong" select="format-number(number($tyTrongPhanTram), '0,0', 'vn')" />
                  <xsl:variable name="lopCot">
                    <xsl:choose>
                      <xsl:when test="position() = 1">chart-fill rank-1</xsl:when>
                      <xsl:when test="position() = 2">chart-fill rank-2</xsl:when>
                      <xsl:otherwise>chart-fill</xsl:otherwise>
                    </xsl:choose>
                  </xsl:variable>

                  <div class="chart-row">
                    <div class="chart-row-head">
                      <div class="chart-film">
                        <xsl:value-of select="tenPhim" />
                        <span>(<xsl:value-of select="maPhim" /> &#183; <xsl:value-of select="count($nhomPhim)" /> vé)</span>
                      </div>
                      <div class="chart-figure">
                        <xsl:value-of select="format-number($doanhThuPhim, '#.##0', 'vn')" /> đ
                        <span class="chart-share">(<xsl:value-of select="$hienThiTyTrong" />%)</span>
                      </div>
                    </div>
                    <div class="chart-track">
                      <div class="{$lopCot}" style="width: {$doRongCss}%;"></div>
                    </div>
                  </div>
                </xsl:for-each>
              </div>

              <!-- 1. Bảng Doanh thu theo Phim -->
              <div class="section-title">1. Bảng thống kê doanh thu chi tiết theo phim</div>
              <table class="report-table">
                <thead>
                  <tr>
                    <th style="width: 7%;" class="text-center">STT</th>
                    <th style="width: 12%;">Mã phim</th>
                    <th style="width: 39%;">Tên bộ phim</th>
                    <th style="width: 14%;" class="text-right">Số vé bán</th>
                    <th style="width: 14%;" class="text-right">Tỷ trọng</th>
                    <th style="width: 14%;" class="text-right">Doanh thu</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:for-each select="$dsVe[generate-id() = generate-id(key('kVeTheoPhim', maPhim)[1])]">
                    <xsl:sort select="sum(key('kVeTheoPhim', maPhim)/giaVe)" data-type="number" order="descending" />
                    <xsl:variable name="nhomPhim" select="key('kVeTheoPhim', maPhim)" />
                    <xsl:variable name="dtPhim" select="sum($nhomPhim/giaVe)" />
                    <xsl:variable name="tyLeVN" select="format-number(($dtPhim div $tongDoanhThu) * 100, '0,0', 'vn')" />
                    <tr>
                      <td class="text-center"><xsl:value-of select="position()" /></td>
                      <td class="mono"><xsl:value-of select="maPhim" /></td>
                      <td><strong><xsl:value-of select="tenPhim" /></strong></td>
                      <td class="text-right mono"><xsl:value-of select="count($nhomPhim)" /></td>
                      <td class="text-right"><xsl:value-of select="$tyLeVN" />%</td>
                      <td class="text-right mono">
                        <xsl:value-of select="format-number($dtPhim, '#.##0', 'vn')" /> đ
                      </td>
                    </tr>
                  </xsl:for-each>
                  <tr class="total-row">
                    <td colspan="3" class="text-right">TỔNG CỘNG TOÀN KỲ</td>
                    <td class="text-right mono"><xsl:value-of select="$tongSoVe" /></td>
                    <td class="text-right">100,0%</td>
                    <td class="text-right mono">
                      <xsl:value-of select="format-number($tongDoanhThu, '#.##0', 'vn')" /> đ
                    </td>
                  </tr>
                </tbody>
              </table>

              <!-- 2. Bảng Doanh thu theo Ngày bán -->
              <div class="section-title">2. Thống kê doanh thu theo ngày bán vé</div>
              <table class="report-table">
                <thead>
                  <tr>
                    <th style="width: 10%;" class="text-center">STT</th>
                    <th style="width: 36%;">Ngày giao dịch</th>
                    <th style="width: 24%;" class="text-right">Số vé bán</th>
                    <th style="width: 30%;" class="text-right">Doanh thu</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:for-each select="$dsVe[generate-id() = generate-id(key('kVeTheoNgay', ngayBanDate)[1])]">
                    <xsl:sort select="ngayBanDate" data-type="text" order="ascending" />
                    <xsl:variable name="nhomNgay" select="key('kVeTheoNgay', ngayBanDate)" />
                    <tr>
                      <td class="text-center"><xsl:value-of select="position()" /></td>
                      <td><strong><xsl:value-of select="ngayBanDateVN" /></strong></td>
                      <td class="text-right mono"><xsl:value-of select="count($nhomNgay)" /></td>
                      <td class="text-right mono">
                        <xsl:value-of select="format-number(sum($nhomNgay/giaVe), '#.##0', 'vn')" /> đ
                      </td>
                    </tr>
                  </xsl:for-each>
                  <tr class="total-row">
                    <td colspan="2" class="text-right">TỔNG CỘNG</td>
                    <td class="text-right mono"><xsl:value-of select="$tongSoVe" /></td>
                    <td class="text-right mono">
                      <xsl:value-of select="format-number($tongDoanhThu, '#.##0', 'vn')" /> đ
                    </td>
                  </tr>
                </tbody>
              </table>

              <!-- 3. Top 3 Phim ăn khách -->
              <div class="section-title">3. Xếp hạng phim ăn khách nhất (Top 3 theo lượng vé)</div>
              <table class="report-table">
                <thead>
                  <tr>
                    <th style="width: 14%;" class="text-center">Hạng</th>
                    <th style="width: 14%;">Mã phim</th>
                    <th style="width: 38%;">Tên bộ phim</th>
                    <th style="width: 16%;" class="text-right">Số vé bán</th>
                    <th style="width: 18%;" class="text-right">Doanh thu</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:for-each select="$dsVe[generate-id() = generate-id(key('kVeTheoPhim', maPhim)[1])]">
                    <xsl:sort select="count(key('kVeTheoPhim', maPhim))" data-type="number" order="descending" />
                    <xsl:sort select="sum(key('kVeTheoPhim', maPhim)/giaVe)" data-type="number" order="descending" />
                    <xsl:if test="position() &lt;= 3">
                      <xsl:variable name="nhomTop" select="key('kVeTheoPhim', maPhim)" />
                      <tr>
                        <td class="text-center">
                          <span>
                            <xsl:attribute name="class">
                              <xsl:choose>
                                <xsl:when test="position() = 1">badge-top first</xsl:when>
                                <xsl:otherwise>badge-top</xsl:otherwise>
                              </xsl:choose>
                            </xsl:attribute>
                            TOP <xsl:value-of select="position()" />
                          </span>
                        </td>
                        <td class="mono"><xsl:value-of select="maPhim" /></td>
                        <td><strong><xsl:value-of select="tenPhim" /></strong></td>
                        <td class="text-right mono"><xsl:value-of select="count($nhomTop)" /> vé</td>
                        <td class="text-right mono">
                          <xsl:value-of select="format-number(sum($nhomTop/giaVe), '#.##0', 'vn')" /> đ
                        </td>
                      </tr>
                    </xsl:if>
                  </xsl:for-each>
                </tbody>
              </table>
            </xsl:when>
            <xsl:otherwise>
              <div class="empty-box">
                Không có giao dịch bán vé nào trong khoảng thời gian từ <xsl:value-of select="$tuNgayVN" /> đến <xsl:value-of select="$denNgayVN" />.
              </div>
            </xsl:otherwise>
          </xsl:choose>

          <div class="footer">
            <div>Hệ thống Quản lý Rạp chiếu phim Cinema XML &#8211; Nhóm 9</div>
            <div>Thời điểm kết xuất báo cáo: <xsl:value-of select="$ngayLap" /></div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
