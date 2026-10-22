using CenIT.CMS.Controls.SildeControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class SildeControlController : AppController
    {
        private readonly Media_AlbumCache _albumCache;
        private readonly Media_PictureCache _imageCache;
        private readonly SysControlConfigCache _configCache;

        public SildeControlController()
        {
            _albumCache = new Media_AlbumCache();
            _imageCache = new Media_PictureCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: SildeControl
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigAlbum = (SlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigAlbum == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigAlbum = JsonConvert.DeserializeObject<SlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigAlbum = new SlideConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            currentConfigAlbum.SelectedAlbum = currentConfigAlbum.AlbumId == null ? null : _albumCache.GetById(currentConfigAlbum.AlbumId.Value);
            if (currentConfigAlbum.SelectedAlbum != null)
            {
                int iTotal;
                currentConfigAlbum.ListImages = _imageCache.Get(currentConfigAlbum.SelectedAlbum.Album_ID, out iTotal);
            }

            return PartialView("Index", currentConfigAlbum);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigAlbum = (SlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigAlbum == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigAlbum = JsonConvert.DeserializeObject<SlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigAlbum = new SlideConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            int iTotal;
            var albums = _albumCache.Get(out iTotal);
            currentConfigAlbum.ListAlbums = albums.Select(b => new ListItem
            {
                Text = b.Album_Name,
                Value = b.Album_ID.ToString()
            }).ToList();

            return PartialView("_Config", currentConfigAlbum);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(SlideConfigModel model)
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
                int iTotal;
                var albums = _albumCache.Get(out iTotal);
                model.ListAlbums = albums.Select(b => new ListItem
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