using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System;
using System.Web.Mvc;
using CenIT.CMS.Controls.Controllers.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using System.Web.Hosting;
using System.Configuration;
using TSFramework.Core.Utils;
using System.Threading;
using System.Globalization;
using CenIT.CMS.Core.Helper;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class TinTuyenTruyenQuangBaController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsCache _newsCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public TinTuyenTruyenQuangBaController()
        {
            _newsCache = new QTTBNewsCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Controls/TinNoiBat
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            // var culture = RouteData.Values["culture"]?.ToString() ?? "en-us";
          // var culture = CultureHelper.GetCurrentCulture();
             //var culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
          //  var culture = Thread.CurrentThread.CurrentCulture.Name;

            controlId = controlId ?? Guid.NewGuid();
            var currentConfig = (TinTuyenTruyenQuangBaConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfig = JsonConvert.DeserializeObject<TinTuyenTruyenQuangBaConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfig = new TinTuyenTruyenQuangBaConfigModel { ControlId = controlId };
                }
            }
            //currentConfig.SelectedTag = _bannerCache.GetByTagName(currentConfig.TagName);

            var tinNoiBat = _newsCache.GetHotTinTuyenTruyenQuangBa(culture);
            foreach (var t in tinNoiBat)
            {
                t.ImageUrl = SetDefaultImge.SetImage(
                   t.ImageUrl,
                   _defImg);
            }
            currentConfig.ListTinNoiBat = tinNoiBat;// _newsCache.GetHot();
            return PartialView("Index", currentConfig);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfig = (TinTuyenTruyenQuangBaConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfig = JsonConvert.DeserializeObject<TinTuyenTruyenQuangBaConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfig = new TinTuyenTruyenQuangBaConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            //var tags = _bannerCache.GetAllTag();
            //currentConfig.ListTinNoiBat = tags.Select(b => new SelectListItem
            //{
            //    Text = b.TagName,
            //    Value = b.TagName
            //}).ToList();

            return PartialView("_Config", currentConfig);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(TinTuyenTruyenQuangBaConfigModel model)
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
                //int iTotal;
                //var banners = _bannerCache.Get(out iTotal);
                //model.ListTinNoiBat = banners.Select(b => new SelectListItem
                //{
                //    Text = b.TagName,
                //    Value = b.TagName
                //}).ToList();

                return PartialView("_ConfigBody", model);
            }

            //var configControl = new SysControlConfigModel
            //{
            //    ControlId = model.ControlId,
            //    FormData = JsonConvert.SerializeObject(model),
            //    UpdatedBy = User?.UserName
            //};
            //_configCache.Save(configControl);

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