using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.BannerControl.Areas.Controls.Models
{
    public class BannerConfigModel : ConfigControlModel
    {
        public BannerConfigModel()
        {
            ListBanner = new List<SelectListItem>();
        }

        [CustomDisplayName("Control_Title")]
        public string Title { get; set; }

        [CustomDisplayName("Control_Title_EN")]
        public string TitleEN { get; set; }

        [CustomDisplayName("Banner_Banner")]
        [JsonProperty("BannerId")]
        [CustomRequired]
        public int? BannerId { get; set; }
        [JsonIgnore]
        public List<SelectListItem> ListBanner { get; set; }

        [JsonIgnore]
        public TU_BannerModel SelectedBanner { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}