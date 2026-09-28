using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class VideosController : AppController
    {
        private readonly Media_AlbumCache _albumCache;
        private readonly QLMVideoCache _qLmVideoCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly Media_AlbumBiz _mediaAlbumBiz;
        //private readonly QLMVideoBiz qLMVideoBiz;

        public VideosController()
        {
            PageKey = "video";
            DefaultPanels = new List<Guid?> {
                Guid.Parse("82AA9EEF-9A4A-4A48-903F-9275F8E140C1"),
                Guid.Parse("7F4C8E1D-3A62-4C3F-9A91-8E5E2D6B7C4A")
            };

            _qLmVideoCache = new QLMVideoCache();
            _albumCache = new Media_AlbumCache();
            //qLMVideoBiz = new QLMVideoBiz();
            _mediaAlbumBiz = new Media_AlbumBiz();
            _qLmVideoCache = new QLMVideoCache();
            _sysConfigCache = new SysConfigCache();
        }

        // GET: Video
        public ActionResult Index(string id)
        {
            var dataVideo = new ListVideoByAlbumModel();
            int idAlBum = 0;

            if (!string.IsNullOrEmpty(id))
            {
                var sAlbumInfo = EString.GetValueFromStringBaseOnTemplate("(.*?)", id)?[0];
                var sptInfos = sAlbumInfo.Split('-');
                idAlBum = int.Parse(sptInfos[sptInfos.Length - 1]);
            }

            if (idAlBum > 0)
            {
                var dataAlbum = _albumCache.GetById(idAlBum);
                dataVideo.listIndexView = _qLmVideoCache.GetByAlbumID(idAlBum);
                dataVideo.Album_Name = dataAlbum.Album_Name;
                dataVideo.Album_ID = idAlBum;
                //dataVideo.listTagName = _albumCache.AlbumVideo_GetAll();
                var allAlbum = _albumCache.AlbumVideo_GetAll();
                dataVideo.listTagName = new List<QLMVideoGetAllAlbumModel>();
                foreach (var album in allAlbum)
                {
                    if (_qLmVideoCache.GetByAlbumID(album.Album_ID).Count > 0)
                    {
                        dataVideo.listTagName.Add(album);
                    }
                }
                #region Infor meta
                TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{dataAlbum.URL_Thumb}";
                TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{dataAlbum.URL_Thumb}";
                #endregion
                if (dataVideo.listIndexView.Count > 0)
                {
                    _mediaAlbumBiz.UpView(idAlBum);
                    _qLmVideoCache.UpViewVideo(dataVideo.listIndexView[0].Video_ID.Value);
                }
                ViewBag.Album = dataAlbum.Album_Name;
            }
            else
            {
                var dataNullAlbum = _albumCache.AlbumVideo_GetAll();
                if (dataNullAlbum.Count > 0)
                {
                    var item = dataNullAlbum[dataNullAlbum.Count - 1];
                    idAlBum = item.Album_ID;
                    var dataAlbum = _albumCache.GetById(idAlBum);
                    dataVideo.listIndexView = _qLmVideoCache.GetByAlbumID(idAlBum);
                    dataVideo.Album_Name = dataAlbum.Album_Name;
                    dataVideo.Album_ID = idAlBum;
                    dataVideo.listTagName = dataNullAlbum;
                    #region Infor meta
                    TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{dataAlbum.URL_Thumb}";
                    TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{dataAlbum.URL_Thumb}";
                    #endregion
                    if (dataVideo.listIndexView.Count > 0)
                    {
                        _mediaAlbumBiz.UpView(idAlBum);
                        _qLmVideoCache.UpViewVideo(dataVideo.listIndexView[0].Video_ID.Value);
                    }
                    ViewBag.Album = dataAlbum.Album_Name;
                }
            }
            #region Infor meta
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Video_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_Video_PageTitle").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_Video_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_Video_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return View(dataVideo);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult UpdateView(int Album_ID, int Video_ID)
        {
            _mediaAlbumBiz.UpView(Album_ID);
            _qLmVideoCache.UpViewVideo(Video_ID);
            return Json(new { status = true, data = "Update Thanh cong" });
        }

        public ActionResult detail(string id)
        {
            var dataVideo = new ListVideoByAlbumModel();

            var sDetaiVideoAlbumInfo = EString.GetValueFromStringBaseOnTemplate("(.*?)", id)?[0];
            var sptInfos = sDetaiVideoAlbumInfo.Split('-');
            var idDetailVideoAlBum = int.Parse(sptInfos[sptInfos.Length - 1]);

            var video = _qLmVideoCache.GetById(idDetailVideoAlBum);

            var dataAlbum = _albumCache.GetById(video.Album_ID);

            dataVideo.listIndexView = _qLmVideoCache.GetByAlbumID(video.Album_ID);
            dataVideo.Album_Name = dataAlbum.Album_Name;
            dataVideo.Album_ID = video.Album_ID;
            dataVideo.Video_ID = video.Video_ID.GetValueOrDefault(0);
            dataVideo.listTagName = _albumCache.AlbumVideo_GetAll();
            if (dataVideo.listIndexView.Count > 0)
            {
                _mediaAlbumBiz.UpView(video.Album_ID);
                _qLmVideoCache.UpViewVideo(dataVideo.listIndexView[0].Video_ID.Value);
            }
            ViewBag.Album = dataAlbum.Album_Name;
            return View("Index", dataVideo);
        }
    }
}