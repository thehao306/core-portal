using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using Newtonsoft.Json;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.ThongBaoSlideControl.Areas.Controls.Models
{
    public class ThongBaoSlideConfigModel : ConfigControlModel
    {
        public ThongBaoSlideConfigModel()
        {
            ListThongBaoSlide = new List<SelectListItem>();
        }

        //[CustomDisplayName("Banner_Banner")]
        //[JsonProperty("ThongBaoSlideId")]
        //[CustomRequired]
        //public int? ThongBaoSlideId { get; set; }

        public List<QTTBNewsModel> ThongBaoSlides { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListThongBaoSlide { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
        [CustomDisplayName("ThongBao_TextColor_Label")]
        public string TextColor { get; set; }
        [CustomDisplayName("ThongBao_BgColor_Label")]
        public string BgColor { get; set; }

        [CustomDisplayName("ThongBao_FontSize_Label")]
        public int? FontSize { get; set; } = 18;
        [CustomDisplayName("ThongBao_PageSize_Label")]
        public int PageSize { get; set; } = 1;
    }
}