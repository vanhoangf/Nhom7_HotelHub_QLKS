<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:template match="/">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>HotelHub XML - Báo cáo doanh thu phòng</title>
        <style>
          body{font-family:Segoe UI,Arial;background:#f4f7fb;color:#243b53;margin:0;padding:32px}.wrap{max-width:1100px;margin:auto}.head{background:linear-gradient(135deg,#102a43,#1769aa);color:white;padding:28px;border-radius:18px;margin-bottom:20px}.head h1{margin:0 0 8px}.room{background:white;border-radius:15px;padding:20px;margin:18px 0;box-shadow:0 6px 24px #102a4314;border-left:5px solid #1769aa}.room h2{margin-top:0;color:#102a43}table{width:100%;border-collapse:collapse}th,td{padding:10px;border-bottom:1px solid #e6edf4;text-align:left}th{background:#eaf4ff}.money{text-align:right}.total{font-size:18px;font-weight:700;text-align:right;color:#102a43;margin-top:14px}.muted{color:#627d98}
        </style>
      </head>
      <body><div class="wrap">
        <div class="head"><h1>BÁO CÁO DOANH THU PHÒNG</h1><div><xsl:value-of select="BaoCaoPhong/@DonVi" /></div><div>Ngày xuất: <xsl:value-of select="BaoCaoPhong/@NgayXuat" /></div></div>
        <xsl:for-each select="BaoCaoPhong/Phong">
          <div class="room"><h2><xsl:value-of select="TenPhong" /> - <xsl:value-of select="LoaiPhong" /> <span class="muted">(<xsl:value-of select="@MaPhong" />)</span></h2>
            <table><tr><th>Mã đặt phòng</th><th>Khách hàng</th><th>Ngày nhận</th><th>Ngày trả</th><th>Số đêm</th><th>Tiền phòng</th><th>Dịch vụ</th><th>Thành tiền</th></tr>
            <xsl:for-each select="DanhSachDatPhong/DatPhong"><tr><td><xsl:value-of select="@MaDatPhong" /></td><td><xsl:value-of select="KhachHang" /></td><td><xsl:value-of select="NgayNhan" /></td><td><xsl:value-of select="NgayTra" /></td><td><xsl:value-of select="SoDem" /></td><td class="money"><xsl:value-of select="format-number(TienPhong,'#,##0')" /> đ</td><td class="money"><xsl:value-of select="format-number(TienDichVu,'#,##0')" /> đ</td><td class="money"><b><xsl:value-of select="format-number(ThanhTien,'#,##0')" /> đ</b></td></tr></xsl:for-each>
            </table><div class="total">Tổng doanh thu phòng: <xsl:value-of select="format-number(TongDoanhThuPhong,'#,##0')" /> đ</div>
          </div>
        </xsl:for-each>
      </div></body>
    </html>
  </xsl:template>
</xsl:stylesheet>
