using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.VanBanTraCuuControl.Areas.Controls.Models
{
    [Serializable]
    public class VanBanTraCuuConfigModel : ConfigControlModel
    {
        public VanBanTraCuuConfigModel()
        {
            Items = new List<VanBanTraCuuItemModel>();
            ListLoaiVanBan = new List<SelectListItem>();
        }

        [CustomDisplayName("Control_Title_VN")]
        public string TitleVN { get; set; } = "TRA CỨU VĂN BẢN";

        [CustomDisplayName("Control_Title_EN")]
        public string TitleEN { get; set; } = "DOCUMENT SEARCH";

        public List<VanBanTraCuuItemModel> Items { get; set; } = new List<VanBanTraCuuItemModel>();

        [JsonIgnore]
        public List<SelectListItem> ListLoaiVanBan { get; set; } = new List<SelectListItem>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}
