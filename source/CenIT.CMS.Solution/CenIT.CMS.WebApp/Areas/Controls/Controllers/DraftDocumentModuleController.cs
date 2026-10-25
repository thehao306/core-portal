using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-03 / UC 66, 95] Module Lấy ý kiến Dự thảo Văn bản quy phạm & tiếp nhận góp ý công dân.
    /// Hỗ trợ 3 ViewTemplate: _DraftList (danh sách dự thảo), _DraftDetail (chi tiết & form góp ý), _ApprovedComments (ý kiến đã duyệt).
    /// </summary>
    public class DraftDocumentModuleController : BaseControlController<DraftDocumentConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_DraftList",
            "_DraftDetail",
            "_ApprovedComments"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? draftId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int targetDraftId = draftId ?? config.DraftId ?? 0;
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;

            var draftList = CitizenService.GetDraftDocuments(portalId, 1);
            ViewBag.DraftList = draftList;

            if (targetDraftId <= 0 && (!string.IsNullOrWhiteSpace(requestedTemplate) && (requestedTemplate == "_DraftDetail" || requestedTemplate == "_ApprovedComments")))
            {
                var first = draftList != null ? draftList.FirstOrDefault() : null;
                if (first != null) targetDraftId = first.DraftId;
            }

            if (targetDraftId > 0)
            {
                var docDetail = CitizenService.GetDraftDocumentDetail(targetDraftId, portalId);
                if (docDetail == null && draftList != null && draftList.Count > 0)
                {
                    docDetail = CitizenService.GetDraftDocumentDetail(draftList[0].DraftId, portalId);
                }
                ViewBag.DraftDocument = docDetail;
                string detailTemplate = "_DraftDetail";
                if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
                {
                    detailTemplate = requestedTemplate;
                }
                return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/DraftDocumentModule/{detailTemplate}.cshtml", config) : View($"~/Areas/Controls/Views/DraftDocumentModule/{detailTemplate}.cshtml", config);
            }

            string viewName = "_DraftList";
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/DraftDocumentModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/DraftDocumentModule/{viewName}.cshtml", config);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitComment(DraftCommentItem comment, string captchaCode, Guid? controlId = null)
        {
            if (comment == null || comment.DraftId <= 0 || string.IsNullOrWhiteSpace(comment.SenderName) || string.IsNullOrWhiteSpace(comment.CommentContent))
            {
                TempData["ErrorMessage"] = "Vui lòng điền đầy đủ họ tên và nội dung góp ý.";
                return RedirectToAction("Index", new { controlId = controlId, draftId = comment?.DraftId });
            }

            // [ATTT SEC-CAPTCHA] Kiểm tra Captcha chặt chẽ (Fail-Closed & One-Time Use) chống spam
            string sessionCaptcha = Session["CaptchaCode"] as string;
            Session.Remove("CaptchaCode");
            if (string.IsNullOrWhiteSpace(sessionCaptcha) || string.IsNullOrWhiteSpace(captchaCode) || !string.Equals(sessionCaptcha, captchaCode, StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "Mã xác nhận bảo mật (CAPTCHA) không chính xác hoặc đã hết hạn.";
                return RedirectToAction("Index", new { controlId = controlId, draftId = comment.DraftId });
            }

            string ip = Request.UserHostAddress;
            int commentId = CitizenService.SubmitDraftComment(comment, ip);

            TempData["SuccessMessage"] = "Gửi ý kiến đóng góp dự thảo thành công! Ý kiến của bạn sẽ được ban biên tập tổng hợp và xem xét.";
            return RedirectToAction("Index", new { controlId = controlId, draftId = comment.DraftId });
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            ViewBag.DraftList = CitizenService.GetDraftDocuments(1);
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Config(DraftDocumentConfigModel model)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            if (model.ControlId.HasValue)
            {
                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
            }
            return RedirectToAction("Index", new { controlId = model.ControlId });
        }
    }
}
