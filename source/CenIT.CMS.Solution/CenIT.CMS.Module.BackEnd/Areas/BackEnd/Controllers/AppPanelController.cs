using System;
using System.Collections.Generic;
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
    public class AppPanelController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("AppPanel_Title");
        private readonly SysLayoutCache _sysLayoutCache;
        private readonly SysContentPanelCache _sysPanelCache;

        public AppPanelController()
        {
            _sysLayoutCache = new SysLayoutCache();
            _sysPanelCache = new SysContentPanelCache();
        }

        // GET: Layout
        [ActionType(Type = EnumActionType.View)]
        //[HttpGet]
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
            var data = _sysPanelCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ChangeStatus(int id = 0)
        {
            var model = _sysPanelCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmActiveMessage = string.Format(AppProcessor.Messagor.GetMessage("Common_Confirm_Active"), $"<b>{_funcName} [{model.ContentPanelName}]</b>");

            return PartialView("_ChangeStatus", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ChangeStatus(SysContentPanelModel model)
        {
            model.UpdatedBy = User.UserName;
            var isSuccess = _sysPanelCache.ChangeStatus(model);
            if (isSuccess) MappingModuleWidget = new Dictionary<string, List<SysPanelModuleModel>>();
            var response = CreateMessage($"{_funcName} [{model.ContentPanelName}]", EnumProcessType.Edit,
                isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}