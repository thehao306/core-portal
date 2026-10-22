using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.NewsHorizontalOneCatControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Configuration;
using System.Web.Hosting;
using TSFramework.Core.Utils;
using System.Collections.Generic;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class NewsHorizontalOneCatController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBNewsCache _newCache;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;

        public string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public NewsHorizontalOneCatController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newCache = new QTTBNewsCache();
        }

        // GET: Controls/
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (NewsHorizontalOneCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewsHorizontalOneCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewsHorizontalOneCatConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            var lstNews = _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            foreach (var t in lstNews)
            {
                t.ImageUrl = SetDefaultImge.SetImage(t.ImageUrl, _defImg);
            }
            currentConfigNew.SelectedNews = lstNews; // _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (NewsHorizontalOneCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewsHorizontalOneCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewsHorizontalOneCatConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            currentConfigNew.ListCat = _catBiz.GetListCat().Select(b => new SelectListItem { Text = b.CatName, Value = b.CatID }).ToList();
            currentConfigNew.ListDirection = new List<SelectListItem> {
                new SelectListItem { Text = "left", Value = "left", Selected = true },
                new SelectListItem { Text = "right", Value = "right" },
                new SelectListItem { Text = "up", Value = "up" },
                new SelectListItem { Text = "down", Value = "down" },
            };
            return PartialView("_Config", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(NewsHorizontalOneCatConfigModel model)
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
                model.ListCat = _catBiz.GetListCat().Select(b => new SelectListItem { Text = b.CatName, Value = b.CatID }).ToList();
                model.ListDirection = new List<SelectListItem> {
                    new SelectListItem { Text = "left", Value = "left", Selected = true },
                    new SelectListItem { Text = "right", Value = "right" },
                    new SelectListItem { Text = "up", Value = "up" },
                    new SelectListItem { Text = "down", Value = "down" },
                };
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