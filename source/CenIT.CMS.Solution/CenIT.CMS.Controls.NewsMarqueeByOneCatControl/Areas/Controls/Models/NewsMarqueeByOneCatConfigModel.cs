using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewsMarqueeByOneCatControl.Areas.Controls.Models
{
    public class NewsMarqueeByOneCatConfigModel : ConfigControlModel
    {
        public NewsMarqueeByOneCatConfigModel()
        {
            ListCat = new List<SelectListItem>();
        }

        [CustomDisplayName("Title_ChuyenMuc")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = ""; // chuyên mục

        [CustomDisplayName("News_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0;// Số hình hiển thị

        public string CatTitle { get; set; } = "";// Tiêu đề chuyên mục

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNews { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListCat { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}