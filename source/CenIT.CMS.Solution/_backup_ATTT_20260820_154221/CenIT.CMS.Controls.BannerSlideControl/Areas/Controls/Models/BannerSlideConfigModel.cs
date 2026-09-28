using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;

namespace CenIT.CMS.Controls.BannerSlideControl.Areas.Controls.Models
{
    public class BannerSlideConfigModel : ConfigControlModel
    {
        public BannerSlideConfigModel()
        {
            ListBannerSlide = new List<SelectListItem>();
        }

        [CustomDisplayName("BannerTable_TagName")]
        [JsonProperty("TagName")]
        [CustomRequired]
        public string TagName { get; set; } = ""; //Nhóm banner

        //[CustomDisplayName("BannerTable_BannerTitle")]
        //[CustomRequired]
        //public string BannerTitle { get; set; } = ""; ///Nội dung banner
        // [FIX] Bỏ [CustomRequired]: tiêu đề banner là TÙY CHỌN (banner có thể không cần tiêu đề).
        // Trước đây bắt buộc cả VN+EN nên bỏ trống -> ModelState invalid -> KHÔNG lưu được config.
        [CustomDisplayName("Control_Title_VN")]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        public string TitleEN { get; set; } = "";
        [JsonIgnore]
        public List<TU_BannerModel> SelectedTag { get; set; } = new List<TU_BannerModel>();

        [JsonIgnore]
        public List<SelectListItem> ListBannerSlide { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}