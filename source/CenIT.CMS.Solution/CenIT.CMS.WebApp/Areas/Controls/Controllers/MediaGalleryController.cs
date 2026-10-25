using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Models.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class MediaGalleryController : BaseControlController<MediaGalleryConfigModel>
    {
        private readonly Media_AlbumCache _albumCache;
        private readonly QLMVideoCache _videoCache;

        public MediaGalleryController()
        {
            _albumCache = new Media_AlbumCache();
            _videoCache = new QLMVideoCache();
        }

        [OutputCache(Duration = 60, VaryByParam = "controlId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            int limit = config.PageSize > 0 ? config.PageSize : 8;

            if (config.MediaType == "Video")
            {
                int total;
                var videos = _videoCache.Get(out total, null, 0);
                config.ListVideos = videos != null ? videos.Take(limit).ToList() : new List<QLMVideoModel>();
            }
            else
            {
                var albums = _albumCache.GetAll();
                config.ListAlbums = albums != null ? albums.Take(limit).ToList() : new List<Photo_AlbumModel>();
            }

            return PartialView("~/Areas/Controls/Views/MediaGallery/Index.cshtml", config);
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

            return PartialView("~/Areas/Controls/Views/MediaGallery/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(MediaGalleryConfigModel model)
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
