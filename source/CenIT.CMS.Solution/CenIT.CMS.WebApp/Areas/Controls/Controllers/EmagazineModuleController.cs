using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.Network;
using CenIT.CMS.WebApp.Services.Network;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E10-01 / UC 20, UC 21] Phân hệ Tạp chí điện tử Long-form / Emagazine đa phương tiện.
    /// Hỗ trợ 2 ViewTemplate: _EmagazineGrid (lưới ấn phẩm), _EmagazineViewer (trang đọc tương tác Parallax).
    /// </summary>
    public class EmagazineModuleController : BaseControlController<EmagazineConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_EmagazineGrid",
            "_EmagazineViewer"
        };

        private readonly NetworkService _networkService = new NetworkService();

        [OutputCache(Duration = 10, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string viewTemplate = null, int pageIndex = 1, int? id = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int totalRows = 0;
            var list = _networkService.GetEmagazineList(0, pageIndex, config.PageSize > 0 ? config.PageSize : 6, out totalRows);

            EmagazineArticleModel current = null;
            if (id.HasValue && id.Value > 0)
            {
                current = _networkService.GetEmagazineDetail(id.Value);
            }
            else if (list != null && list.Count > 0)
            {
                current = _networkService.GetEmagazineDetail(list[0].ArticleId);
            }

            var vm = new EmagazineViewModel
            {
                Config = config,
                Articles = list,
                CurrentArticle = current,
                TotalRows = totalRows,
                PageIndex = pageIndex,
                PageSize = config.PageSize > 0 ? config.PageSize : 6
            };

            string viewName = "_EmagazineGrid";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView(string.Format("~/Areas/Controls/Views/EmagazineModule/{0}.cshtml", viewName), vm) : View(string.Format("~/Areas/Controls/Views/EmagazineModule/{0}.cshtml", viewName), vm);
        }

        [AllowAnonymous]
        public ActionResult Detail(int id)
        {
            var article = _networkService.GetEmagazineDetail(id);
            if (article == null)
            {
                return HttpNotFound("Không tìm thấy tác phẩm Emagazine yêu cầu.");
            }

            var vm = new EmagazineViewModel
            {
                Config = new EmagazineConfigModel { ViewTemplate = "_EmagazineViewer" },
                CurrentArticle = article
            };

            return ControllerContext.IsChildAction ? (ActionResult)PartialView("~/Areas/Controls/Views/EmagazineModule/_EmagazineViewer.cshtml", vm) : View("~/Areas/Controls/Views/EmagazineModule/_EmagazineViewer.cshtml", vm);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/EmagazineModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(EmagazineConfigModel model)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này." });

            if (model.ControlId.HasValue && !string.IsNullOrWhiteSpace(model.ViewTemplate))
            {
                if (!AllowedTemplates.Contains(model.ViewTemplate))
                    return Json(new { success = false, message = "Mẫu giao diện không hợp lệ." });

                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
                return Json(new { success = true, message = "Cấu hình Emagazine đã được lưu thành công." });
            }

            return Json(new { success = false, message = "Dữ liệu cấu hình không hợp lệ." });
        }
    }
}
