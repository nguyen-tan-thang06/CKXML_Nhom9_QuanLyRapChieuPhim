<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" doctype-system="about:legacy-compat" encoding="utf-8" indent="yes" />
  <xsl:decimal-format name="vn" grouping-separator="." decimal-separator="," />

  <!-- Tham số truyền qua XsltArgumentList (giữ nguyên tên tham số) -->
  <xsl:param name="ngayChieu" select="'TATCA'" />
  <xsl:param name="ngayChieuVN" select="'Tất cả các ngày'" />
  <xsl:param name="ngayLap" select="''" />

  <xsl:template match="/">
    <xsl:variable name="dsSuat" select="/DuLieuTongHop/DanhSachSuatChieu/SuatChieu[$ngayChieu = 'TATCA' or ngayChieu = $ngayChieu]" />
    <xsl:variable name="tongSuat" select="count($dsSuat)" />
    <xsl:variable name="tongGheCungUng" select="sum($dsSuat/tongSoGhe)" />
    <xsl:variable name="tongGheDaBan" select="sum($dsSuat/soGheDaBan)" />

    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Lịch Chiếu Phim - Cinema XML</title>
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
            max-width: 1080px;
            margin: 0 auto;
            background-color: #FFFFFF;
            border: 1px solid #E5E2DC;
            border-top: 4px solid #B91C1C;
            padding: 30px 36px 28px 36px;
          }
          .masthead {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            border-bottom: 1px solid #E5E2DC;
            padding-bottom: 20px;
            margin-bottom: 22px;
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
          .masthead-meta {
            font-size: 13.5px;
            color: #57534E;
          }
          .masthead-meta strong {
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

          /* Bảng lịch chiếu phong cách tạp chí (chỉ kẻ ngang mảnh) */
          table.schedule-table {
            width: 100%;
            border-collapse: collapse;
          }
          table.schedule-table thead th {
            background-color: #F2EFE9;
            color: #1C1917;
            font-size: 11.5px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.7px;
            padding: 12px 14px;
            border-top: 1px solid #E5E2DC;
            border-bottom: 1px solid #E5E2DC;
            text-align: left;
          }
          table.schedule-table tbody td {
            padding: 14px;
            border-bottom: 1px solid #E5E2DC;
            vertical-align: middle;
            font-size: 13.5px;
          }
          table.schedule-table tbody tr:hover td {
            background-color: #FAF9F6;
          }
          .text-right {
            text-align: right !important;
          }
          .text-center {
            text-align: center !important;
          }

          /* Khối thông tin phim trong bảng */
          .film-cell {
            display: flex;
            align-items: center;
            gap: 12px;
          }
          .film-thumb {
            width: 42px;
            height: 63px;
            flex-shrink: 0;
            background-color: #EFECE6;
            border: 1px solid #E5E2DC;
            overflow: hidden;
          }
          .film-thumb img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: block;
          }
          .film-title {
            font-size: 15px;
            font-weight: 700;
            color: #1C1917;
            margin-bottom: 3px;
          }
          .film-sub {
            font-size: 12px;
            color: #57534E;
          }
          .code-pill {
            display: inline-block;
            font-family: Consolas, 'Courier New', monospace;
            font-size: 12px;
            font-weight: 700;
            color: #1C1917;
            background-color: #F2EFE9;
            border: 1px solid #E5E2DC;
            padding: 2px 7px;
            border-radius: 3px;
          }

          /* Giờ chiếu và Phòng chiếu */
          .time-main {
            font-family: Consolas, 'Segoe UI', monospace;
            font-size: 15px;
            font-weight: 700;
            color: #1C1917;
          }
          .time-sub {
            font-size: 12px;
            color: #57534E;
            margin-top: 2px;
          }
          .room-name {
            font-weight: 700;
            color: #1C1917;
            margin-bottom: 2px;
          }
          .price-text {
            font-family: Consolas, 'Courier New', monospace;
            font-size: 14.5px;
            font-weight: 700;
            color: #D97706;
          }

          /* Thanh tiến độ tỷ lệ lấp đầy ghế thuần CSS */
          .occ-wrap {
            min-width: 165px;
          }
          .occ-top {
            display: flex;
            justify-content: space-between;
            font-size: 12px;
            margin-bottom: 5px;
          }
          .occ-sold {
            font-weight: 700;
            color: #1C1917;
          }
          .occ-free {
            color: #15803D;
            font-weight: 600;
          }
          .occ-free.full {
            color: #B91C1C;
          }
          .occ-track {
            width: 100%;
            height: 7px;
            background-color: #E7E5E4;
            border-radius: 3px;
            overflow: hidden;
          }
          .occ-bar {
            height: 100%;
            background-color: #15803D;
            border-radius: 3px;
          }
          .occ-bar.mid {
            background-color: #D97706;
          }
          .occ-bar.high {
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
            margin: 18px 0;
          }
          .footer {
            display: flex;
            justify-content: space-between;
            margin-top: 22px;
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
              <div class="kicker">CINEMA XML &#183; BẢNG LỊCH TRÌNH KHÁN PHÒNG</div>
              <h1>Danh sách suất chiếu phim</h1>
              <div class="masthead-meta">
                Kỳ lịch chiếu: <strong><xsl:value-of select="$ngayChieuVN" /></strong>
                &#160;&#183;&#160;
                Tổng cộng: <strong><xsl:value-of select="$tongSuat" /> suất chiếu</strong>
                <xsl:if test="$tongGheCungUng &gt; 0">
                  &#160;&#183;&#160;
                  Ghế đã đặt: <strong><xsl:value-of select="$tongGheDaBan" /> / <xsl:value-of select="$tongGheCungUng" /> ghế</strong>
                </xsl:if>
              </div>
            </div>
            <div class="no-print">
              <button class="btn-print" onclick="window.print()">In lịch chiếu</button>
            </div>
          </div>

          <xsl:choose>
            <xsl:when test="$tongSuat &gt; 0">
              <table class="schedule-table">
                <thead>
                  <tr>
                    <th style="width: 8%;">Suất</th>
                    <th style="width: 32%;">Tác phẩm điện ảnh</th>
                    <th style="width: 18%;">Thời gian chiếu</th>
                    <th style="width: 15%;">Khán phòng</th>
                    <th style="width: 11%;" class="text-right">Giá vé</th>
                    <th style="width: 16%;">Tỷ lệ lấp đầy ghế</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:for-each select="$dsSuat">
                    <xsl:sort select="ngayChieu" data-type="text" order="ascending" />
                    <xsl:sort select="gioBatDau" data-type="text" order="ascending" />
                    <xsl:sort select="maPhong" data-type="text" order="ascending" />

                    <xsl:variable name="tongGhe" select="number(tongSoGhe)" />
                    <xsl:variable name="daBan" select="number(soGheDaBan)" />
                    <xsl:variable name="conTrong" select="number(soGheTrong)" />
                    <xsl:variable name="phanTram">
                      <xsl:choose>
                        <xsl:when test="$tongGhe &gt; 0">
                          <xsl:value-of select="round(($daBan div $tongGhe) * 100)" />
                        </xsl:when>
                        <xsl:otherwise>0</xsl:otherwise>
                      </xsl:choose>
                    </xsl:variable>
                    <xsl:variable name="lopMauThanh">
                      <xsl:choose>
                        <xsl:when test="number($phanTram) &gt;= 75">occ-bar high</xsl:when>
                        <xsl:when test="number($phanTram) &gt;= 35">occ-bar mid</xsl:when>
                        <xsl:otherwise>occ-bar</xsl:otherwise>
                      </xsl:choose>
                    </xsl:variable>

                    <tr>
                      <td>
                        <span class="code-pill"><xsl:value-of select="maSuat" /></span>
                      </td>
                      <td>
                        <div class="film-cell">
                          <xsl:if test="normalize-space(apPhich) != ''">
                            <div class="film-thumb">
                              <img src="{apPhich}" alt="{tenPhim}" onerror="this.parentNode.style.display='none'" />
                            </div>
                          </xsl:if>
                          <div>
                            <div class="film-title"><xsl:value-of select="tenPhim" /></div>
                            <div class="film-sub">
                              <xsl:value-of select="maPhim" /> &#183; <xsl:value-of select="theLoai" /> &#183; <xsl:value-of select="thoiLuong" /> phút
                            </div>
                          </div>
                        </div>
                      </td>
                      <td>
                        <div class="time-main">
                          <xsl:value-of select="gioBatDau" /> &#8211; <xsl:value-of select="gioKetThuc" />
                        </div>
                        <div class="time-sub">
                          Ngày <xsl:value-of select="ngayChieuVN" /> (+15p dọn rạp)
                        </div>
                      </td>
                      <td>
                        <div class="room-name"><xsl:value-of select="tenPhong" /></div>
                        <div class="film-sub">Mã phòng: <xsl:value-of select="maPhong" /></div>
                      </td>
                      <td class="text-right">
                        <span class="price-text">
                          <xsl:value-of select="format-number(giaVe, '#.##0', 'vn')" /> đ
                        </span>
                      </td>
                      <td>
                        <div class="occ-wrap">
                          <div class="occ-top">
                            <span class="occ-sold">
                              <xsl:value-of select="soGheDaBan" />/<xsl:value-of select="tongSoGhe" /> (<xsl:value-of select="$phanTram" />%)
                            </span>
                            <span>
                              <xsl:attribute name="class">
                                <xsl:choose>
                                  <xsl:when test="$conTrong &lt;= 0">occ-free full</xsl:when>
                                  <xsl:otherwise>occ-free</xsl:otherwise>
                                </xsl:choose>
                              </xsl:attribute>
                              <xsl:choose>
                                <xsl:when test="$conTrong &lt;= 0">Hết ghế</xsl:when>
                                <xsl:otherwise>Trống <xsl:value-of select="soGheTrong" /></xsl:otherwise>
                              </xsl:choose>
                            </span>
                          </div>
                          <div class="occ-track">
                            <div class="{$lopMauThanh}" style="width: {$phanTram}%;"></div>
                          </div>
                        </div>
                      </td>
                    </tr>
                  </xsl:for-each>
                </tbody>
              </table>
            </xsl:when>
            <xsl:otherwise>
              <div class="empty-box">
                Không có dữ liệu suất chiếu nào cho kỳ lọc: <xsl:value-of select="$ngayChieuVN" />.
              </div>
            </xsl:otherwise>
          </xsl:choose>

          <div class="footer">
            <div>Hệ thống Quản lý Rạp chiếu phim Cinema XML &#8211; Nhóm 9</div>
            <div>Thời điểm kết xuất: <xsl:value-of select="$ngayLap" /></div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
