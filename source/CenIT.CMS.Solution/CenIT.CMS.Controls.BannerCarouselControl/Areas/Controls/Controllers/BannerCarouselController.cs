using System;
using System.Linq;
using System.Web.Mvc;
using TSFramework.Core.Enums;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;
using CenIT.CMS.Controls.BannerCarouselControl.Areas.Controls.Models;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class BannerCarouselController : AppController
    {
        private readonly TU_BannerCache _bannerCache;
        private readonly SysControlConfigCache _configCache;

        public BannerCarouselController()
        {
            _bannerCache = new TU_BannerCache();
            _configCache = new SysControlConfigCache();
        }

        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigBanner = (BannerCarouselConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerCarouselConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerCarouselConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            currentConfigBanner.SelectedTag = _bannerCache.GetByTagName(currentConfigBanner.TagName, culture);
            return PartialView("Index", currentConfigBanner);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigBanner = (BannerCarouselConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerCarouselConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerCarouselConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var tags = _bannerCache.GetAllTag();
            currentConfigBanner.ListBannerSlide = tags.Select(b => new SelectListItem
            {
                Text = b.TagName,
                Value = b.TagName
            }).ToList();

            return PartialView("_Config", currentConfigBanner);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(BannerCarouselConfigModel model)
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
                var banners = _bannerCache.Get(out iTotal);
                model.ListBannerSlide = banners.Select(b => new SelectListItem
                {
                    Text = b.TagName,
                    Value = b.TagName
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