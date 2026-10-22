using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class NotificationConfigModel
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string Title { get; set; } = "Thông Báo";
        public int PageSize { get; set; } = 5;
        public string ViewTemplate { get; set; } = "StandardList"; // StandardList, AutoSlide, MarqueeTicker

        public List<QTTBNewsModel> ListNotifications { get; set; } = new List<QTTBNewsModel>();
    }
}
