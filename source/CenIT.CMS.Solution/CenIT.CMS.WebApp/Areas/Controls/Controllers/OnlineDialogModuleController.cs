using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-04 / UC 42, 43, 44, 113, 114] Module Đối thoại trực tuyến với Lãnh đạo & Khách mời giao lưu.
    /// Hỗ trợ 3 ViewTemplate: _LiveSession (phiên trực tiếp tương tác), _UpcomingSessions (phiên sắp tới), _SessionArchive (lưu trữ biên bản).
    /// </summary>
    public class OnlineDialogModuleController : BaseControlController<OnlineDialogConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_LiveSession",
            "_UpcomingSessions",
            "_SessionArchive"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? sessionId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int targetSessionId = sessionId ?? config.SessionId ?? 0;

            DialogSessionItem session = null;
            if (targetSessionId > 0)
            {
                session = CitizenService.GetDialogSessionDetail(targetSessionId, portalId);
            }
            else
            {
                session = CitizenService.GetActiveDialogSession(portalId);
            }

            ViewBag.Session = session;

            string viewName = "_LiveSession";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/OnlineDialogModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/OnlineDialogModule/{viewName}.cshtml", config);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitQuestion(int sessionId, string senderName, string senderAddress, string questionContent, Guid? controlId = null)
        {
            if (sessionId <= 0 || string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(questionContent))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập họ tên và nội dung câu hỏi giao lưu.";
                return RedirectToAction("Index", new { controlId = controlId, sessionId = sessionId });
            }

            string ip = Request.UserHostAddress;
            bool success = CitizenService.SubmitDialogQuestion(sessionId, senderName, senderAddress, questionContent, ip);

            if (success)
            {
                TempData["SuccessMessage"] = "Gửi câu hỏi đối thoại thành công! Câu hỏi đã được chuyển đến Ban biên tập và khách mời để giải đáp.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể gửi câu hỏi lúc này. Vui lòng thử lại sau.";
            }

            return RedirectToAction("Index", new { controlId = controlId, sessionId = sessionId });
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
        public ActionResult Config(OnlineDialogConfigModel model)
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
