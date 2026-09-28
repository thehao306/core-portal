using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using Newtonsoft.Json;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.TinXemNhieuControl.Areas.Controls.Models
{
    public class TinXemNhieuConfigModel : ConfigControlModel
    {
        public TinXemNhieuConfigModel()
        {
            ListTinXemNhieu = new List<SelectListItem>();
        }

        //[CustomDisplayName("Banner_Banner")]
        //[JsonProperty("TinXemNhieuId")]
        //[CustomRequired]
        //public int? TinXemNhieuId { get; set; }

        public List<QTTBNewsModel> TinXemNhieus { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListTinXemNhieu { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
        [CustomDisplayName("TinXemNhieu_PageSize_Label")]
        public int PageSize { get; set; } = 1;
    }
}