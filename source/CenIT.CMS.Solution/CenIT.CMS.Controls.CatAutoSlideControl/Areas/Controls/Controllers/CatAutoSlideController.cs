using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.CatAutoSlideControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class CatAutoSlideController : AppController
    {
        private readonly SysControlConfigCache _configCache; 
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;
        private readonly QTTBNewsCache _newCache;

        public CatAutoSlideController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newCache = new QTTBNewsCache();
        }

        // GET: Controls/CatAutoSlide
        public ActionResult Index(Guid? controlId = null)
        {
            var culture = (string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (CatAutoSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<CatAutoSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new CatAutoSlideConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            if (currentConfigNew.DisplayNumber <= 0)
            {
                currentConfigNew.DisplayNumber = 10;
            }

            currentConfigNew.SelectedNew = _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber, culture)
                                          ?? new List<QTTBTinBaiMoiByCatModel>();
            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (CatAutoSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<CatAutoSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new CatAutoSlideConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            if (string.IsNullOrEmpty(currentConfigNew.CatTitleVN) && !string.IsNullOrEmpty(currentConfigNew.CatTitle))
            {
                currentConfigNew.CatTitleVN = currentConfigNew.CatTitle;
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
        public ActionResult Config(CatAutoSlideConfigModel model)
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

            //Tên chuyên mục
            var catObj = _catCache.GetById(model.CatID);
            if (catObj != null)
            {
                model.CatTitle = catObj.CatName;
                if (string.IsNullOrEmpty(model.CatTitleVN))
                {
                    model.CatTitleVN = catObj.CatName;
                }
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