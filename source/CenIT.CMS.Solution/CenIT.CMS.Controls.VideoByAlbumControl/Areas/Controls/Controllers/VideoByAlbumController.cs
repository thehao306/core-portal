using CenIT.CMS.Controls.VideoByAlbumControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class VideoByAlbumController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QLMVideoCache _qLmVideoCache;
        private readonly Media_AlbumCache _albumCache;

        //private readonly QlMVideoBiz _vidBiz;

        public VideoByAlbumController()
        {
            _configCache = new SysControlConfigCache();
            //_vidBiz = new QlMVideoBiz();
            _qLmVideoCache = new QLMVideoCache();
            _albumCache = new Media_AlbumCache();
        }

        // GET: Controls/VideoByAlbum
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigVideo = (VideoByAlbumConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigVideo == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigVideo = JsonConvert.DeserializeObject<VideoByAlbumConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigVideo = new VideoByAlbumConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            currentConfigVideo.SelectedVideo = currentConfigVideo.Album_ID == null ? null : _qLmVideoCache.GetVideoByAlbum(currentConfigVideo.Album_ID.Value, currentConfigVideo.DisplayNumber);

            return PartialView("Index", currentConfigVideo);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigVideo = (VideoByAlbumConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigVideo == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigVideo = JsonConvert.DeserializeObject<VideoByAlbumConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigVideo = new VideoByAlbumConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var albums = _albumCache.GetAllAlbums();
            currentConfigVideo.ListVideoByAlbum = albums.Select(b => new SelectListItem
            {
                Text = b.Album_Name,
                Value = b.Album_ID.ToString()
            }).ToList();

            return PartialView("_Config", currentConfigVideo);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(VideoByAlbumConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (!ModelState.IsValid)
            {
                var albums = _albumCache.GetAllAlbums();
                model.ListVideoByAlbum = albums.Select(b => new SelectListItem
                {
                    Text = b.Album_Name,
                    Value = b.Album_ID.ToString()
                }).ToList();

                return PartialView("_ConfigBody", model);
            }

            Session[$"Control-{model.ControlId}-Config"] = model;
            Session[$"Control-{model.ControlId}-Config-FormData"] = JsonConvert.SerializeObject(model);
            return Json(new
            {
                status = true,
                message = CreateMessage("Control", EnumProcessType.Edit, EnumMsgIcon.Success),
                data = model
            });
        }
    }
}