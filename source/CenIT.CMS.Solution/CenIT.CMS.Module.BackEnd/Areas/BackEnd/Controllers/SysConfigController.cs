using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class SysConfigController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("SysConfig_Title");
        private readonly SysConfigCache _sysConfigsCache;

        public SysConfigController()
        {
            _sysConfigsCache = new SysConfigCache();
        }

        // GET: 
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
            var data = _sysConfigsCache.Get(out total, dataSearch);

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
            var model = new SysConfigModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(SysConfigModel model)
        {
            if (!ModelState.IsValid) return PartialView("_SysConfig", model);
            string response;
            var idConfigs = _sysConfigsCache.Save(new SysConfigModel
            {
                ConfigId = model.ConfigId,
                ConfigKey = model.ConfigKey,
                ConfigValue = model.ConfigValue,
                ConfigDesc = model.ConfigDesc,
                CreatedBy = User.UserName,
                CreatedDate = DateTime.Now
            });

            if (idConfigs == 0)
                response = CreateMessage($"{_funcName} [{model.ConfigKey}]", EnumProcessType.Add,
                    EnumMsgIcon.Success);
            else if (idConfigs == -2)
                response = CreateMessage($"{_funcName} [ {model.ConfigKey}]", EnumProcessType.DataExisted,
                    EnumMsgIcon.Error
                );
            else
                response = CreateMessage($"{_funcName} [ {model.ConfigKey}]", EnumProcessType.Add, EnumMsgIcon.Success
                );
            return Json(new
            {
                status = true,
                message = response
            }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _sysConfigsCache.GetById(id);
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
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(SysConfigModel model)
        {
            if (!ModelState.IsValid) return PartialView("_SysConfig", model);
            var update = _sysConfigsCache.GetById(model.ConfigId);
            update.ConfigId = model.ConfigId;
            update.ConfigKey = model.ConfigKey;
            update.ConfigValue = model.ConfigValue;
            update.ConfigDesc = model.ConfigDesc;
            update.LastModifiedBy = User.UserName;
            update.LastModifiedDate = DateTime.Now;

            var idMenu = _sysConfigsCache.Save(update);
            string response;
            if (idMenu == 0)
                response = CreateMessage($"{_funcName} [{model.ConfigKey}]", EnumProcessType.Add,
                    EnumMsgIcon.Success);
            else if (idMenu == -2)
                response = CreateMessage($"{_funcName} [ {model.ConfigKey}]", EnumProcessType.DataExisted,
                    EnumMsgIcon.Error
                );
            else
                response = CreateMessage($"{_funcName} [ {model.ConfigKey}]", EnumProcessType.Add, EnumMsgIcon.Success
                );
            return Json(new
            {
                status = true,
                message = response
            }, JsonRequestBehavior.AllowGet);
        }


        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _sysConfigsCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.ConfigKey}]</b>");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(SysConfigModel model)
        {
            var delete = _sysConfigsCache.GetById(model.ConfigId);
            delete.DeletedBy = User.UserName;
            var deleted = _sysConfigsCache.Delete(delete);

            var response = CreateMessage($"{_funcName} [{model.ConfigKey}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}