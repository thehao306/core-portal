using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class BannerModuleController : BaseControlController<BannerModuleConfigModel>
    {
        private readonly TU_BannerCache _bannerCache;

        public BannerModuleController()
        {
            _bannerCache = new TU_BannerCache();
        }

        [OutputCache(Duration = 60, VaryByParam = "controlId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            int limit = config.PageSize > 0 ? config.PageSize : 5;

            List<TU_BannerModel> banners = null;
            if (!string.IsNullOrWhiteSpace(config.TagName))
            {
                banners = _bannerCache.GetByTagName(config.TagName, culture);
            }

            if (banners == null || banners.Count == 0)
            {
                int total;
                banners = _bannerCache.Get(out total, null, null);
            }

            config.ListBanners = banners != null ? banners.Take(limit).ToList() : new List<TU_BannerModel>();
            return PartialView("~/Areas/Controls/Views/BannerModule/Index.cshtml", config);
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

            return PartialView("~/Areas/Controls/Views/BannerModule/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(BannerModuleConfigModel model)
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
