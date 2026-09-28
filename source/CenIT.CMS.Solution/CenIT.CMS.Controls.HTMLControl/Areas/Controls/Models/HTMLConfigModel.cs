using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerHTML;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.HTMLControl.Areas.Controls.Models
{
    public class HTMLConfigModel : ConfigControlModel
    {
        public HTMLConfigModel()
        {
            ListHTML_VN = new List<SelectListItem>();
            ListHTML_EN = new List<SelectListItem>();
        }

        [JsonProperty("KeyHTML_VN")]
        [CustomDisplayName("HTML_KeyHTML_VN")]
        [CustomRequired]
        public string KeyHTML_VN { get; set; }

        [JsonProperty("KeyHTML_EN")]
        [CustomDisplayName("HTML_KeyHTML_EN")]
        [CustomRequired]
        public string KeyHTML_EN { get; set; }

        [JsonIgnore]
        public ManagerHTMLModel SelectedContent { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListHTML_VN { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListHTML_EN { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}