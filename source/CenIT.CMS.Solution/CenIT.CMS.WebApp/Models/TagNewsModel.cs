using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CenIT.CMS.WebApp.Models
{
    public class TagNewsModel
    {
        public TagNewsModel(string htmlText) { this.TagNewsHtmlText = htmlText; }

        public string TagNewsHtmlText { get; set; }
    }
}