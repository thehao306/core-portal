using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.TinTucControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Configuration;
using System.Web.Hosting;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class TinTucController : AppController
    {
        private readonly SysControlConfigCache _configCache; 
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBNewsCache _newCache;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;

        public string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public TinTucController()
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
            var currentConfigNew = (TinTucConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<TinTucConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new TinTucConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            //currentConfigNew.SelectedNew = _newBiz.GetNewByCat(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            var tinTuc = _newCache.GetNewsWithoutNotificationCat(currentConfigNew.ChuyenMucIDs, culture);
            var SelectedNew = tinTuc.Take(currentConfigNew.DisplayNumber).ToList();
            foreach (var t in SelectedNew)
            {
                t.ImageUrl = SetDefaultImge.SetImage(
                    t.ImageUrl,
                    _defImg);
            }

            currentConfigNew.SelectedNew = SelectedNew; // _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (TinTucConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<TinTucConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new TinTucConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            currentConfigNew.ListChuyenMucs = _catCache.GetAll().Where(x => x.Visible == true).ToList();

            return PartialView("_Config", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(TinTucConfigModel model)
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
                var cats = _catBiz.GetListCat();
                model.ListNewByCat = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();

                model.ListChuyenMucs = _catCache.GetAll().Where(x => x.Visible == true).ToList();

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