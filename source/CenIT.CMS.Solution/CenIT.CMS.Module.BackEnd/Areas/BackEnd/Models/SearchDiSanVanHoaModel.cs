using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class SearchDiSanVanHoaModel
    {
        public string TuKhoa { get; set; }
        
        public string LanguageKey { get; set; }

        public List<SelectListItem> lstNgonNgu { get; set; } = new List<SelectListItem>()
        {
             new SelectListItem
            {
                Text = "Tiếng Việt",
                Value = "vi-vn"
            },
                new SelectListItem
            {
                Text = "Tiếng Anh",
                Value = "en-us"
            }
        };

    }
}