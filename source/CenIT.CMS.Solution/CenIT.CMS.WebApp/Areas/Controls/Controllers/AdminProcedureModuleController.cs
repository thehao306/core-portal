using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-06 / UC 58, 59, 60, 101] Module CSDL Hướng dẫn Thủ tục hành chính & Dịch vụ công trực tuyến (Nghị định 42).
    /// Hỗ trợ 3 ViewTemplate: _ProcedureSearch (tra cứu nâng cao), _ProcedureList (danh sách TTHC), _ProcedureDetail (chi tiết quy trình & liên kết Cổng DVCQG).
    /// </summary>
    public class AdminProcedureModuleController : BaseControlController<AdminProcedureConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_ProcedureSearch",
            "_ProcedureList",
            "_ProcedureDetail"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? agencyId = null, int? fieldId = null, int? levelType = null, string keyword = null, int? procId = null, string procCode = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 0;
            int? targetAgencyId = agencyId ?? (config.DefaultAgencyId > 0 ? (int?)config.DefaultAgencyId : null);
            int? targetFieldId = fieldId ?? (config.DefaultFieldId > 0 ? (int?)config.DefaultFieldId : null);
            int? targetLevelType = levelType ?? (config.DefaultLevelType > 0 ? (int?)config.DefaultLevelType : null);

            var procedures = _service.GetAdminProcedures(targetAgencyId, targetFieldId, targetLevelType, keyword, portalId);
            AdminProcedureModel currentProcedure = null;
            if (procId.HasValue && procId.Value > 0)
            {
                currentProcedure = _service.GetAdminProcedureDetail(procId.Value, procCode);
            }
            else if (!string.IsNullOrWhiteSpace(procCode))
            {
                currentProcedure = _service.GetAdminProcedureDetail(0, procCode);
            }
            else if (procedures.Count > 0)
            {
                currentProcedure = _service.GetAdminProcedureDetail(procedures[0].ProcedureId);
            }

            var vm = new AdminProcedureViewModel
            {
                Config = config,
                Procedures = procedures,
                CurrentProcedure = currentProcedure,
                SelectedAgencyId = targetAgencyId ?? 0,
                SelectedFieldId = targetFieldId ?? 0,
                SelectedLevelType = targetLevelType ?? 0,
                SearchKeyword = keyword
            };

            string viewName = "_ProcedureSearch";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/AdminProcedureModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/AdminProcedureModule/{viewName}.cshtml", vm);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/AdminProcedureModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(AdminProcedureConfigModel model)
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
