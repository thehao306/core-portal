using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class ArticleViewModel
    {
        public string Mode { get; set; } = "Detail"; // Detail, Category, Search
        public QTTBNewsModel Article { get; set; }
        public List<QTTBNewsModel> ListArticles { get; set; } = new List<QTTBNewsModel>();
        public List<QTTBNewsModel> RelatedNews { get; set; } = new List<QTTBNewsModel>();
        public QTTBChuyenMucModel Category { get; set; }
        public string Keyword { get; set; }
        public int TotalItems { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
