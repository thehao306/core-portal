using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.CatThongBaoAutoSlideControl.Areas.Controls.Models
{
    public class CatThongBaoAutoSlideConfigModel : ConfigControlModel
    {
        public CatThongBaoAutoSlideConfigModel()
        {
            ListNewByCat = new List<SelectListItem>();
        }

        [CustomDisplayName("NewByCat_CatID")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = ""; //Nhóm chuyên mục

        [CustomDisplayName("CatAutoSlide_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0;// Số hình hiển thị

        public string CatTitle { get; set; } = "";// Tiêu đề chuyên mục

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListNewByCat { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }

        [CustomDisplayName("Control_Title_VN")]
        [CustomRequired]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        [CustomRequired]
        public string TitleEN { get; set; } = "";
    }
}