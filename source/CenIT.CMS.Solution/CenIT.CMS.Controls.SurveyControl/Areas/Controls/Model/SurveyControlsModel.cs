using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.SurveyControl.Areas.Controls.Model
{
    public class SurveyControlsModel: ConfigControlModel
    {
        public SurveyControlsModel()
        {
            ListSurVeys = new List<SelectListItem>();
        }
/*        public List<SurveyModel>ListDataSurveys { get; set; }*/
        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
        [JsonIgnore]
        public List<SelectListItem> ListSurVeys { get; set; }
        [JsonIgnore]
        public SurveyModel SelectedSurvey { get; set; }
        [CustomDisplayName("Control_Title")]
        public string Title { get; set; }

        [CustomDisplayName("Survey_Config")]
        [JsonProperty("SurveyId")]
        [CustomRequired]
        public int? SurveyId { get; set; }

        public string listResult { get; set; }  
    }
}