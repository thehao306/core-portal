using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using System;

namespace CenIT.CMS.Controls.GopYNhanh.Areas.Controls.Models
{
    public class GopYNhanhConfigModel : ConfigControlModel
    {
        public GopYNhanhConfigModel()
        {
        }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}