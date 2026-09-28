using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewByCatSlideControl.Areas.Controls.Models
{
    public class NewByCatSlideConfigModel : ConfigControlModel
    {
        public NewByCatSlideConfigModel()
        {
            ListNewSlide = new List<SelectListItem>();
        }

        [CustomDisplayName("NewByCat_CatID")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = ""; //Nhóm chuyên mục

        public string CatTitle { get; set; } = "";// Tiêu đề chuyên mục

        // [Đa ngôn ngữ] Tiêu đề slide theo ngôn ngữ (giống TinTucControl).
        [CustomDisplayName("Control_Title_VN")]
        [JsonProperty("TitleVN")]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        [JsonProperty("TitleEN")]
        public string TitleEN { get; set; } = "";

        // [FIX] Đổi sang QTTBNewsModel để dùng được hàm GetByCatID có lọc theo culture (đa ngôn ngữ).
        [JsonIgnore]
        public List<QTTBNewsModel> SelectedNew { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListNewSlide { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}