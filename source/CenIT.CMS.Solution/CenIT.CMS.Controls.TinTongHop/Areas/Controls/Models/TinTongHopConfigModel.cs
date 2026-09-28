using System;
using System.Collections.Generic;
using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using Newtonsoft.Json;

namespace CenIT.CMS.Controls.Controllers.Areas.Controls.Models
{
    public class TinTongHopConfigModel : ConfigControlModel
    {
        public TinTongHopConfigModel()
        {
            ListTinNoiBat = new List<QTTBNewsModel>();
        }

        //[CustomDisplayName("BannerTable_TagName")]
        //[JsonProperty("TagName")]
        //[CustomRequired]
        //public string TagName { get; set; } = ""; //Nhóm banner

        //[CustomDisplayName("BannerTable_BannerTitle")]
        //[CustomRequired]
        //public string BannerTitle { get; set; } = ""; ///Nội dung banner

        //[JsonIgnore]
        //public List<TU_BannerModel> SelectedTag { get; set; } = new List<TU_BannerModel>();

        [JsonIgnore]
        public List<QTTBNewsModel> ListTinNoiBat { get; set; }

        [JsonIgnore]
        public List<QTTBNewsModel> ListTinMoi { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}