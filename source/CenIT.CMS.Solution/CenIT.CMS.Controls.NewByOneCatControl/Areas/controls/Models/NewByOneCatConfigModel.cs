using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewByOneCatControl.Areas.Controls.Models
{
    public class NewByOneCatConfigModel : ConfigControlModel
    {
        public NewByOneCatConfigModel()
        {
            ListNewByCat = new List<SelectListItem>();
        }

        [CustomDisplayName("NewByCat_CatID")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = ""; //Nhóm chuyên mục

        [CustomDisplayName("NewByCat_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0;// Số hình hiển thị

        [CustomRequired]
        public string CatTitleVN { get; set; } = "";// tiêu đề tiếng Việt
        [CustomRequired]
        public string CatTitleEN { get; set; } = "";// tiêu đề tiếng Anh

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListNewByCat { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}