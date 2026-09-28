using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.TinTucControl.Areas.Controls.Models
{
    public class TinTucConfigModel : ConfigControlModel
    {
        public TinTucConfigModel()
        {
            ListNewByCat = new List<SelectListItem>();
        }

        [CustomDisplayName("NewByCat_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0;// Số hình hiển thị

        public string CatTitle { get; set; } = "";// Tiêu đề chuyên mục

        [JsonIgnore]
        public List<QTTBNewsModel> SelectedNew { get; set; }

        [CustomDisplayName("Control_Title_VN")]
        [CustomRequired]
        public string TitleVN { get; set; } = "";

        [CustomDisplayName("Control_Title_EN")]
        [CustomRequired]
        public string TitleEN { get; set; } = "";

        // [ViewMore] URL dich khi bam TIEU DE hoac nut "Xem them".
        // Cau hinh rieng cho tung ngon ngu, vd:
        //   UrlVN = /vi-vn/chuyen-muc/tin-tuc-su-kien
        //   UrlEN = /en-us/chuyen-muc/tin-tuc-su-kien
        // De trong -> khong hien nut, tieu de khong bam duoc.
        // KHONG dung CustomDisplayName vi message nam trong DB,
        // key moi chua co se tra ve chuoi rong -> nhan bi trong.
        [JsonProperty("UrlVN")]
        public string UrlVN { get; set; } = "";

        [JsonProperty("UrlEN")]
        public string UrlEN { get; set; } = "";

        [JsonIgnore]
        public List<SelectListItem> ListNewByCat { get; set; } = new List<SelectListItem>();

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