using System;
using System.Collections.Generic;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat
{
    public class SurveyModel:BaseModel
    {
        public int SurveyID { get; set; }
        public int ModuleID { get; set; } = 1;
        [CustomDisplayName("Survey_Label_Question")]
        [CustomRequired]
        public string Question { get; set; }
        [CustomDisplayName("Survey_Label_Order")]
        [CustomRequired]
        public int ViewOrder { get; set; }
        [CustomDisplayName("Survey_Label_Type")]
        [CustomRequired]
        public string OptionType { get; set; }
        public int CreatedByUser { get; set; }
        [CustomDisplayName("Survey_Label_StartDate")]
        [CustomRequired]
        public DateTime StartDate { get; set; } = DateTime.Now;
        [CustomDisplayName("Survey_Label_EndDate")]
        [CustomRequired]
        public DateTime EndDate { get; set; } = DateTime.Now;
        [CustomDisplayName("Survey_Label_IsPublishAll")]
        public bool IsPublishAll { get; set; } = true;
        public List<SurveyOptionsModel> ListOptions { get; set; }
        public int SumVote { get; set; }
    }
}