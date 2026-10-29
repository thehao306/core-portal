using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using CenIT.CMS.WebApp.Models.Navigation;
using CenIT.CMS.WebApp.Services;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [P4 NAV-02 / MOD-10] Module điều hướng đa năng (NavigationControl).
    /// Hợp nhất VerticalMenuControl và MenuLienKet, hỗ trợ 4 ViewTemplate chuẩn DNN.
    /// </summary>
    public class NavigationController : BaseControlController<NavigationConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_TreeMenu",
            "_AccordionMenu",
            "_QuickLinks",
            "_FooterLinks"
        };

        private static readonly HashSet<string> AllowedSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Pages",
            "Categories",
            "CustomMenu",
            "QuickLinks"
        };

        [OutputCache(Duration = 60, VaryByParam = "controlId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            int userId = User != null ? User.UserId : 0;

            int currentPortalId = TSFramework.App.Portal.PortalContext.Current != null ? TSFramework.App.Portal.PortalContext.Current.PortalId : 0;

            // Nạp cây Menu từ DynamicMenuService
            var items = DynamicMenuService.GetMenuTree(
                portalId: currentPortalId,
                culture: culture,
                location: config.MenuLocation ?? "VERTICAL",
                userId: userId,
                sourceType: config.SourceType ?? "Pages"
            );

            // Lọc theo mục cha gốc nếu có cấu hình RootParentId
            if (!string.IsNullOrWhiteSpace(config.RootParentId) && items != null)
            {
                var targetRoot = items.FirstOrDefault(i => string.Equals(i.Id, config.RootParentId, StringComparison.OrdinalIgnoreCase)
                                                        || string.Equals(i.Title, config.RootParentId, StringComparison.OrdinalIgnoreCase));
                if (targetRoot != null && targetRoot.HasChildren)
                {
                    items = targetRoot.Children;
                }
            }

            // Giới hạn độ sâu nếu cấu hình MaxDepth > 0
            if (config.MaxDepth > 0 && items != null)
            {
                LimitTreeDepth(items, 1, config.MaxDepth);
            }

            config.ListMenuItems = items ?? new List<MenuItemModel>();
            return PartialView("~/Areas/Controls/Views/Navigation/Index.cshtml", config);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            if (!(User?.IsEditor ?? false))
            {
                return new HttpStatusCodeResult(403, "Từ chối truy cập cấu hình.");
            }

            var config = LoadConfig(controlId);
            config.PanelId = panelId;
            config.ControlId = controlId;

            return PartialView("~/Areas/Controls/Views/Navigation/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(NavigationConfigModel model)
        {
            if (!(User?.IsEditor ?? false))
            {
                return Json(new { status = false, message = "Bạn không có quyền chỉnh sửa cấu hình." });
            }

            if (!model.ControlId.HasValue || model.ControlId.Value == Guid.Empty)
            {
                return Json(new { status = false, message = "ID Control không hợp lệ." });
            }

            // [ATTT SEC-04] Whitelist template chống Path Traversal
            if (string.IsNullOrWhiteSpace(model.ViewTemplate) || !AllowedTemplates.Contains(model.ViewTemplate))
            {
                model.ViewTemplate = "_TreeMenu";
            }

            if (string.IsNullOrWhiteSpace(model.SourceType) || !AllowedSources.Contains(model.SourceType))
            {
                model.SourceType = "Pages";
            }

            string err;
            bool success = SaveControlConfig(model.ControlId.Value, model, User.Identity.Name, out err);
            if (success)
            {
                int currentPortalId = TSFramework.App.Portal.PortalContext.Current != null ? TSFramework.App.Portal.PortalContext.Current.PortalId : 0;
                DynamicMenuService.ClearCache(currentPortalId);
                return Json(new { status = true, message = "Lưu cấu hình Module Điều hướng thành công!" });
            }

            return Json(new { status = false, message = "Lỗi khi lưu cấu hình: " + err });
        }

        private static void LimitTreeDepth(List<MenuItemModel> items, int currentDepth, int maxDepth)
        {
            if (items == null) return;
            foreach (var item in items)
            {
                if (currentDepth >= maxDepth)
                {
                    item.Children = new List<MenuItemModel>();
                }
                else if (item.HasChildren)
                {
                    LimitTreeDepth(item.Children, currentDepth + 1, maxDepth);
                }
            }
        }
    }
}
