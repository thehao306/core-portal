using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Gallery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Models;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class AlbumController : AppController
    {
        private readonly Media_AlbumCache _albumCache;
        private readonly Media_PictureCache _pictureCache;
        private readonly SysConfigCache _sysConfigCache;

        public AlbumController()
        {
            PageKey = "album";
            DefaultPanels = new List<Guid?> {
                Guid.Parse("4AA4615B-F1EF-41CC-9053-A4018CDAB14A"),
                Guid.Parse("1E911C46-9CA7-4545-A063-636D57C4BC5C")
            };
            ViewBag.Controls = LstControls;

            _albumCache = new Media_AlbumCache();
            _pictureCache = new Media_PictureCache();
            _sysConfigCache = new SysConfigCache();
        }

        // GET: Album
        public ActionResult Index()
        {
            var model = _albumCache.GetAll();
            #region Infor Meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            if (model.Count > 0)
            {
                anhDaiDien = model[0].URL_Thumb;
            }
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Album_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_Album_PageTitle").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_Album_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_Album_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return View(model);
        }

        public ActionResult Detail(int id)
        {
            //tăng lượt view lên
            _albumCache.AddView(id);

            int total;
            var listPhoto = _pictureCache.Get(id, out total);

            var photo = _albumCache.AlbumDetailGetById(id);

            Album_DetailModel albumDetail = new Album_DetailModel
            {
                Infor = photo,
                Pictures = listPhoto
            };
            #region Infor Meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            if (photo != null)
            {
                TempData["PageTitle"] = photo.Album_Name;
                TempData["Description"] = photo.Album_Name;
                TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{photo.URL_Thumb}";
                TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{photo.URL_Thumb}";
            }
            else
            {
                TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_Album_PageTitle").ConfigValue;
                TempData["Description"] = _sysConfigCache.GetViaKey("meta_Album_Description").ConfigValue;
                TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
                TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            }
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Album_PageType").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_Album_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return View(albumDetail);
        }

        public ActionResult ShowPhoto(int id)
        {
            // tăng lượt view hình ảnh 
            _pictureCache.AddView(id);

            // lấy thông tin photo
            var photoDetail = _pictureCache.GetById(id);

            Photo_DetailModel photo = new Photo_DetailModel();

            int total;
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = null,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            var listPhoto = _pictureCache.Get(photoDetail.Album_ID, out total, dataSearch);

            var list = listPhoto.Where(x => x.Picture_ID != id).ToList();

            photo.Photo_Detail = photoDetail;
            photo.Pictures = list;

            return PartialView("_PhotoView", photo);
        }

        public ActionResult ViewPhoto(int? id = 0)
        {
            if (id == null)
                return Json(new { status = false });
            // tăng lượt view hình ảnh 
            var isSuccess = _pictureCache.AddView(id.Value);
            return Json(new { status = isSuccess });
        }
    }
}