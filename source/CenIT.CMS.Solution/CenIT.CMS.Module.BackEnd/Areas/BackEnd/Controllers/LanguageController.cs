using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Languages;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Windows.Input;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{

    public class LanguageController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Language_Title");
        private readonly LanguageXmlService _service;

        public LanguageController()
        {
            _service = new LanguageXmlService();
        }

        // GET: Sys/AppConfig
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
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

            var data = _service.GetAll(search);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = data.Count, recordsFiltered = data.Count, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new LanguageText();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(LanguageText model)
        {
            if (!ModelState.IsValid) return PartialView("_Language", model);

            var id = _service.Add(model);

            var response = "";
            if (id > 0)
            {
                response = CreateMessage($"Từ khóa ngôn ngữ", EnumProcessType.Add, EnumMsgIcon.Success);
            }
            else
            {
                response = CreateMessage($"Từ khóa {model.Key}", EnumProcessType.DataExisted, EnumMsgIcon.Error);
            }

            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Edit)]
        [HttpGet]
        public ActionResult Edit(string Key)
        {
            var model = _service.GetAll().FirstOrDefault(x => x.Key == Key);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"Từ khóa ngôn ngữ {Key}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Edit(LanguageText model)
        {
            if (!ModelState.IsValid) return PartialView("_Language", model);

            var id = _service.Update(model);

            var response = "";
            if (id > 0)
            {
                response = CreateMessage($"Từ khóa ngôn ngữ {model.Key}", EnumProcessType.Edit, EnumMsgIcon.Success);
            }
            else
            {
                response = CreateMessage($"Từ khóa ngôn ngữ", EnumProcessType.Edit, EnumMsgIcon.Error);
            }

            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(string Key)
        {
            var model = _service.GetAll().FirstOrDefault(x => x.Key == Key);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"Từ khóa [{Key}]",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Từ khóa [{model.Key}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(LanguageText model)
        {
            var deleted = _service.Delete(model.Key);

            var response = CreateMessage($"Từ khóa [{model.Key}]", EnumProcessType.Delete,
                deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}