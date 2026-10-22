using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.NewsMarqueeByOneCatControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Configuration;
using System.Web.Hosting;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class NewsMarqueeByOneCatController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBNewsCache _newCache;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;

        public string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public NewsMarqueeByOneCatController()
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
            var currentConfigNew = (NewsMarqueeByOneCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewsMarqueeByOneCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewsMarqueeByOneCatConfigModel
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
            var currentConfigNew = (NewsMarqueeByOneCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewsMarqueeByOneCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewsMarqueeByOneCatConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var cats = _catBiz.GetListCat();
            currentConfigNew.ListCat = cats.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            return PartialView("_Config", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(NewsMarqueeByOneCatConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            //Lấy danh sách chuyên mục
            var news = _newCache.GetNewsByCacheNews(model.CatID, model.DisplayNumber);
            model.ListCat = news.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            if (!ModelState.IsValid)
            {
                var cats = _catBiz.GetListCat();
                model.ListCat = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();

                return PartialView("_ConfigBody", model);
            }

            //Tên chuyên mục
            if (model.ListCat.Count > 0)
            {
                model.CatTitle = _catCache.GetById(model.CatID).CatName; // news.First(p => p.CatID == model.CatID).CatName;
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