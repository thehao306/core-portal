using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Helpers;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class RegisterNewsController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("RegisterNews");
        private readonly SysRegisterNewsCache _RegisterNewsCache = new SysRegisterNewsCache();

        public RegisterNewsController()
        {
        }

        // GET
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
            int total;
            var data = _RegisterNewsCache.Get(out total, dataSearch);

            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add()
        {
            var model = new SysRegisterNewsModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(SysRegisterNewsModel model)
        {
            if (!ModelState.IsValid) return PartialView("_RegisterNews", model);

            var id = _RegisterNewsCache.Save(new SysRegisterNewsModel
            {
                ID = 0,
                Email = model.Email
            });
            var response = CreateMessage($"{_funcName} [{model.Email}]", EnumProcessType.Add, id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = (id > 0), message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _RegisterNewsCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(SysRegisterNewsModel model)
        {
            if (!ModelState.IsValid) return PartialView("_RegisterNews", model);
            var id = _RegisterNewsCache.Save(model);
            var response = CreateMessage($"{_funcName} [{model.Email}]", EnumProcessType.Edit, id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = (id > 0), message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _RegisterNewsCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.Email}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(SysRegisterNewsModel model)
        {
            var id = _RegisterNewsCache.Delete(model);
            var response = CreateMessage($"{_funcName} [{model.Email}]", EnumProcessType.Delete, id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = (id > 0), message = response });
        }
    }
}
