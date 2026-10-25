using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-03 / UC 53, 110] Module CSDL Doanh nghiệp địa phương & Tra cứu mã số thuế.
    /// Hỗ trợ 3 ViewTemplate: _EnterpriseDirectory, _EnterpriseSearch, _EnterpriseDetail.
    /// </summary>
    public class EnterpriseModuleController : BaseControlController<EnterpriseConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_EnterpriseDirectory",
            "_EnterpriseSearch",
            "_EnterpriseDetail"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? indId = null, string district = null, string keyword = null, int? entId = null, string taxCode = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 0;
            int? targetIndId = indId ?? (config.DefaultIndustryId > 0 ? (int?)config.DefaultIndustryId : null);

            var enterprises = _service.GetEnterprises(targetIndId, district, keyword, portalId);
            EnterpriseModel currentEnt = null;
            if (entId.HasValue && entId.Value > 0)
            {
                currentEnt = _service.GetEnterpriseDetail(entId.Value, taxCode);
            }
            else if (!string.IsNullOrWhiteSpace(taxCode))
            {
                currentEnt = _service.GetEnterpriseDetail(0, taxCode);
            }
            else if (enterprises.Count > 0)
            {
                currentEnt = _service.GetEnterpriseDetail(enterprises[0].EnterpriseId);
            }

            var vm = new EnterpriseViewModel
            {
                Config = config,
                Enterprises = enterprises,
                CurrentEnterprise = currentEnt,
                SelectedIndustryId = targetIndId ?? 0,
                SelectedDistrict = district,
                SearchKeyword = keyword
            };

            string viewName = "_EnterpriseDirectory";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/EnterpriseModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/EnterpriseModule/{viewName}.cshtml", vm);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/EnterpriseModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(EnterpriseConfigModel model)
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
