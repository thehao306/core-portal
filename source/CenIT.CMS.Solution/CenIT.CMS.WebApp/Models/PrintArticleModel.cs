using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CenIT.CMS.WebApp.Models
{
    public class PrintArticleModel
    {
        public string host { get; set; }
        public QTTBNewsModel TinBai { get; set; }
    }
}