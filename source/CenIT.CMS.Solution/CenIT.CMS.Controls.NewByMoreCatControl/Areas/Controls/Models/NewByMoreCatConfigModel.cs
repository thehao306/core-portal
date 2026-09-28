using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Core.Models;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.NewByMoreCatControl.Areas.Controls.Models
{
    public class NewByMoreCatConfigModel : ConfigControlModel
    {
        public NewByMoreCatConfigModel()
        {
            ListNewByMoreCat_1 = new List<SelectListItem>();
            ListNewByMoreCat_2 = new List<SelectListItem>();
            ListNewByMoreCat_3 = new List<SelectListItem>();
            ListNewByMoreCat_GetAll = new List<SelectListItem>();
        }

        [CustomDisplayName("NewByCat_CatID")]
        [JsonProperty("CatID_1")]
        [CustomRequired]
        public string CatID_1 { get; set; } = null; //Nhóm chuyên mục 1

        [CustomDisplayName("NewByCat_CatID2")]
        [JsonProperty("CatID_2")]
        public string CatID_2 { get; set; } = null; //Nhóm chuyên mục 2

        [CustomDisplayName("NewByCat_CatID3")]
        [JsonProperty("CatID_3")]
        public string CatID_3 { get; set; } = null; //Nhóm chuyên mục 3

        public string CatTitle_1 { get; set; } = "";// Tiêu đề chuyên mục 1
        public string CatTitle_2 { get; set; } = "";// Tiêu đề chuyên mục 2
        public string CatTitle_3 { get; set; } = "";// Tiêu đề chuyên mục 3

        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew_1 { get; set; } = new List<QTTBTinBaiMoiByCatModel>();
        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew_2 { get; set; } = new List<QTTBTinBaiMoiByCatModel>();
        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew_3 { get; set; } = new List<QTTBTinBaiMoiByCatModel>();
        [JsonIgnore]
        public List<QTTBTinBaiMoiByCatModel> SelectedNew_All { get; set; } = new List<QTTBTinBaiMoiByCatModel>();

        [JsonIgnore]
        public List<SelectListItem> ListNewByMoreCat_1 { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListNewByMoreCat_2 { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListNewByMoreCat_3 { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListNewByMoreCat_GetAll { get; set; } = new List<SelectListItem>();
        //Danh sách các chuyên mục
        public List<ObjectNewsModel> ObjectNewsModels { get; set; } = new List<ObjectNewsModel>();

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }

    }

    //Model Category
    public class ObjectNewsModel
    {
        public string CatID { get; set; }
        public string CatName { get; set; }
        public List<QTTBTinBaiMoiByCatModel> News { get; set; } = new List<QTTBTinBaiMoiByCatModel>();
        public List<SelectListItem> ListNewByMoreCat = new List<SelectListItem>();
    }
}