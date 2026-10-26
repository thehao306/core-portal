# -*- coding: utf-8 -*-
"""
Generate 300-DPI visual architecture & UI guide diagram for HDSD 20:
Multi-Category, Multi-Genre & Multi-Portal News Publishing
Output: docs/images/hdsd_20_multi_category_genre_portal_news.png
"""
import os
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch

OUT_PATHS = [
    r"D:\MyProject\core_PortalWebsite\docs\images\hdsd_20_multi_category_genre_portal_news.png",
    r"c:\Users\K\Downloads\Telegram Desktop\e89c8e99-b9c2-4aef-a93f-a883c786d721\Tài liệu đồng bộ giấy tờ\docs\images\hdsd_20_multi_category_genre_portal_news.png",
]


def draw_box(ax, x, y, w, h, title, lines, header_bg="#1e40af", body_bg="#f8fafc", border_col="#3b82f6"):
    # Body
    body = FancyBboxPatch(
        (x, y),
        w,
        h,
        boxstyle="round,pad=0.012,rounding_size=0.02",
        linewidth=1.8,
        edgecolor=border_col,
        facecolor=body_bg,
    )
    ax.add_patch(body)
    # Header
    hh = 0.055
    hdr = FancyBboxPatch(
        (x, y + h - hh),
        w,
        hh,
        boxstyle="round,pad=0.008,rounding_size=0.018",
        linewidth=1.2,
        edgecolor=border_col,
        facecolor=header_bg,
    )
    ax.add_patch(hdr)
    ax.text(
        x + w / 2,
        y + h - hh / 2,
        title,
        ha="center",
        va="center",
        fontsize=10.5,
        fontweight="bold",
        color="white",
    )
    # Lines
    start_y = y + h - hh - 0.032
    line_step = (h - hh - 0.045) / max(len(lines), 1)
    for idx, line in enumerate(lines):
        ly = start_y - idx * min(line_step, 0.038)
        ax.text(
            x + 0.016,
            ly,
            line,
            ha="left",
            va="top",
            fontsize=8.8,
            color="#0f172a",
        )


