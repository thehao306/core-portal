using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;

namespace CenIT.CMS.Controls.DiSanVanHoaControl.Areas.Controls.Models
{
    public class DiSanVanHoaConfigModel : ConfigControlModel
    {
        public DiSanVanHoaConfigModel()
        {
            ListNewSlideCDT = new List<SelectListItem>();
            ListNewSlideLHDT = new List<SelectListItem>();
            ListNewSlideDB = new List<SelectListItem>();
        }

        [CustomDisplayName("TenCapDiTich_Label")]
        public int CapDiTich_ID { get; set; }

        [CustomDisplayName("TenLoaiHinhDiTich_Label")]
        public int LoaiDiSanVH_ID { get; set; }

        [CustomDisplayName("TenDiaBan_Label")]
        public int DiaBan_ID { get; set; }

        [CustomDisplayName("Control_Title_VN")]
        [CustomRequired]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        [CustomRequired]
        public string TitleEN { get; set; } = "";

        [CustomDisplayName("SoLuong_Title")]
        public int SoLuong { get; set; }

        [JsonIgnore]
        public List<DSVH_DiSanVanHoaByCapDiTichModel> SelectedNew { get; set; }

        public string SeeMoreUrl { get; set; }


        [JsonIgnore]
        public List<SelectListItem> ListNewSlideCDT { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListNewSlideLHDT { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListNewSlideDB { get; set; } = new List<SelectListItem>();


        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}