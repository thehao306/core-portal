<xsl:stylesheet version="1.1"
	xmlns:sitemap="http://www.sitemaps.org/schemas/sitemap/0.9"
	xmlns:image="http://www.google.com/schemas/sitemap-image/1.1"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" version="1.0" encoding="UTF-8" indent="yes"/>
	<xsl:template match="/">
		<html xmlns="http://www.w3.org/1999/xhtml">
			<head>
				<title>Đổi Mới Sáng Tạo Tỉnh Khánh Hòa - XML Sitemap — Detail</title>
				<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
				<link rel="icon" type="image/png" href="/Contents/Base/imgs/favicon.png" />
				<style type="text/css">body{font-family:AUTO;font-size:13px}#header,#footer{padding:2px;margin:10px;font-size:8pt;color:gray}a{color:black}td{font-size:15px}th{text-align:left;padding-right:30px;font-size:11px}tr.high{background-color:whitesmoke}#footer img{vertical-align:middle}</style>
			</head>
			<body>
				<h2>Đổi Mới Sáng Tạo Tỉnh Khánh Hòa - XML Sitemap — Detail</h2>
				<div id="header">
					<p>
						This is an XML Sitemap to aid search engines like <a href="https://www.google.com">Google</a>, <a href="https://www.bing.com/">Bing</a>, <a href="https://www.yahoo.com">Yahoo!</a> and <a href="https://www.ask.com">Ask</a> indexing your site better. Read more about XML sitemaps on <a href="https://www.sitemaps.org/">Sitemaps.org</a>.
					</p>
				</div>
				<div id="content">
					<table cellpadding="5">
						<tr class="high">
							<th>#</th>
							<th>URL</th>
							<th># Images</th>
							<th>Priority</th>
							<th>Last Modified</th>
						</tr>
						<xsl:for-each select="sitemap:urlset/sitemap:url">
							<tr>
								<xsl:if test="position() mod 2 != 1">
									<xsl:attribute  name="class">high</xsl:attribute>
								</xsl:if>
								<td>
									<xsl:value-of select="position()"/>
								</td>
								<td>
									<xsl:variable name="itemURL">
										<xsl:value-of select="sitemap:loc"/>
									</xsl:variable>
									<a href="{$itemURL}">
										<xsl:value-of select="sitemap:loc"/>
									</a>
								</td>
								<td>
									<xsl:if test="image:image">
										<xsl:value-of select="count(image:image)"/>
									</xsl:if>
								</td>
								<td>
									<xsl:if test="sitemap:priority">
										<xsl:value-of select="concat(sitemap:priority*100,'%')"/>
									</xsl:if>
								</td>
								<td>
									<xsl:if test="sitemap:lastmod">
										<xsl:value-of select="concat(substring(sitemap:lastmod,0,11),concat(' ', substring(sitemap:lastmod,12,8)))"/> (<xsl:value-of select="substring(sitemap:lastmod,24,8)"/>)
									</xsl:if>
								</td>
							</tr>
						</xsl:for-each>
					</table>
				</div>
				
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>
