using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.TinTucHienThiDangLuoiControl.Areas.Controls.Models
{
    public class TinTucHienThiDangLuoiConfigModel : ConfigControlModel
    {
        public TinTucHienThiDangLuoiConfigModel()
        {
            ListNewByCat = new List<SelectListItem>();
        }


        [CustomDisplayName("CatAutoSlide_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0;// Số hình hiển thị

        public string CatTitle { get; set; } = "";// Tiêu đề chuyên mục

        [JsonIgnore]
        public List<QTTBNewsModel> SelectedNew { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListNewByCat { get; set; } = new List<SelectListItem>();

        [CustomDisplayName("Control_Title_VN")]
        [CustomRequired]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        [CustomRequired]
        public string TitleEN { get; set; } = "";

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }


        [CustomDisplayName("QuanTriTinBai_CatName")]
        public string ChuyenMucIDs { get; set; }

        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
    }
}