def main():
    fig, ax = plt.subplots(figsize=(16, 10), dpi=300)
    ax.set_xlim(0, 1)
    ax.set_ylim(0, 1)
    ax.axis("off")
    fig.patch.set_facecolor("#eef2ff")

    # Main Title Banner
    title_banner = FancyBboxPatch(
        (0.02, 0.905),
        0.96,
        0.075,
        boxstyle="round,pad=0.01,rounding_size=0.02",
        linewidth=2,
        edgecolor="#1e3a8a",
        facecolor="#1e3a8a",
    )
    ax.add_patch(title_banner)
    ax.text(
        0.5,
        0.952,
        "KIẾN TRÚC & GIAO DIỆN ĐĂNG BÀI VIẾT ĐA CHUYÊN MỤC - ĐA THỂ LOẠI - ĐA CỔNG (MULTI-PORTAL)",
        ha="center",
        va="center",
        fontsize=14,
        fontweight="bold",
        color="white",
    )
    ax.text(
        0.5,
        0.922,
        "Core Portal Website (CenIT.CMS) — 1 bài viết thuộc N Chuyên mục, M Thể loại và xuất bản liên thông trên P Portal (3 vị trí nhận biết & thao tác)",
        ha="center",
        va="center",
        fontsize=9.8,
        color="#bfdbfe",
    )

    # Top Row: 3 UI Locations where Editors see & configure Multi-Category, Multi-Genre & Multi-Portal
    draw_box(
        ax,
        0.02,
        0.50,
        0.305,
        0.375,
        "VỊ TRÍ 1: FORM THÊM / SỬA TIN BÀI\n(/BackEnd/DetailNews — _TinBai.cshtml)",
        [
            "1. Chuyên mục [Badge: Đa chuyên mục]:",
            "   • Select2 Multi-select (#SelectedCatIds)",
            "   • Chọn 1 hoặc nhiều chuyên mục cùng lúc",
            "   • Chuyên mục đầu tiên làm CatID chính (SEO URL)",
            "2. Thể loại [Badge: Đa thể loại]:",
            "   • Select2 Multi-select (#SelectedTheLoaiIds)",
            "   • Gắn đồng thời nhiều thể loại (Tin TH, Ảnh...)",
            "3. Khung Xuất bản liên thông Đa Cổng:",
            "   • Nhúng _MultiPortalPublishWidget.cshtml",
            "   • 3 chế độ: Chỉ Portal hiện tại / Chọn nhiều / Tất cả",
        ],
        header_bg="#0284c7",
        body_bg="#ffffff",
        border_col="#0284c7",
    )

    draw_box(
        ax,
        0.347,
        0.50,
        0.305,
        0.375,
        "VỊ TRÍ 2: DANH SÁCH QUẢN LÝ TIN BÀI\n(/BackEnd/ManagerNews — Index.cshtml & JS)",
        [
            "1. Cột 'Chuyên mục & Thể loại' (18% width):",
            "   • Hiển thị các badge màu xanh (badge-info)",
            "     cho TẤT CẢ chuyên mục của bài viết",
            "   • Hiển thị các badge màu xám (badge-secondary)",
            "     cho TẤT CẢ thể loại của bài viết",
            "2. Cột 'Portal xuất bản' (16% width):",
            "   • Hiển thị các badge màu xanh lá (badge-success)",
            "     với icon quả địa cầu cho từng Portal",
            "   • Giúp BBT nhìn ngay bài viết đang đăng ở",
            "     những cổng nào ngay trên bảng danh sách!",
        ],
        header_bg="#059669",
        body_bg="#ffffff",
        border_col="#059669",
    )

    draw_box(
        ax,
        0.674,
        0.50,
        0.305,
        0.375,
        "VỊ TRÍ 3: POPUP XEM CHI TIẾT & DUYỆT BÀI\n(/BackEnd/ManagerNews/Detail — _ThongTinCoBan)",
        [
            "1. Dòng 'Chuyên mục (Đa chuyên mục)':",
            "   • Hiển thị đầy đủ danh sách badge Chuyên mục",
            "2. Dòng 'Thể loại (Đa thể loại)':",
            "   • Hiển thị đầy đủ danh sách badge Thể loại",
            "3. Dòng 'Portal xuất bản':",
            "   • Hiển thị badge các Cổng thành phần đang đăng",
            "4. Tích hợp Widget Xuất bản Đa Cổng trực tiếp:",
            "   • Cho phép Tổng biên tập tích chọn thêm/bớt",
            "     Portal và bấm 'Lưu cấu hình Đa Cổng' ngay",
            "     trong cửa sổ Xem chi tiết mà không cần mở form Sửa",
        ],
        header_bg="#7c3aed",
        body_bg="#ffffff",
        border_col="#7c3aed",
    )

    # Bottom Row: C# Controller + SQL N-N Schema & Stored Procedures
    draw_box(
        ax,
        0.02,
        0.06,
        0.46,
        0.38,
        "TẦNG CONTROLLER & MODEL (C# ASP.NET MVC)",
        [
            "• QTTBNewsModel.cs:",
            "  + SelectedCatIds (List<int>), CatIDsCsv, CatName (chuỗi tổng hợp)",
            "  + SelectedTheLoaiIds (List<int>), TheLoaiIDsCsv, TheLoai_Name",
            "  + PortalIDsCsv, PortalNames, MultiPortal_ScopeMode, MultiPortal_PortalIds",
            "• DetailNewsController.cs (Index):",
            "  + Nạp CatIDsCsv -> SelectedCatIds & TheLoaiIDsCsv -> SelectedTheLoaiIds",
            "• ManagerNewsController.cs (Save):",
            "  + Lưu bài viết gốc + Gọi dbo.p_News_SaveMultiMeta đồng bộ tự động",
            "• MultiPortalPublishController.cs:",
            "  + GET /MultiPortalPublish/Widget & GetPortalsForContent",
            "  + POST /MultiPortalPublish/SaveContentPortals (CSRF + Auth Guard)",
        ],
        header_bg="#1e293b",
        body_bg="#f8fafc",
        border_col="#334155",
    )

    draw_box(
        ax,
        0.52,
        0.06,
        0.46,
        0.38,
        "TẦNG CSDL SQL SERVER (BẢNG ÁNH XẠ N-N & STORED PROCEDURES)",
        [
            "• 3 Bảng ánh xạ N-N (Quan hệ Nhiều - Nhiều):",
            "  1) dbo.News_News_Categories (NewsId, CatID, IsPrimary, DisplayOrder)",
            "  2) dbo.News_News_TheLoais   (NewsId, TheLoai_ID, IsPrimary, DisplayOrder)",
            "  3) dbo.News_News_Portals    (NewsId, PortalId, ApprovalStatus, IsPrimaryPortal)",
            "• Stored Procedure lưu đồng bộ:",
            "  + dbo.p_News_SaveMultiMeta (@NewsId, @CatIdsCsv, @TheLoaiIdsCsv, @PortalIdsCsv...)",
            "• Stored Procedures truy vấn đa chuyên mục & đa cổng:",
            "  + dbo.News_NewsByID: Trả về CatIDsCsv, TheLoaiIDsCsv, PortalIDsCsv, PortalNames",
            "  + dbo.News_NewsByCat & News_News_GetAllByCatIDRelates: Lọc bài theo",
            "    bảng N-N dbo.News_News_Categories & dbo.News_News_Portals",
        ],
        header_bg="#b45309",
        body_bg="#fffbeb",
        border_col="#d97706",
    )

    # Connecting Arrows
    arrow_kw = dict(arrowstyle="->,head_width=0.4,head_length=0.4", lw=2.2, color="#1d4ed8")
    ax.annotate("", xy=(0.25, 0.44), xytext=(0.17, 0.50), arrowprops=arrow_kw)
    ax.annotate("", xy=(0.35, 0.44), xytext=(0.50, 0.50), arrowprops=arrow_kw)
    ax.annotate("", xy=(0.75, 0.44), xytext=(0.82, 0.50), arrowprops=arrow_kw)
    ax.annotate("", xy=(0.52, 0.25), xytext=(0.48, 0.25), arrowprops=dict(arrowstyle="<->,head_width=0.4,head_length=0.4", lw=2.4, color="#b45309"))

    ax.text(
        0.5,
        0.018,
        "Tài liệu HDSD 20 — Hệ thống Core Portal Website (Độ phân giải 300 DPI - Chuẩn ATTT & Kiến trúc Đa Cổng)",
        ha="center",
        va="center",
        fontsize=9,
        style="italic",
        color="#475569",
    )

    for out_path in OUT_PATHS:
        os.makedirs(os.path.dirname(out_path), exist_ok=True)
        fig.savefig(out_path, dpi=300, bbox_inches="tight")
        print(f"Saved 300-DPI diagram: {out_path}")

    plt.close(fig)


if __name__ == "__main__":
    main()
