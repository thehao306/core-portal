using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-04 / UC 54, 111] Module Quản lý Đề án, Dự án Đầu tư công, tiến độ giải ngân.
    /// Hỗ trợ 3 ViewTemplate: _ProjectList (danh sách dự án), _ProjectProgress (tiến độ & biểu đồ giải ngân), _ProjectDetail (chi tiết dự án & mốc tiến độ).
    /// </summary>
    public class PublicProjectModuleController : BaseControlController<PublicProjectConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_ProjectList",
            "_ProjectProgress",
            "_ProjectDetail"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? groupId = null, string keyword = null, int? projId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 0;
            int? targetGroupId = groupId ?? (config.DefaultGroupId > 0 ? (int?)config.DefaultGroupId : null);

            var projects = _service.GetPublicProjects(targetGroupId, keyword, portalId);
            InvestmentProjectModel currentProject = null;
            if (projId.HasValue && projId.Value > 0)
            {
                currentProject = _service.GetProjectDetail(projId.Value);
            }
            else if (projects.Count > 0)
            {
                currentProject = _service.GetProjectDetail(projects[0].ProjectId);
            }

            var vm = new PublicProjectViewModel
            {
                Config = config,
                Projects = projects,
                CurrentProject = currentProject,
                SelectedGroupId = targetGroupId ?? 0,
                SearchKeyword = keyword
            };

            string viewName = "_ProjectList";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/PublicProjectModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/PublicProjectModule/{viewName}.cshtml", vm);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/PublicProjectModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(PublicProjectConfigModel model)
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
