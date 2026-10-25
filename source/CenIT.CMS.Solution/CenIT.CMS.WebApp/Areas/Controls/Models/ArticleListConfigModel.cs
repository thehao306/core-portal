using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class ArticleListConfigModel : IMultiPortalControlConfig
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string Title { get; set; }
        public string CategoryIds { get; set; }
        public int PageSize { get; set; } = 6;
        public string ViewTemplate { get; set; } = "FeaturedLeftListRight";
        public string OrderBy { get; set; } = "Newest"; // Newest, TopView, Featured

        public bool ShowDate { get; set; } = true;
        public bool ShowSummary { get; set; } = true;
        public bool ShowThumb { get; set; } = true;

        // Cấu hình áp dụng cho 1 hoặc nhiều Portal (Mục 6)
        public int PortalScopeMode { get; set; } = 0;
        public string TargetPortalIds { get; set; } = "0";

        // Dữ liệu tin bài hiển thị tại runtime
        public List<QTTBNewsModel> ListNews { get; set; } = new List<QTTBNewsModel>();
        public List<QTTBChuyenMucModel> ListCategories { get; set; } = new List<QTTBChuyenMucModel>();
    }
}
