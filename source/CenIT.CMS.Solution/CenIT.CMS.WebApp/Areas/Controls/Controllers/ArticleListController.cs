using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class ArticleListController : BaseControlController<ArticleListConfigModel>
    {
        private readonly QTTBNewsCache _newsCache;
        private readonly QTTBChuyenMucCache _categoryCache;

        public ArticleListController()
        {
            _newsCache = new QTTBNewsCache();
            _categoryCache = new QTTBChuyenMucCache();
        }

        [OutputCache(Duration = 60, VaryByParam = "controlId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            int limit = config.PageSize > 0 ? config.PageSize : 6;

            List<QTTBNewsModel> newsList;

            if (config.OrderBy == "TopView")
            {
                newsList = _newsCache.GetTinXemNhieu(culture);
            }
            else if (config.OrderBy == "Featured")
            {
                newsList = _newsCache.GetHot(culture);
            }
            else if (!string.IsNullOrWhiteSpace(config.CategoryIds))
            {
                newsList = _newsCache.GetTinTucHienThiDangLuoi(config.CategoryIds, culture, limit);
            }
            else
            {
                newsList = _newsCache.GetTinMoi(culture);
            }

            if (newsList != null && newsList.Count > 0)
            {
                config.ListNews = newsList.Take(limit).ToList();
            }
            else
            {
                config.ListNews = new List<QTTBNewsModel>();
            }

            // Nạp danh mục nếu dùng template MultiCatTabs
            if (config.ViewTemplate == "MultiCatTabs")
            {
                config.ListCategories = _categoryCache.GetAll() ?? new List<QTTBChuyenMucModel>();
            }

            return PartialView("~/Areas/Controls/Views/ArticleList/Index.cshtml", config);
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

            ViewBag.Categories = _categoryCache.GetAll() ?? new List<QTTBChuyenMucModel>();

            return PartialView("~/Areas/Controls/Views/ArticleList/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(ArticleListConfigModel model)
        {
            if (!(User?.IsEditor ?? false))
            {
                return Json(new { status = false, message = "Bạn không có quyền thực hiện thao tác này." });
            }

            if (!model.ControlId.HasValue || model.ControlId.Value == Guid.Empty)
            {
                return Json(new { status = false, message = "ID Control không hợp lệ." });
            }

            string err;
            bool success = SaveControlConfig(model.ControlId.Value, model, User.Identity.Name, out err);
            return Json(new { status = success, message = success ? "Lưu cấu hình thành công!" : err });
        }
    }
}
