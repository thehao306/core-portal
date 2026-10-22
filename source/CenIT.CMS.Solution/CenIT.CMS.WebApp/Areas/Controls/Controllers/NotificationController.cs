using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class NotificationController : BaseControlController<NotificationConfigModel>
    {
        private readonly QTTBNewsCache _newsCache;

        public NotificationController()
        {
            _newsCache = new QTTBNewsCache();
        }

        [OutputCache(Duration = 60, VaryByParam = "controlId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            int limit = config.PageSize > 0 ? config.PageSize : 5;

            var list = _newsCache.GetThongBao(limit, culture);
            config.ListNotifications = list != null ? list.Take(limit).ToList() : new List<QTTBNewsModel>();

            return PartialView("~/Areas/Controls/Views/Notification/Index.cshtml", config);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            if (!(User?.IsEditor ?? false))
            {
                return new HttpStatusCodeResult(403, "Từ chối truy cập cấu hình.");
            }

            var config = LoadConfig(controlId);
            config.PanelId = panelId;
            config.ControlId = controlId;

            return PartialView("~/Areas/Controls/Views/Notification/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(NotificationConfigModel model)
        {
            if (!(User?.IsEditor ?? false))
            {
                return Json(new { status = false, message = "Bạn không có quyền thực hiện thao tác này." });
            }

            if (!model.ControlId.HasValue || model.ControlId.Value == Guid.Empty)
            {
                return Json(new { status = false, message = "ID Control không hợp lệ." });
            }

            string err;
            bool success = SaveControlConfig(model.ControlId.Value, model, User.Identity.Name, out err);
            return Json(new { status = success, message = success ? "Lưu cấu hình thành công!" : err });
        }
    }
}
