using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewByOneCatListControl.Areas.Controls.Models
{
    public class NewByOneCatListConfigModel : ConfigControlModel
    {
        public NewByOneCatListConfigModel()
        {
            ListNewByCat = new List<SelectListItem>();
            SelectedNew = new List<QTTBTinBaiMoiByCatModel>();
            DisplayNumber = 4;
            CatTitleVN = "Văn bản chỉ đạo điều hành";
            CatTitleEN = "Directing and operating documents";
        }

        [CustomDisplayName("NewByCat_CatID")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = "";

        [CustomDisplayName("NewByCat_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 4;

        [CustomRequired]
        public string CatTitleVN { get; set; } = "Văn bản chỉ đạo điều hành";

        [CustomRequired]
        public string CatTitleEN { get; set; } = "Directing and operating documents";

        [JsonIgnore]
        public string CatName { get; set; } = "";

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListNewByCat { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}
