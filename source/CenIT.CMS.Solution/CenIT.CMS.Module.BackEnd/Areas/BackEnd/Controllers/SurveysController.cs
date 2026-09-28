using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyKhaoSat;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class SurveysController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Survey_Title");
        private readonly SurveysCache _surveyCache;
        private readonly SurveyOptionsCache _surveyOptionsCache;

        public SurveysController()
        {
            _surveyCache = new SurveysCache();
            _surveyOptionsCache = new SurveyOptionsCache();
        }


        // GET: BackEnd/Surveys
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        //index survey
        public ActionResult Get()
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _surveyCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        //add view survey
        public ActionResult Add()
        {
            var modelSurVey = new SurveyModel();
            return PartialView("_Add", modelSurVey);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        //add view survey
        public ActionResult Add(SurveyModel model)
        {
            if (!ModelState.IsValid) return PartialView("_Surveys", model);
            model.CreatedByUser = User.UserId;
            var username = User.UserName;
            var order = Convert.ToInt32(model.ViewOrder);
            model.ViewOrder = order;
            var idQuestion = _surveyCache.Save(model, username);
            var response = CreateMessage($"{_funcName} [{model.Question}]", EnumProcessType.Add, idQuestion > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        //delete view survey
        public ActionResult Delete(int id = 0)
        {
            var model = _surveyCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.Question}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        //delete view survey
        public ActionResult Delete(SurveyModel model)
        {
            var deleted = _surveyCache.Delete(model);
            var response = CreateMessage($"{_funcName} [{model.Question}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        // edit survey 
        public ActionResult Edit(int id = 0)
        {
            var model = _surveyCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        // edit survey 
        public ActionResult Edit(SurveyModel model)
        {
            if (!ModelState.IsValid) return PartialView("_Surveys", model);
            var order = Convert.ToInt32(model.ViewOrder);
            model.ViewOrder = order;
            var username = User.UserName;
            var surveyId = _surveyCache.Save(model, username);

            var response = CreateMessage($"{_funcName} [{model.Question}]", EnumProcessType.Edit, surveyId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        //SHOW VIEW FROM survey
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ShowFormSurvey(int id)
        {
            var survey = _surveyCache.GetById(id);

            if (survey == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            ViewBag.Question = survey.Question;
            ViewBag.Type = survey.OptionType;

            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _surveyOptionsCache.Get(out total, id, dataSearch);
            ViewBag.data = data;

            return PartialView("_FormSurvey");
        }
        //show chart survey
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ShowChartSurvey(int id)
        {
            var surveyModel = _surveyCache.GetById(id);
            if (surveyModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            ViewBag.Question = surveyModel.Question;

            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _surveyOptionsCache.Get(out total, id, dataSearch);
            var sumVote = 0;
            foreach (var vote in data)
            {
                sumVote += vote.Votes;
            }
            ViewBag.SumVote = sumVote;
            return PartialView("_ChartSurvey", surveyModel);
        }
        //SHOW INDEX VIEW CHART survey
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult IndexChartSurvey(SurveyModel model)
        {
            var survey = _surveyCache.GetById(model.SurveyID);
            if (survey == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _surveyOptionsCache.Get(out total, model.SurveyID, dataSearch);
            var result = Json(
               new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
               JsonRequestBehavior.AllowGet);
            return result;
        }
        //show index chart survey

        //---------------------------------------OPTION--------------------------------------------
        // GET: BackEnd/Options
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult IndexOptions(int id)
        {
            var surveyModel = _surveyCache.GetById(id);
            return PartialView("_IndexOption", surveyModel);
        }


        // handle Options View
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult HandleOptionsIndex(SurveyModel model)
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _surveyOptionsCache.Get(out total, model.SurveyID, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        // add Options view 
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddOptions(int id)
        {
            /*var surveyModel = _surveyCache.GetById(id);*/
            SurveyOptionsModel model = new SurveyOptionsModel
            {
                SurveyID = id
            };
            return PartialView("_AddOption", model);
        }
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        //add Options view 
        public ActionResult AddOptions(SurveyOptionsModel model)
        {
            if (!ModelState.IsValid)
            {
                var surveyModel = _surveyCache.GetById(model.SurveyID);
                return PartialView("_IndexOption", surveyModel);
            }
            var order = Convert.ToInt32(model.ViewOrder);
            model.ViewOrder = order;
            var idQuestion = _surveyOptionsCache.Save(model);
            var response = CreateMessage($"{_funcName} [{model.OptionName}]", EnumProcessType.Add, idQuestion > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        // edit Options
        public ActionResult EditOptions(int id)
        {
            var modelQuestion = _surveyOptionsCache.GetById(id);
            if (modelQuestion == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_EditOption", modelQuestion);
        }
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        // edit Options
        public ActionResult EditOptions(SurveyOptionsModel model)
        {
            if (!ModelState.IsValid) return PartialView("_Surveys", model);
            var surveyId = _surveyOptionsCache.Save(model);

            var response = CreateMessage($"{_funcName} [{model.OptionName}]", EnumProcessType.Edit, surveyId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        //delete view Option
        public ActionResult DeleteOptions(int id = 0)
        {
            var model = _surveyOptionsCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.OptionName}]</b>");
            return PartialView("_DeleteOption", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        //delete view Option
        public ActionResult DeleteOptions(SurveyOptionsModel model)
        {
            var deleted = _surveyOptionsCache.Delete(model);
            var response = CreateMessage($"{_funcName} [{model.OptionName}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

    }
}