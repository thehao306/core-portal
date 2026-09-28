using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Question
{
    public class QA_QuestionCateModel : BaseModel
    {
        public int QuestionCateId { get; set; }
        [CustomRequired]
        [CustomDisplayName("Language_Title")]
        public string LanguageKey { get; set; } = "vi-vn";
        //public DateTime? CreatedOn { get; set; }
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
        [CustomRequired]
        [CustomDisplayName("QA_QuestionCateName")]
        public string QuestionCateName { get; set; }
    }
}