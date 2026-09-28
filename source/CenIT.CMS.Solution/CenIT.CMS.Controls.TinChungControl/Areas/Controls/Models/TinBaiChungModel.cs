using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.TinBaiChungControl.Areas.Controls.Models
{
    public class TinBaiChungConfigModel : ConfigControlModel
    {
        public TinBaiChungConfigModel()
        {
            ListNewSlide = new List<SelectListItem>();
        }

        [CustomDisplayName("NewByCat_CatID")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = ""; //Nhóm chuyên mục

        public string CatTitle { get; set; } = "";// Tiêu đề chuyên mục

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListNewSlide { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}