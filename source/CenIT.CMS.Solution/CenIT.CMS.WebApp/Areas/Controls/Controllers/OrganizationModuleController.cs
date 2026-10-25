using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-01 / UC 15, 39, 104] Module Hiển thị Danh bạ điện tử & Sơ đồ tổ chức phân cấp (OrgChart).
    /// Hỗ trợ 3 ViewTemplate: _OrgChart (cây phân cấp), _DirectoryList (danh bạ danh sách), _DepartmentGrid (lưới phòng ban).
    /// </summary>
    public class OrganizationModuleController : BaseControlController<OrganizationConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_OrgChart",
            "_DirectoryList",
            "_DepartmentGrid"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string keyword = null, int? deptId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int? targetDeptId = deptId ?? config.RootDeptId;

            var depts = CitizenService.GetDepartmentTree(portalId);
            var officers = CitizenService.GetOfficers(portalId, targetDeptId, keyword ?? config.Keyword);

            ViewBag.Departments = depts;
            ViewBag.Officers = officers;
            ViewBag.Keyword = keyword ?? config.Keyword;
            ViewBag.SelectedDeptId = targetDeptId;

            string viewName = "_OrgChart";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/OrganizationModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/OrganizationModule/{viewName}.cshtml", config);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            ViewBag.Departments = CitizenService.GetDepartmentTree(1);
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Config(OrganizationConfigModel model)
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
