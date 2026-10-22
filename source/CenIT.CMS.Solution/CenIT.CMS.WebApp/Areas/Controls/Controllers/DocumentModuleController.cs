using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class DocumentModuleController : BaseControlController<DocumentModuleConfigModel>
    {
        private readonly VbVanBanCache _docCache;
        private readonly VbLoaiVanBanCache _typeCache;

        public DocumentModuleController()
        {
            _docCache = new VbVanBanCache();
            _typeCache = new VbLoaiVanBanCache();
        }

        [OutputCache(Duration = 60, VaryByParam = "controlId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string culture = RouteData?.Values?["culture"]?.ToString() ?? "vi-VN";
            int limit = config.PageSize > 0 ? config.PageSize : 5;

            int total;
            var searchObj = new BaseSearchModel { StartIndex = 0, PageSize = limit };
            var searchFilter = new VanBanSearchModel();
            if (config.LoaiVanBanId.HasValue && config.LoaiVanBanId.Value > 0)
            {
                searchFilter.LoaiVanBanID = config.LoaiVanBanId.Value;
            }

            var docs = _docCache.Get(out total, searchObj, searchFilter, culture);
            config.ListDocuments = docs != null ? docs.Take(limit).ToList() : new List<VbVanBanModel>();
            config.ListCategories = _typeCache.GetAll() ?? new List<VbLoaiVanBanModel>();

            return PartialView("~/Areas/Controls/Views/DocumentModule/Index.cshtml", config);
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
            ViewBag.Categories = _typeCache.GetAll() ?? new List<VbLoaiVanBanModel>();

            return PartialView("~/Areas/Controls/Views/DocumentModule/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(DocumentModuleConfigModel model)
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
