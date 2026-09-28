using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewsHorizontalOneCatControl.Areas.Controls.Models
{
    public class NewsHorizontalOneCatConfigModel : ConfigControlModel
    {
        public NewsHorizontalOneCatConfigModel()
        {
            ListCat = new List<SelectListItem>();
        }

        [CustomDisplayName("Title_ChuyenMuc")]
        [JsonProperty("CatID")]
        [CustomRequired]
        public string CatID { get; set; } = ""; // chuyên mục được chọn

        [CustomDisplayName("News_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 1; // số tin hiển thị

        [CustomDisplayName("Delay")]
        [CustomRequired]
        public int Delay { get; set; } = 50; // thời gian dừng lại giữa mỗi bước di chuyển ("nhịp chạy": đơn vị ms)

        [CustomDisplayName("Amount")]
        [CustomRequired]
        public int Amount { get; set; } = 5; // khoảng cách mỗi bước di chuyển ("bước chạy": đơn vị pixel)

        [CustomDisplayName("Direction")]
        [CustomRequired]
        public string Direction { get; set; } = "left"; // hướng di chuyển ("hướng chạy": left, right, up, down)

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNews { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListCat { get; set; } = new List<SelectListItem>();

        [JsonIgnore]
        public List<SelectListItem> ListDirection { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}