using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-02 / UC 52, 109] Module Quản trị & Tra cứu Bản đồ quy hoạch số hóa (GIS/WebMap, CAD/PDF).
    /// Hỗ trợ 3 ViewTemplate: _PlanningMap (bản đồ GIS tương tác), _PlanningGrid (lưới đồ án), _PlanningDetail (chi tiết đồ án & phân khu).
    /// </summary>
    public class PlanningModuleController : BaseControlController<PlanningConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_PlanningMap",
            "_PlanningGrid",
            "_PlanningDetail"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? typeId = null, string keyword = null, int? planId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 0;
            int? targetTypeId = typeId ?? (config.DefaultTypeId > 0 ? (int?)config.DefaultTypeId : null);

            var plannings = _service.GetPlannings(targetTypeId, keyword, portalId);
            PlanningModel currentPlan = null;
            if (planId.HasValue && planId.Value > 0)
            {
                currentPlan = _service.GetPlanningDetail(planId.Value);
            }
            else if (plannings.Count > 0)
            {
                currentPlan = _service.GetPlanningDetail(plannings[0].PlanningId);
            }

            var vm = new PlanningViewModel
            {
                Config = config,
                Plannings = plannings,
                CurrentPlanning = currentPlan,
                SelectedTypeId = targetTypeId ?? 0,
                SearchKeyword = keyword
            };

            string viewName = "_PlanningMap";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/PlanningModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/PlanningModule/{viewName}.cshtml", vm);
        }

        [AllowAnonymous]
        public ActionResult GetGeoJson(int id)
        {
            var plan = _service.GetPlanningDetail(id);
            if (plan == null || string.IsNullOrWhiteSpace(plan.GeoJsonData))
            {
                return Content("{\"type\":\"FeatureCollection\",\"features\":[]}", "application/json");
            }
            return Content(plan.GeoJsonData, "application/json");
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/PlanningModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(PlanningConfigModel model)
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
