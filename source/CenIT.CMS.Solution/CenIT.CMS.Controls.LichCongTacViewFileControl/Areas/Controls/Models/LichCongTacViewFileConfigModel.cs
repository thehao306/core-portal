using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.LichCongTacViewFileControl.Areas.Controls.Models
{
    public class LichCongTacViewFileConfigModel : ConfigControlModel
    {
        public LichCongTacViewFileConfigModel()
        {
            //ListLichCongTacViewFile = new List<SelectListItem>();
        }

        //[JsonIgnore]
        //public List<VbVanBanMoiModel> SelectedVanBan { get; set; } = new List<VbVanBanMoiModel>();

        //[JsonIgnore]
        //public List<SelectListItem> ListLichCongTacViewFile { get; set; } = new List<SelectListItem>();

        //[CustomDisplayName("LichCongTacViewFile_DisplayNumber")]
        //[CustomRequired]
        //public int DisplayNumber { get; set; } = 0;// Số file hiển thị

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}