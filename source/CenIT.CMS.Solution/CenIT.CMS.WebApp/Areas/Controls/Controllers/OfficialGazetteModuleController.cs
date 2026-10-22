using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-07 / UC 67, 68, 96] Module Quản trị Ấn phẩm Công báo & Trình đọc lật trang Flipbook PDF Viewer.
    /// Hỗ trợ 3 ViewTemplate: _GazetteFlipbook (trình đọc sách lật trang 3D HTML5), _GazetteArchive (kho lưu trữ công báo theo năm/kỳ), _GazetteDocList (mục lục văn bản trong công báo).
    /// </summary>
    public class OfficialGazetteModuleController : BaseControlController<OfficialGazetteConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_GazetteFlipbook",
            "_GazetteArchive",
            "_GazetteDocList"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? year = null, string keyword = null, int? issueId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 0;
            int targetYear = year ?? (config.DefaultYear > 0 ? config.DefaultYear : DateTime.Now.Year);

            var issues = _service.GetGazetteIssues(targetYear, keyword, portalId);
            GazetteIssueModel currentIssue = null;
            if (issueId.HasValue && issueId.Value > 0)
            {
                currentIssue = _service.GetGazetteDetail(issueId.Value);
            }
            else if (issues.Count > 0)
            {
                currentIssue = _service.GetGazetteDetail(issues[0].IssueId);
            }

            var vm = new OfficialGazetteViewModel
            {
                Config = config,
                Issues = issues,
                CurrentIssue = currentIssue,
                SelectedYear = targetYear,
                SearchKeyword = keyword
            };

            string viewName = "_GazetteFlipbook";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/OfficialGazetteModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/OfficialGazetteModule/{viewName}.cshtml", vm);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/OfficialGazetteModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(OfficialGazetteConfigModel model)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này." });

            if (model.ControlId.HasValue && !string.IsNullOrWhiteSpace(model.ViewTemplate))
            {
                if (!AllowedTemplates.Contains(model.ViewTemplate))
                    return Json(new { success = false, message = "Mẫu giao diện không hợp lệ." });

                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
                return Json(new { success = true, message = "Cấu hình module đã được lưu thành công." });
            }

            return Json(new { success = false, message = "Dữ liệu cấu hình không hợp lệ." });
        }
    }
}
