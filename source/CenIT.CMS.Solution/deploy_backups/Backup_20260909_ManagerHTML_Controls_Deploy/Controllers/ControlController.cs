using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnyPermission]
    public class ControlController : AppController
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!(User?.IsEditor ?? false))
            {
                if (filterContext.IsChildAction)
                {
                    filterContext.Result = new EmptyResult();
                }
                else
                {
                    filterContext.Result = new HttpStatusCodeResult(403, "Access Denied");
                }
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: Module
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Controls()
        {
            return PartialView("_Controls", LstControls);
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Edit)]
        [HttpGet]
        public ActionResult Edit(string controlKey, string controlId, string panelId, int controlSize = 6)
        {
            ControlSettingModel model = new ControlSettingModel
            {
                ControlId = controlId,
                PanelId = panelId,
                ControlSize = controlSize,
                ControlKey = controlKey
            };

            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(ControlSettingModel model)
        {
            if (!string.IsNullOrEmpty(model.ControlId) && Enumerable.Range(1, 12).Contains(model.ControlSize))
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage(string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Resize"), "Control"), EnumProcessType.Edit, EnumMsgIcon.Success),
                    data = model
                });
            }
            return Json(new
            {
                status = true,
                message = CreateMessage(string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Resize"), "Control"), EnumProcessType.Edit, EnumMsgIcon.Error)
            });
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Panel(Guid? pageId, Guid? panelId)
        {
            var panelModel = new PanelModel
            {
                PageId = pageId ?? Guid.NewGuid(),
                PanelId = panelId ?? Guid.NewGuid()
            };
            return PartialView("_Panel", panelModel);
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Edit)]
        [HttpGet]
        public ActionResult ResizePanel(Guid? panelId, int? width = 12)
        {
            var panelModel = new PanelModel
            {
                PanelId = panelId ?? Guid.NewGuid(),
                Width = width ?? 12
            };
            return PartialView("_ResizePanel", panelModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ResizePanel(PanelModel model)
        {
            if (model.PanelId != null && model.PanelId != Guid.Empty && Enumerable.Range(1, 12).Contains(model.Width ?? 12))
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage(string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Resize"), "Panel"), EnumProcessType.Edit, EnumMsgIcon.Success),
                    data = model
                });
            }
            return Json(new
            {
                status = true,
                message = CreateMessage(string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Resize"), "Panel"), EnumProcessType.Edit, EnumMsgIcon.Error)
            });
        }
    }
}