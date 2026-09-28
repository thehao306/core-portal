using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;

namespace CenIT.CMS.Controls.BannerTableControl.Areas.Controls.Models
{
    public class BannerTableConfigModel : ConfigControlModel
    {
        public BannerTableConfigModel()
        {
            ListBannerTable = new List<SelectListItem>();
        }

        [CustomDisplayName("BannerTable_TagName")]
        [JsonProperty("TagName")]
        [CustomRequired]
        public string TagName { get; set; } = ""; //Nhóm banner

        [CustomDisplayName("BannerTable_BannerTitle")]
        //[CustomRequired]
        public string BannerTitle { get; set; } = ""; ///Nội dung banner

        [JsonIgnore]
        public List<TU_BannerModel> SelectedTag { get; set; } = new List<TU_BannerModel>();

        [JsonIgnore]
        public List<SelectListItem> ListBannerTable { get; set; } = new List<SelectListItem>();

        [CustomDisplayName("Control_Title_VN")]
        [CustomRequired]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        [CustomRequired]
        public string TitleEN { get; set; } = "";

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}