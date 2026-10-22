using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-06 / UC 45, 106] Module Hiển thị Dòng sự kiện nổi bật (Timeline Events gom nhóm bài viết).
    /// Hỗ trợ 2 ViewTemplate: _HorizontalTimeline (dòng thời gian trượt ngang), _VerticalTimeline (dòng thời gian chạy dọc).
    /// </summary>
    public class TimelineModuleController : BaseControlController<TimelineConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_HorizontalTimeline",
            "_VerticalTimeline"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? eventId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int targetEventId = eventId ?? config.EventId ?? 1;

            var timelineEvent = CitizenService.GetTimelineDetail(targetEventId, portalId);
            ViewBag.TimelineEvent = timelineEvent;

            string viewName = "_VerticalTimeline";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/TimelineModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/TimelineModule/{viewName}.cshtml", config);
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
        public ActionResult Config(TimelineConfigModel model)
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
