using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.BannerAutoSlideControl.Areas.Controls.Models
{
    public class BannerAutoSlideConfigModel : ConfigControlModel
    {
        public BannerAutoSlideConfigModel()
        {
            ListBannerAutoSlide = new List<SelectListItem>();
        }

        [CustomDisplayName("BannerTable_TagName")]
        [JsonProperty("TagName")]
        [CustomRequired]
        public string TagName { get; set; } = ""; //Nhóm banner
        //[CustomDisplayName("BannerTable_BannerTitle")]
        //[CustomRequired]
        //public string BannerTitle { get; set; } = ""; ///Nội dung banner
        //[CustomDisplayName("Control_Title_VN")]
        //[CustomRequired]
        //public string TitleVN { get; set; } = "";

        //[CustomDisplayName("Control_Title_EN")]
        //[CustomRequired]
        //public string TitleEN { get; set; } = "";

        [JsonIgnore]
        public List<TU_BannerModel> SelectedTag { get; set; } = new List<TU_BannerModel>();

        [JsonIgnore]
        public List<SelectListItem> ListBannerAutoSlide { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}