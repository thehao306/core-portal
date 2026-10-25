using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class NotificationConfigModel : IMultiPortalControlConfig
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string Title { get; set; } = "Thông Báo";
        public int PageSize { get; set; } = 5;
        public string ViewTemplate { get; set; } = "StandardList"; // StandardList, AutoSlide, MarqueeTicker

        // Cấu hình áp dụng cho 1 hoặc nhiều Portal (Mục 6)
        public int PortalScopeMode { get; set; } = 0;
        public string TargetPortalIds { get; set; } = "0";

        public List<QTTBNewsModel> ListNotifications { get; set; } = new List<QTTBNewsModel>();
    }
}
