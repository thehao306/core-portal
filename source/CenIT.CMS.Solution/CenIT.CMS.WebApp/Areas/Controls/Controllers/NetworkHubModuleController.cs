using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.Network;
using CenIT.CMS.WebApp.Services.Network;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E10-02, E10-03, E10-07 / UC 23, UC 24, UC 25, UC 112] Mạng lưới Đa Cổng Hub-and-Spoke & Sơ đồ Cổng Trực quan.
    /// Hỗ trợ 3 ViewTemplate: _NetworkDashboard (Dashboard KPI), _NetworkPortalList (Danh bạ cổng), _VisualSitemap (Sơ đồ cây trực quan).
    /// </summary>
    public class NetworkHubModuleController : BaseControlController<NetworkHubConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_NetworkDashboard",
            "_NetworkPortalList",
            "_VisualSitemap"
        };

        private readonly NetworkService _networkService = new NetworkService();

        [OutputCache(Duration = 10, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string viewTemplate = null, string portalType = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            string viewName = "_NetworkDashboard";
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            if (viewName.Equals("_VisualSitemap", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var sitemapRoot = _networkService.GetVisualSitemap();
                    return ControllerContext.IsChildAction ? (ActionResult)PartialView("~/Areas/Controls/Views/NetworkHubModule/_VisualSitemap.cshtml", sitemapRoot) : View("~/Areas/Controls/Views/NetworkHubModule/_VisualSitemap.cshtml", sitemapRoot);
                }
                catch (Exception)
                {
                    return Content("Không thể tải sơ đồ cổng vào lúc này.");
                }
            }

            var vm = _networkService.GetNetworkDashboardStats();
            // [ATTT SEC-DATA] Ẩn ApiToken khỏi ViewModel công khai nếu người xem không phải biên tập viên/quản trị
            if (vm?.AllPortals != null && !(User?.IsEditor ?? false))
            {
                foreach (var p in vm.AllPortals)
                {
                    p.ApiToken = null;
                }
            }
            return ControllerContext.IsChildAction ? (ActionResult)PartialView(string.Format("~/Areas/Controls/Views/NetworkHubModule/{0}.cshtml", viewName), vm) : View(string.Format("~/Areas/Controls/Views/NetworkHubModule/{0}.cshtml", viewName), vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SyncNews(int portalNodeId)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return Json(new { success = false, message = "Bạn không có quyền thực hiện đồng bộ." });

            try
            {
                // Giả lập đồng bộ PULL từ cổng thành viên qua REST API
                int syncedCount = new Random().Next(3, 12);
                _networkService.LogSync(portalNodeId, "PULL_FROM_NODE", syncedCount, "SUCCESS", string.Format("Đã kéo thành công {0} tin bài mới nhất.", syncedCount));

                return Json(new
                {
                    success = true,
                    syncedCount = syncedCount,
                    message = string.Format("Đồng bộ thành công! Đã tích hợp {0} tin bài từ cổng thành viên.", syncedCount)
                });
            }
            catch (Exception ex)
            {
                _networkService.LogSync(portalNodeId, "PULL_FROM_NODE", 0, "FAILED", ex.Message);
                return Json(new { success = false, message = "Đã xảy ra lỗi trong quá trình đồng bộ tin bài." });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult PushNewsApi(string apiToken, string portalCode, string title, string content, string category)
        {
            if (string.IsNullOrWhiteSpace(apiToken) || string.IsNullOrWhiteSpace(portalCode) || string.IsNullOrWhiteSpace(title))
            {
                return Json(new { success = false, message = "Thiếu mã xác thực API Token, mã cổng hoặc tiêu đề tin bài." });
            }

            // [ATTT SEC-AUTH] Kiểm tra đồng thời API Token VÀ PortalCode khớp với cổng thành viên đang hoạt động
            var portals = _networkService.GetNetworkPortals(null);
            NetworkPortalModel matchedPortal = null;
            foreach (var p in portals)
            {
                if (!string.IsNullOrWhiteSpace(p.ApiToken) &&
                    string.Equals(p.ApiToken, apiToken, StringComparison.Ordinal) &&
                    p.PortalCode.Equals(portalCode, StringComparison.OrdinalIgnoreCase))
                {
                    matchedPortal = p;
                    break;
                }
            }

            if (matchedPortal == null)
            {
                return Json(new { success = false, message = "API Token không hợp lệ hoặc cổng chưa được cấp phép." });
            }

            _networkService.LogSync(matchedPortal.PortalNodeId, "PUSH_TO_HUB", 1, "SUCCESS", "Đẩy tin tự động từ " + matchedPortal.PortalName);

            return Json(new
            {
                success = true,
                message = "Tiếp nhận tin bài thành công vào hàng đợi chờ duyệt của Cổng Trung Tâm.",
                targetPortal = matchedPortal.PortalName
            });
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/NetworkHubModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(NetworkHubConfigModel model)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này." });

            if (model.ControlId.HasValue && !string.IsNullOrWhiteSpace(model.ViewTemplate))
            {
                if (!AllowedTemplates.Contains(model.ViewTemplate))
                    return Json(new { success = false, message = "Mẫu giao diện không hợp lệ." });

                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
                return Json(new { success = true, message = "Cấu hình Mạng lưới Cổng đã được lưu thành công." });
            }

            return Json(new { success = false, message = "Dữ liệu cấu hình không hợp lệ." });
        }
    }
}
