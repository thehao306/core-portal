using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-07 / UC 41] Module Hiển thị Cảnh báo Khẩn cấp từ Hệ thống SMS Brandname Chỉ đạo Điều hành.
    /// Hỗ trợ 2 ViewTemplate: _SMSBroadcastBanner (banner cảnh báo đỏ nổi bật), _SMSBroadcastTicker (dòng chữ chạy khẩn cấp).
    /// </summary>
    public class SMSBrandnameModuleController : BaseControlController<SMSBrandnameConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_SMSBroadcastBanner",
            "_SMSBroadcastTicker"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int count = config.TopCount > 0 ? config.TopCount : 5;
            var history = CitizenService.GetSMSHistory(portalId, count);
            ViewBag.BroadcastHistory = history;

            string viewName = "_SMSBroadcastBanner";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/SMSBrandnameModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/SMSBrandnameModule/{viewName}.cshtml", config);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Config(SMSBrandnameConfigModel model)
        {
            if (model.ControlId.HasValue)
            {
                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
            }
            return RedirectToAction("Index", new { controlId = model.ControlId });
        }
    }
}
