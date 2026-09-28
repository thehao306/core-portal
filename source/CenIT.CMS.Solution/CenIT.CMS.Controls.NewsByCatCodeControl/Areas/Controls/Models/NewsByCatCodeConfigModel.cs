using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewsByCatCodeControl.Areas.Controls.Models
{
    public class NewsByCatCodeConfigModel : ConfigControlModel
    {
        public NewsByCatCodeConfigModel()
        {
        }

        [CustomDisplayName("News_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0; // Số lượng hiển thị

        [CustomDisplayName("News_CatCode")]
        //[JsonProperty("CatCode")]
        [CustomRequired]
        public string CatCode { get; set; } = ""; // Code chuyên mục
        
        [CustomDisplayName("News_CatCodeTitle")]
        [CustomRequired]
        public string ModTitle { get; set; } = "";// Tiêu đề control

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNews { get; set; } // DS tin hiển thị

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}