using CenIT.CMS.Controls.SurveyControl.Areas.Controls.Model;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyKhaoSat;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyKhaoSat;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class SurveyControlsController : AppController
    {
        private readonly SurveysCache _surveysCache;
        //private readonly SurveysBiz _surveysBiz;
        private readonly SurveyOptionsCache _surveyOptionsCache;
        private readonly SysControlConfigCache _configCache;
        public SurveyControlsController()
        {
            _surveysCache = new SurveysCache();
            //_surveysBiz = new SurveysBiz();
            _surveyOptionsCache = new SurveyOptionsCache();
            _configCache = new SysControlConfigCache();
        }

        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigSurvey = (SurveyControlsModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigSurvey == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigSurvey = JsonConvert.DeserializeObject<SurveyControlsModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigSurvey = new SurveyControlsModel
                    {
                        ControlId = controlId
                    };
                }
            }

            currentConfigSurvey.SelectedSurvey = currentConfigSurvey.SurveyId == null
                ? null
                : _surveysCache.GetById(currentConfigSurvey.SurveyId.Value);
            if (currentConfigSurvey.SelectedSurvey != null)
            {
                int total;
                currentConfigSurvey.SelectedSurvey.ListOptions = _surveyOptionsCache.GetOptionsByIdSurvey(out total, currentConfigSurvey.SurveyId.Value);
            }
            return PartialView("Index", currentConfigSurvey);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigSurvey = (SurveyControlsModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigSurvey == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigSurvey = JsonConvert.DeserializeObject<SurveyControlsModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigSurvey = new SurveyControlsModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            int iTotal;
            var surveys = _surveysCache.GetToday(out iTotal);
            currentConfigSurvey.ListSurVeys = surveys.Select(b => new SelectListItem
            {
                Text = b.Question,
                Value = b.SurveyID.ToString(),
                Group = new SelectListGroup { Name = b.OptionType == "T" ? "Có nhiều đáp án" : "Chỉ được 1 đáp án" }
            }).ToList();
            return PartialView("_Config", currentConfigSurvey);
        }
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(SurveyControlsModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (!ModelState.IsValid)
            {
                int iTotal;
                var surveys = _surveysCache.GetToday(out iTotal);
                model.ListSurVeys = surveys.Select(b => new SelectListItem
                {
                    Text = b.Question,
                    Value = b.SurveyID.ToString(),
                    Group = new SelectListGroup { Name = b.OptionType == "T" ? "Có nhiều đáp án" : "Chỉ được 1 đáp án" }
                }).ToList();

                return PartialView("_ConfigBody", model);
            }


            Session[$"Control-{model.ControlId}-Config"] = model;
            Session[$"Control-{model.ControlId}-Config-FormData"] = JsonConvert.SerializeObject(model);
            return Json(new
            {
                status = true,
                message = CreateMessage("Control", EnumProcessType.Edit, EnumMsgIcon.Success),
                data = model
            });
        }
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Chart(int id)
        {

            int total;
            var dataChart = new SurveyControlsModel();
            dataChart.SelectedSurvey = _surveysCache.GetById(id);
            dataChart.SelectedSurvey.ListOptions = _surveyOptionsCache.GetOptionsByIdSurvey(out total, id);
            var sumVote = 0;
            foreach (var item in dataChart.SelectedSurvey.ListOptions)
            {
                sumVote = sumVote + item.Votes;
            }
            dataChart.SelectedSurvey.SumVote = sumVote;
            return PartialView("_Chart", dataChart);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ChartBody(int id)
        {

            int total;
            var dataChart = new SurveyControlsModel();
            dataChart.SelectedSurvey = _surveysCache.GetById(id);
            dataChart.SelectedSurvey.ListOptions = _surveyOptionsCache.GetOptionsByIdSurvey(out total, id);
            var sumVote = 0;
            foreach (var item in dataChart.SelectedSurvey.ListOptions)
            {
                sumVote = sumVote + item.Votes;
            }
            dataChart.SelectedSurvey.SumVote = sumVote;
            return Json(new
            {
                status = true,
                message = CreateMessage("Control", EnumProcessType.Edit, EnumMsgIcon.Success),
                data = dataChart
            });
        }
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Vote(SurveyControlsModel model)
        {
            var ddlistvalue = model.listResult;
            //lay mang dap an duoc chon
            var result = ddlistvalue.Split(',');
            // update dap an
            foreach (var item in result)
            {
                var id = Convert.ToInt32(item);
                _surveysCache.Vote(id); 
            }

            return Json(new { status = true, vote = "Vote Thanh cong"});
            //var idSurvey = model.SurveyId.Value;
            //int total;
            //var dataChart = new SurveyControlsModel();
            //dataChart.SelectedSurvey = _surveysBiz.GetById(idSurvey);
            //dataChart.SelectedSurvey.ListOptions = _surveyOptionsCache.GetOptionsByIdSurvey(out total, idSurvey);
            //var sumVote = 0;
            //foreach (var item in dataChart.SelectedSurvey.ListOptions)
            //{
            //    sumVote = sumVote + item.Votes;
            //}
            //dataChart.SelectedSurvey.SumVote = sumVote;
            //return PartialView("_Chart",dataChart);
        }
    }
}