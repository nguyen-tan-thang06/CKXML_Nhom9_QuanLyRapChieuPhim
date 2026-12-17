<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" doctype-system="about:legacy-compat" encoding="utf-8" indent="yes" />
  <xsl:decimal-format name="vn" grouping-separator="." decimal-separator="," />

  <!-- Tham số truyền từ C# qua XsltArgumentList (giữ nguyên tên tham số) -->
  <xsl:param name="dsMaVe" select="''" />
  <xsl:param name="tenRap" select="'RẠP CHIẾU PHIM CINEMA XML - NHÓM 9'" />

  <xsl:template match="/">
    <xsl:variable name="veVuaBan" select="/DuLieuTongHop/DanhSachVe/Ve[contains($dsMaVe, concat(',', maVe, ','))]" />
    <xsl:variable name="soLuongVe" select="count($veVuaBan)" />
    <xsl:variable name="tongThanhToan" select="sum($veVuaBan/giaVe)" />

    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Vé Xem Phim - Cinema XML</title>
        <style>
          *, *::before, *::after {
            box-sizing: border-box;
          }
          body {
            font-family: 'Segoe UI', -apple-system, BlinkMacSystemFont, Arial, sans-serif;
            background-color: #F7F5F0;
            color: #1C1917;
            margin: 0;
            padding: 24px 16px 44px 16px;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
          }
          .page-shell {
            max-width: 820px;
            margin: 0 auto;
          }
          .toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            background-color: #FFFFFF;
            border: 1px solid #E5E2DC;
            border-radius: 4px;
            padding: 14px 22px;
            margin: 0 auto 20px auto;
          }
          .toolbar-summary {
            font-size: 13.5px;
            color: #57534E;
          }
          .toolbar-summary strong {
            color: #1C1917;
            font-weight: 700;
          }
          .toolbar-total {
            font-family: Consolas, 'Courier New', monospace;
            font-size: 15px;
            font-weight: 700;
            color: #D97706;
            margin-left: 6px;
          }
          .btn-print {
            background-color: #B91C1C;
            color: #FFFFFF;
            border: none;
            padding: 10px 22px;
            font-family: 'Segoe UI', sans-serif;
            font-size: 13.5px;
            font-weight: 700;
            letter-spacing: 0.3px;
            border-radius: 4px;
            cursor: pointer;
          }
          .btn-print:hover {
            background-color: #991B1B;
          }

          /* Khung vé 2 cột CSS Grid: Thân vé 1fr | Cuống vé cố định 220px */
          .ticket {
            display: grid;
            grid-template-columns: 1fr 220px;
            align-items: stretch;
            overflow: hidden;
            max-width: 820px;
            margin: 20px auto;
            background-color: #FFFFFF;
            border: 1px solid #E5E2DC;
            border-left: 5px solid #B91C1C;
            border-radius: 4px;
            page-break-inside: avoid;
            break-inside: avoid;
          }

          /* Cột trái: Thân vé chính */
          .ticket-main {
            min-width: 0;
            padding: 20px 24px 16px 22px;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            background-color: #FFFFFF;
          }
          .cinema-topbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 12px;
            border-bottom: 1px solid #E5E2DC;
            padding-bottom: 10px;
            margin-bottom: 16px;
          }
          .cinema-brand {
            font-size: 11.5px;
            font-weight: 700;
            letter-spacing: 1.3px;
            text-transform: uppercase;
            color: #57534E;
          }
          .admit-tag {
            font-size: 10.5px;
            font-weight: 700;
            letter-spacing: 1px;
            text-transform: uppercase;
            white-space: nowrap;
            color: #B91C1C;
            background-color: #FEF2F2;
            border: 1px solid #F5D0D0;
            padding: 3px 9px;
            border-radius: 3px;
          }

          .ticket-center {
            display: flex;
            gap: 18px;
            align-items: stretch;
          }
          .poster-wrap {
            width: 84px;
            height: 126px;
            flex-shrink: 0;
            background-color: #EFECE6;
            border: 1px solid #E5E2DC;
            overflow: hidden;
          }
          .poster-wrap img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: block;
          }
          .movie-block {
            flex: 1;
            min-width: 0;
          }
          .movie-title {
            font-family: Georgia, 'Times New Roman', serif;
            font-size: 21px;
            font-weight: 700;
            color: #1C1917;
            margin: 0 0 4px 0;
            line-height: 1.24;
          }
          .movie-sub {
            font-size: 12.5px;
            color: #57534E;
            margin-bottom: 14px;
          }

          .meta-grid {
            display: flex;
            flex-wrap: wrap;
            gap: 12px 20px;
            align-items: flex-end;
          }
          .meta-item {
            min-width: 96px;
          }
          .meta-label {
            font-size: 10.5px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.7px;
            color: #57534E;
            margin-bottom: 3px;
          }
          .meta-value {
            font-size: 13.5px;
            font-weight: 700;
            color: #1C1917;
          }
          .meta-price {
            font-family: Consolas, 'Courier New', monospace;
            font-size: 15px;
            font-weight: 700;
            color: #D97706;
          }

          .seat-highlight {
            margin-left: auto;
            flex-shrink: 0;
            text-align: center;
            background-color: #FEF2F2;
            border: 1px solid #E5E2DC;
            border-top: 3px solid #B91C1C;
            padding: 8px 14px 10px 14px;
            min-width: 92px;
            align-self: center;
          }
          .seat-highlight-label {
            font-size: 10px;
            font-weight: 700;
            letter-spacing: 1px;
            text-transform: uppercase;
            white-space: nowrap;
            color: #57534E;
          }
          .seat-highlight-code {
            font-family: Consolas, 'Segoe UI', monospace;
            font-size: 28px;
            font-weight: 700;
            color: #B91C1C;
            line-height: 1.15;
            margin-top: 2px;
            white-space: nowrap;
          }

          .ticket-foot {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 10px;
            border-top: 1px solid #E5E2DC;
            padding-top: 10px;
            margin-top: 16px;
            font-size: 11.5px;
            color: #57534E;
          }

          /* Cột phải: Cuống vé 220px có border-left nét đứt trực tiếp, không dùng position: absolute */
          .ticket-stub {
            border-left: 2px dashed #D6D3CD;
            padding: 20px 18px;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: space-between;
            text-align: center;
            box-sizing: border-box;
            background: #FCFBF8;
            min-width: 0;
            overflow: hidden;
          }
          .stub-heading {
            font-size: 10.5px;
            font-weight: 700;
            letter-spacing: 1.2px;
            text-transform: uppercase;
            color: #57534E;
            white-space: nowrap;
          }
          .stub-center {
            width: 100%;
            margin: 6px 0;
          }
          .stub-seat {
            font-family: Consolas, 'Segoe UI', monospace;
            font-size: 30px;
            font-weight: 700;
            color: #B91C1C;
            line-height: 1.1;
            margin: 0 0 6px 0;
            text-align: center;
            white-space: nowrap;
          }
          .stub-room-time {
            font-size: 12.5px;
            font-weight: 700;
            color: #1C1917;
            white-space: nowrap;
            line-height: 1.35;
          }
          .stub-date {
            font-size: 11.5px;
            font-weight: 400;
            color: #57534E;
            white-space: nowrap;
            margin-top: 2px;
          }
          .stub-barcode-wrap {
            width: 100%;
            max-width: 170px;
            margin: 0 auto;
          }
          .barcode-svg {
            display: block;
            width: 100%;
            max-width: 170px;
            height: 48px;
            margin: 8px auto 0;
            background-color: #FFFFFF;
            border: 1px solid #E5E2DC;
            padding: 5px 6px;
          }
          .ticket-code {
            font-family: Consolas, 'Courier New', monospace;
            font-size: 13px;
            font-weight: 700;
            letter-spacing: 2px;
            color: #1C1917;
            margin-top: 5px;
            white-space: nowrap;
          }

          .empty-box {
            background-color: #FFFFFF;
            border: 1px solid #E5E2DC;
            border-left: 4px solid #B91C1C;
            padding: 32px;
            text-align: center;
            color: #B91C1C;
            font-weight: 700;
          }

          @media print {
            body {
              background-color: #FFFFFF;
              padding: 0;
            }
            .page-shell {
              max-width: 820px;
            }
            .no-print {
              display: none !important;
            }
            .ticket {
              border-color: #1C1917;
              border-left: 5px solid #B91C1C;
              margin: 12px auto;
            }
            .ticket-stub {
              border-left: 2px dashed #78716C;
              background: #FCFBF8;
            }
          }
        </style>
      </head>
      <body>
        <div class="page-shell">
          <div class="toolbar no-print">
            <div class="toolbar-summary">
              <xsl:choose>
                <xsl:when test="$soLuongVe &gt; 0">
                  Xuất <strong><xsl:value-of select="$soLuongVe" /> vé xem phim</strong>
                  &#160;&#183;&#160; Tổng thanh toán:
                  <span class="toolbar-total">
                    <xsl:value-of select="format-number($tongThanhToan, '#.##0', 'vn')" /> đ
                  </span>
                </xsl:when>
                <xsl:otherwise>
                  Không có dữ liệu vé để in
                </xsl:otherwise>
              </xsl:choose>
            </div>
            <button class="btn-print" onclick="window.print()">In vé xem phim</button>
          </div>

          <xsl:choose>
            <xsl:when test="$soLuongVe &gt; 0">
              <xsl:for-each select="$veVuaBan">
                <xsl:sort select="viTriGhe" />
                <div class="ticket">
                  <!-- Phần thân vé bên trái (1fr) -->
                  <div class="ticket-main">
                    <div>
                      <div class="cinema-topbar">
                        <div class="cinema-brand"><xsl:value-of select="$tenRap" /></div>
                        <div class="admit-tag">ADMIT ONE &#183; VÉ HỢP LỆ</div>
                      </div>

                      <div class="ticket-center">
                        <xsl:if test="normalize-space(apPhich) != ''">
                          <div class="poster-wrap">
                            <img src="{apPhich}" alt="{tenPhim}" onerror="this.parentNode.style.display='none'" />
                          </div>
                        </xsl:if>

                        <div class="movie-block">
                          <h1 class="movie-title"><xsl:value-of select="tenPhim" /></h1>
                          <div class="movie-sub">
                            <xsl:value-of select="theLoai" />
                            &#160;&#183;&#160;
                            <xsl:value-of select="thoiLuong" /> phút
                            &#160;&#183;&#160;
                            Mã suất: <xsl:value-of select="maSuat" />
                          </div>

                          <div class="meta-grid">
                            <div class="meta-item">
                              <div class="meta-label">Ngày chiếu</div>
                              <div class="meta-value"><xsl:value-of select="ngayChieuVN" /></div>
                            </div>
                            <div class="meta-item">
                              <div class="meta-label">Giờ chiếu</div>
                              <div class="meta-value">
                                <xsl:value-of select="gioBatDau" /> &#8211; <xsl:value-of select="gioKetThuc" />
                              </div>
                            </div>
                            <div class="meta-item">
                              <div class="meta-label">Phòng chiếu</div>
                              <div class="meta-value"><xsl:value-of select="tenPhong" /></div>
                            </div>
                            <div class="meta-item">
                              <div class="meta-label">Giá vé</div>
                              <div class="meta-price">
                                <xsl:value-of select="format-number(giaVe, '#.##0', 'vn')" /> đ
                              </div>
                            </div>
                          </div>
                        </div>

                        <div class="seat-highlight">
                          <div class="seat-highlight-label">VỊ TRÍ GHẾ</div>
                          <div class="seat-highlight-code"><xsl:value-of select="viTriGhe" /></div>
                        </div>
                      </div>
                    </div>

                    <div class="ticket-foot">
                      <div>
                        NV bán vé: <strong><xsl:value-of select="tenNV" /></strong> (<xsl:value-of select="maNV" />)
                        &#160;&#183;&#160; Xuất lúc: <xsl:value-of select="ngayBanVN" />
                      </div>
                      <div>Vui lòng vào phòng trước 10 phút</div>
                    </div>
                  </div>

                  <!-- Phần cuống vé bên phải (220px cố định, border-left nét đứt trực tiếp) -->
                  <div class="ticket-stub">
                    <div class="stub-heading">CUỐNG KIỂM SOÁT</div>

                    <div class="stub-center">
                      <div class="stub-seat"><xsl:value-of select="viTriGhe" /></div>
                      <div class="stub-room-time">
                        <xsl:value-of select="maPhong" /> &#183; <xsl:value-of select="gioBatDau" />
                      </div>
                      <div class="stub-date"><xsl:value-of select="ngayChieuVN" /></div>
                    </div>

                    <div class="stub-barcode-wrap">
                      <svg class="barcode-svg" viewBox="0 0 152 38" preserveAspectRatio="none" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
                        <rect x="2" y="2" width="3" height="34" fill="#1C1917" />
                        <rect x="8" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="12" y="2" width="4" height="34" fill="#1C1917" />
                        <rect x="19" y="2" width="2" height="34" fill="#1C1917" />
                        <rect x="24" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="29" y="2" width="3.5" height="34" fill="#1C1917" />
                        <rect x="35" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="40" y="2" width="2.5" height="34" fill="#1C1917" />
                        <rect x="46" y="2" width="4" height="34" fill="#1C1917" />
                        <rect x="53" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="57" y="2" width="3" height="34" fill="#1C1917" />
                        <rect x="63" y="2" width="2" height="34" fill="#1C1917" />
                        <rect x="68" y="2" width="4.5" height="34" fill="#1C1917" />
                        <rect x="76" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="80" y="2" width="2.5" height="34" fill="#1C1917" />
                        <rect x="86" y="2" width="3.5" height="34" fill="#1C1917" />
                        <rect x="93" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="97" y="2" width="4" height="34" fill="#1C1917" />
                        <rect x="104" y="2" width="2" height="34" fill="#1C1917" />
                        <rect x="109" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="114" y="2" width="3.5" height="34" fill="#1C1917" />
                        <rect x="121" y="2" width="2" height="34" fill="#1C1917" />
                        <rect x="126" y="2" width="4" height="34" fill="#1C1917" />
                        <rect x="133" y="2" width="1.5" height="34" fill="#1C1917" />
                        <rect x="137" y="2" width="3" height="34" fill="#1C1917" />
                        <rect x="143" y="2" width="2" height="34" fill="#1C1917" />
                        <rect x="147" y="2" width="3" height="34" fill="#1C1917" />
                      </svg>
                      <div class="ticket-code"><xsl:value-of select="maVe" /></div>
                    </div>
                  </div>
                </div>
              </xsl:for-each>
            </xsl:when>
            <xsl:otherwise>
              <div class="empty-box">
                Không tìm thấy dữ liệu vé tương ứng với mã giao dịch vừa chọn.
              </div>
            </xsl:otherwise>
          </xsl:choose>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
