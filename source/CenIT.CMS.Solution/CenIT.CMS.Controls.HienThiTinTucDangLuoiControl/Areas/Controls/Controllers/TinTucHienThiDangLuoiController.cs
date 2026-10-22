using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Controls.TinTucHienThiDangLuoiControl.Areas.Controls.Models;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class TinTucHienThiDangLuoiController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;
        private readonly QTTBNewsCache _newCache;

        public TinTucHienThiDangLuoiController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newCache = new QTTBNewsCache();
        }
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (TinTucHienThiDangLuoiConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<TinTucHienThiDangLuoiConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new TinTucHienThiDangLuoiConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            currentConfigNew.SelectedNew = _newCache.GetTinTucHienThiDangLuoi(currentConfigNew.ChuyenMucIDs,culture, currentConfigNew.DisplayNumber).ToList();
            return PartialView("Index", currentConfigNew);
        }


        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (TinTucHienThiDangLuoiConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<TinTucHienThiDangLuoiConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new TinTucHienThiDangLuoiConfigModel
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
        public ActionResult Config(TinTucHienThiDangLuoiConfigModel model)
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