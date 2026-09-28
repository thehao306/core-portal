using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Question;
using CenIT.CMS.Module.BackEnd.Cores.Models.Question;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class QuestionsController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("QA_Question_Title");
        private readonly QA_QuestionsCache _functionCache;
        private readonly QA_QuestionCateCache _cateCache;

        public QuestionsController()
        {
            _functionCache = new QA_QuestionsCache();
            _cateCache = new QA_QuestionCateCache();
        }

        // GET: Questions
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View(new QA_QuestionsSearchModel());
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(QA_QuestionsSearchModel model)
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
            var data = _functionCache.Get(out total, model, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new QA_QuestionsModel();
            model.lstCate = _cateCache.GetAll("")
                .Select(m => new SelectListItem
                {
                    Text = m.QuestionCateName,
                    Value = m.QuestionCateId.ToString(),
                    Group = new SelectListGroup { Name = m.LanguageKey.ToLower() == "vi-vn" ? "Tiếng Việt" : "Tiếng Anh" }
                }).ToList();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(QA_QuestionsModel model)
        {
            if (!ModelState.IsValid)
            {
                model.lstCate = _cateCache.GetAll("")
                   .Select(m => new SelectListItem
                   {
                       Text = m.QuestionCateName,
                       Value = m.QuestionCateId.ToString(),
                       Group = new SelectListGroup { Name = m.LanguageKey.ToLower() == "vi-vn" ? "Tiếng Việt" : "Tiếng Anh" }
                   }).ToList();
                return PartialView("_Questions", model);
            }
            var idQuestions = _functionCache.Save(model, User.UserName);

            var response = CreateMessage($"{_funcName} [{model.Title}]", EnumProcessType.Add,
                idQuestions > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(Guid id)
        {
            var model = _functionCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            model.lstCate = _cateCache.GetAll("")
               .Select(m => new SelectListItem
               {
                   Text = m.QuestionCateName,
                   Value = m.QuestionCateId.ToString(),
                   Group = new SelectListGroup { Name = m.LanguageKey.ToLower() == "vi-vn" ? "Tiếng Việt" : "Tiếng Anh" }
               }).ToList();
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(QA_QuestionsModel model)
        {
            if (ModelState.IsValid)
            {
                var idQuestions = _functionCache.Save(model, User.UserName);

                var response = CreateMessage($"{_funcName} [{model.Title}]", EnumProcessType.Edit,
                    idQuestions > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }

            model.lstCate = _cateCache.GetAll("")
               .Select(m => new SelectListItem
               {
                   Text = m.QuestionCateName,
                   Value = m.QuestionCateId.ToString(),
                   Group = new SelectListGroup { Name = m.LanguageKey.ToLower() == "vi-vn" ? "Tiếng Việt" : "Tiếng Anh" }
               }).ToList();
            return PartialView("_Questions", model);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Guid id)
        {
            var model = _functionCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.Title}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QA_QuestionsModel model)
        {
            var deleted = _functionCache.Delete(model);

            var response = CreateMessage($"{_funcName} [{model.Title}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}