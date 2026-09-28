using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;

namespace CenIT.CMS.Controls.VanBanNewControl.Areas.Controls.Models
{
    public class VanBanNewConfigModel : ConfigControlModel
    {
        public VanBanNewConfigModel()
        {
            TitleVN = "VĂN BẢN MỚI NHẤT";
            TitleEN = "LATEST DOCUMENTS";
            SeeMoreVN = "Xem thêm";
            SeeMoreEN = "View more";
            DisplayNumber = 5;
            SelectedVanBan = new List<VbVanBanModel>();
            ListVanBanNew = new List<SelectListItem>();
        }

        [JsonProperty("TitleVN")]
        public string TitleVN { get; set; } = "VĂN BẢN MỚI NHẤT";

        [JsonProperty("TitleEN")]
        public string TitleEN { get; set; } = "LATEST DOCUMENTS";

        [JsonProperty("SeeMoreVN")]
        public string SeeMoreVN { get; set; } = "Xem thêm";

        [JsonProperty("SeeMoreEN")]
        public string SeeMoreEN { get; set; } = "View more";

        [JsonProperty("DisplayNumber")]
        [Range(1, 100, ErrorMessage = "Số lượng hiển thị phải từ 1 đến 100")]
        public int DisplayNumber { get; set; } = 5;

        [JsonIgnore]
        public List<VbVanBanModel> SelectedVanBan { get; set; } = new List<VbVanBanModel>();

        [JsonIgnore]
        public List<SelectListItem> ListVanBanNew { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}