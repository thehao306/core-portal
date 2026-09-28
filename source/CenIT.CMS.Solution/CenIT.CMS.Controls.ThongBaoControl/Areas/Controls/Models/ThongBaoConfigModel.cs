using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using Newtonsoft.Json;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.ThongBaoControl.Areas.Controls.Models
{
    public class ThongBaoConfigModel : ConfigControlModel
    {
        public ThongBaoConfigModel()
        {
            ListThongBao = new List<SelectListItem>();
        }

        [CustomDisplayName("ThongBao_Title")]
        [JsonProperty("ThongBaoId")]
        [CustomRequired]
        public int? ThongBaoId { get; set; }

        [JsonIgnore]
        public TU_BannerModel SelectedThongBao { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListThongBao { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
        [CustomDisplayName("ThongBao_BgColor_Label")]
        public string BgColor { get; set; }
        [CustomDisplayName("ThongBao_TextColor_Label")]
        public string TextColor { get; set; }
        [CustomDisplayName("ThongBao_IsShowTitle_Label")]
        public bool IsShowTitle { get; set; } = true;
    }
}