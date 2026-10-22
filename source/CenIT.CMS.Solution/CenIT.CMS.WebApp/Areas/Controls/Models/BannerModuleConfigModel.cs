using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class BannerModuleConfigModel
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string TagName { get; set; }
        public int TagId { get; set; }
        public int PageSize { get; set; } = 5;
        public string ViewTemplate { get; set; } = "AutoSlide"; // Single, AutoSlide, Carousel, TableGrid

        public List<TU_BannerModel> ListBanners { get; set; } = new List<TU_BannerModel>();
    }
}
