using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-02 / UC 49, 108] Module Hiển thị Lịch tiếp công dân định kỳ của Lãnh đạo.
    /// Hỗ trợ 3 ViewTemplate: _MonthlyCalendar (lịch tháng), _ScheduleTable (bảng danh sách), _CitizenGuide (hướng dẫn tiếp dân).
    /// </summary>
    public class CitizenReceptionModuleController : BaseControlController<CitizenReceptionConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_MonthlyCalendar",
            "_ScheduleTable",
            "_CitizenGuide"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? month = null, int? year = null, int? status = null, string keyword = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int curMonth = month ?? config.DefaultMonth ?? DateTime.Now.Month;
            int curYear = year ?? config.DefaultYear ?? DateTime.Now.Year;

            DateTime fromDate = new DateTime(curYear, curMonth, 1);
            DateTime toDate = fromDate.AddMonths(1).AddDays(-1);

            var receptions = CitizenService.GetCitizenReceptions(portalId, fromDate, toDate, status ?? config.FilterStatus, keyword);

            ViewBag.Receptions = receptions;
            ViewBag.CurrentMonth = curMonth;
            ViewBag.CurrentYear = curYear;
            ViewBag.CurrentStatus = status ?? config.FilterStatus;
            ViewBag.Keyword = keyword;

            string viewName = "_MonthlyCalendar";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/CitizenReceptionModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/CitizenReceptionModule/{viewName}.cshtml", config);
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
        public ActionResult Config(CitizenReceptionConfigModel model)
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
