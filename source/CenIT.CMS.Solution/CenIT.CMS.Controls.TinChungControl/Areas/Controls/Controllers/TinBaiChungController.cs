using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.TinBaiChungControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using TSFramework.Core.Utils;
using System.Configuration;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class TinBaiChungController : AppController
    {
        private readonly SysControlConfigCache _configCache; 
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;
        private readonly QTTBNewsCache _newCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public TinBaiChungController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newCache = new QTTBNewsCache();
        }

        // GET: Controls/NewByCat
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (TinBaiChungConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<TinBaiChungConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new TinBaiChungConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            //currentConfigNew.SelectedNew = _newBiz.GetNewByCat(currentConfigNew.CatID, 20);
            var SelectedNew = _newCache.GetNewsByCacheNews(currentConfigNew.CatID, 20);
            foreach(var item in SelectedNew)
            {

                item.ImageUrl = SetDefaultImge.SetImage(
                                item.ImageUrl,
                                _defImg);
            }
            currentConfigNew.SelectedNew = SelectedNew; //_newCache.GetNewsByCacheNews(currentConfigNew.CatID, 20);

            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (TinBaiChungConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<TinBaiChungConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new TinBaiChungConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var cats = _catBiz.GetListCat();
            currentConfigNew.ListNewSlide = cats.Select(b => new SelectListItem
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
        public ActionResult Config(TinBaiChungConfigModel model)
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
            //var news = _newBiz.GetNewByCat(model.CatID, 20);
            var news = _newCache.GetNewsByCacheNews(model.CatID, 20);
            model.ListNewSlide = news.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            if (!ModelState.IsValid)
            {
                var cats = _catBiz.GetListCat();
                model.ListNewSlide = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                return PartialView("_ConfigBody", model);
            }

            //Tên chuyên mục
            if (model.ListNewSlide.Count > 0)
            {
                model.CatTitle = _catCache.GetById(model.CatID).CatName; //news.First(p => p.CatID == model.CatID).CatName;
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