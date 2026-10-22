using CenIT.CMS.Controls.BannerAutoSlideControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class BannerAutoSlideController : AppController
    {
        private readonly TU_BannerCache _bannerCache;
        private readonly SysControlConfigCache _configCache;

        public BannerAutoSlideController()
        {
            _bannerCache = new TU_BannerCache();
            _configCache = new SysControlConfigCache();
        }

        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigBanner = (BannerAutoSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerAutoSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerAutoSlideConfigModel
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
            var currentConfigBanner = (BannerAutoSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerAutoSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerAutoSlideConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var tags = _bannerCache.GetAllTag();
            currentConfigBanner.ListBannerAutoSlide = tags.Select(b => new SelectListItem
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
        public ActionResult Config(BannerAutoSlideConfigModel model)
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
                model.ListBannerAutoSlide = banners.Select(b => new SelectListItem
                {
                    Text = b.TagName,
                    Value = b.TagName
                }).ToList();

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