using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-01 / UC 50, 51, 92] Module Quản trị & Hiển thị Công khai Ngân sách nhà nước (chuẩn Bộ Tài chính).
    /// Hỗ trợ 3 ViewTemplate: _BudgetSummary, _BudgetTable, _BudgetReports.
    /// Tích hợp xuất XML chuẩn dữ liệu mở Bộ Tài chính.
    /// </summary>
    public class BudgetModuleController : BaseControlController<BudgetConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_BudgetSummary",
            "_BudgetTable",
            "_BudgetReports"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? year = null, int? catId = null, string keyword = null, int? reportId = null, string viewTemplate = null)
        {
            try
            {
                var config = LoadConfig(controlId);
                config.ControlId = controlId;

                int portalId = 0;
                int targetYear = year ?? (config.DefaultYear > 0 ? config.DefaultYear : DateTime.Now.Year);
                int targetCatId = catId ?? config.DefaultCategoryId;

                var reports = _service.GetBudgetReports(targetYear, targetCatId, keyword, portalId);
                BudgetReportModel currentReport = null;
                if (reportId.HasValue && reportId.Value > 0)
                {
                    currentReport = _service.GetBudgetDetail(reportId.Value);
                }
                else if (reports.Count > 0)
                {
                    currentReport = _service.GetBudgetDetail(reports[0].ReportId);
                }

                var vm = new BudgetViewModel
                {
                    Config = config,
                    Reports = reports,
                    CurrentReport = currentReport,
                    SelectedYear = targetYear,
                    SelectedCategoryId = targetCatId,
                    SearchKeyword = keyword
                };

                string viewName = "_BudgetSummary";
                string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
                if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
                {
                    viewName = requestedTemplate;
                }

                if (ControllerContext.IsChildAction)
                {
                    return PartialView($"~/Areas/Controls/Views/BudgetModule/{viewName}.cshtml", vm);
                }
                return View($"~/Areas/Controls/Views/BudgetModule/{viewName}.cshtml", vm);
            }
            catch (Exception)
            {
                return Content("Không thể tải dữ liệu công khai ngân sách vào lúc này.");
            }
        }

        [AllowAnonymous]
        public ActionResult ExportXml(int id)
        {
            var report = _service.GetBudgetDetail(id);
            if (report == null || string.IsNullOrWhiteSpace(report.XmlData))
            {
                string fallbackXml = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><BudgetReport id=\"{id}\"><Status>No data</Status></BudgetReport>";
                return File(Encoding.UTF8.GetBytes(fallbackXml), "application/xml", $"Budget_{id}.xml");
            }

            return File(Encoding.UTF8.GetBytes(report.XmlData), "application/xml", $"CongKhaiNganSach_{report.BudgetYear}_{id}.xml");
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/BudgetModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(BudgetConfigModel model)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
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
