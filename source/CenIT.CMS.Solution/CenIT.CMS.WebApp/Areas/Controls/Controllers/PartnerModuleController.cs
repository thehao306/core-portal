using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-09 / UC 40, 105] Module Quản trị Khách hàng, Đối tác liên kết & Mạng lưới đơn vị.
    /// Hỗ trợ 2 ViewTemplate: _PartnerLogoCarousel (thanh trượt logo), _PartnerGrid (lưới đối tác kèm mô tả).
    /// </summary>
    public class PartnerModuleController : BaseControlController<PartnerConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_PartnerLogoCarousel",
            "_PartnerGrid"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? type = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int? partnerType = type ?? config.PartnerType;

            var partners = CitizenService.GetPartners(portalId, partnerType);
            ViewBag.Partners = partners;
            ViewBag.SelectedType = partnerType;

            string viewName = "_PartnerLogoCarousel";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/PartnerModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/PartnerModule/{viewName}.cshtml", config);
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
        public ActionResult Config(PartnerConfigModel model)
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
