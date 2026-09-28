using System;
using System.Collections.Generic;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBQuanLyRSSModel : BaseModel
    {
        public int? RSS_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("QuanTriTinBai_URL_RSS")]
        public string URL_RSS { get; set; }
        [CustomRequired]
        [CustomDisplayName("QuanTriTinBai_News_Category_ID")]
        public string News_Category_ID { get; set; }
        public List<QTTBDanhSachCategoryModel> lst_Category_ID = new List<QTTBDanhSachCategoryModel>();
        public string UserCreated { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime DateUpdated { get; set; }
        public string CatName { get; set; } = "";
        public new int? TotalRow { get; set; } = 0;
    }
}