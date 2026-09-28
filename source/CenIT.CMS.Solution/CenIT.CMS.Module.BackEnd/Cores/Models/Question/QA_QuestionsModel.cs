using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Question
{
    public class QA_QuestionsModel : BaseModel
    {
        public Guid QuestionId { get; set; }
        [CustomRequired]
        [CustomDisplayName("QA_QuestionCate_Title")]
        public int QuestionCateId { get; set; }
        [CustomRequired]
        [CustomDisplayName("QA_Question")]
        public string Title { get; set; }
        [CustomDisplayName("QA_Question_Content")]
        public string Contents { get; set; }
        [CustomRequired]
        [CustomDisplayName("Option_Label_Name")]
        public string AnswerContents { get; set; }
        [CustomDisplayName("HienThi")]
        public bool Show { get; set; } = false;
        [CustomRequired]
        [CustomDisplayName("Language_Title")]
        public string LanguageKey { get; set; } = "vi-VN";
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

        public List<SelectListItem> lstCate { get; set; } = new List<SelectListItem>();
        public string QuestionCateName { get; set; }
    }
    public class QA_QuestionsSearchModel
    {
        public string LanguageKey { get; set; }
        public string TuKhoa { get; set; }
        public int Show { get; set; } = -1;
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