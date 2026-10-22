using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.NewByOneCatControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Configuration;
using System.Web.Hosting;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class NewByOneCatController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBNewsCache _newCache;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;

        public string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public NewByOneCatController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newCache = new QTTBNewsCache();
        }

        // GET: Controls/NewByCat
        public ActionResult Index(Guid? controlId = null)
        {
            if (string.IsNullOrEmpty(culture))
            {
                culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (NewByOneCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewByOneCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewByOneCatConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            //currentConfigNew.SelectedNew = _newBiz.GetNewByCat(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            var SelectedNew = _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber, culture);
            foreach (var t in SelectedNew)
            {
                t.ImageUrl = SetDefaultImge.SetImage(t.ImageUrl, _defImg);
            }
            currentConfigNew.SelectedNew = SelectedNew; // _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (NewByOneCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewByOneCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewByOneCatConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var cats = _catBiz.GetListCat();
            currentConfigNew.ListNewByCat = cats.Select(b => new SelectListItem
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
        public ActionResult Config(NewByOneCatConfigModel model)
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
            var news = _newCache.GetNewsByCacheNews(model.CatID, model.DisplayNumber, culture);
            model.ListNewByCat = news.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            if (!ModelState.IsValid)
            {
                var cats = _catBiz.GetListCat();
                model.ListNewByCat = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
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