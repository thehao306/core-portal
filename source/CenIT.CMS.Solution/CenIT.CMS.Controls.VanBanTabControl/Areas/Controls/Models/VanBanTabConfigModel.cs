using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;

namespace CenIT.CMS.Controls.VanBanTabControl.Areas.Controls.Models
{
    [Serializable]
    public class VanBanTabConfigModel : ConfigControlModel
    {
        public VanBanTabConfigModel()
        {
            DisplayNumber = 5;
            ShowTabVanBanMoi = true;
            TitleTabVanBanMoiVN = "VĂN BẢN MỚI";
            TitleTabVanBanMoiEN = "LATEST DOCUMENTS";
            Items = new List<VanBanTabItemModel>();
            ListVanBanMoi = new List<VbVanBanModel>();
            ListChuyenMuc = new List<SelectListItem>();
        }

        [JsonProperty("DisplayNumber")]
        [Range(1, 50, ErrorMessage = "Số lượng hiển thị mỗi tab phải từ 1 đến 50")]
        public int DisplayNumber { get; set; } = 5;

        // Cấu hình Tab Văn bản mới
        [JsonProperty("ShowTabVanBanMoi")]
        public bool ShowTabVanBanMoi { get; set; } = true;

        [JsonProperty("TitleTabVanBanMoiVN")]
        public string TitleTabVanBanMoiVN { get; set; } = "VĂN BẢN MỚI";

        [JsonProperty("TitleTabVanBanMoiEN")]
        public string TitleTabVanBanMoiEN { get; set; } = "LATEST DOCUMENTS";

        // Danh sách các tab chuyên mục tùy chỉnh
        [JsonProperty("Items")]
        public List<VanBanTabItemModel> Items { get; set; } = new List<VanBanTabItemModel>();

        [JsonIgnore]
        public List<VbVanBanModel> ListVanBanMoi { get; set; } = new List<VbVanBanModel>();

        [JsonIgnore]
        public List<SelectListItem> ListChuyenMuc { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}
