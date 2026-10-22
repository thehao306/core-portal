using CenIT.CMS.Controls.BannerControl.Areas.Controls.Models;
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
    public class BannerController : AppController
    {
        private readonly TU_BannerCache _bannerCache;
        private readonly SysControlConfigCache _configCache;

        public BannerController()
        {
            _bannerCache = new TU_BannerCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Controls/Banner
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigBanner = (BannerConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            currentConfigBanner.SelectedBanner = currentConfigBanner.BannerId.HasValue ? _bannerCache.GetById(currentConfigBanner.BannerId.Value) : null;

            return PartialView("Index", currentConfigBanner);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigBanner = (BannerConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            int iTotal;
            var banners = _bannerCache.Get(out iTotal);
            currentConfigBanner.ListBanner = banners.Where(x => x.Is_Show == true)
                .Select(b => new SelectListItem
                {
                    Text = b.TagName,
                    Value = b.Banner_ID.ToString(),
                    Group = new SelectListGroup { Name = b.Type_Banner == 0 ? "Banner tuyên truyền" : "Banner liên kết (slide)" }
                }).ToList();

            return PartialView("_Config", currentConfigBanner);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(BannerConfigModel model)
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
                model.ListBanner = banners.Where(x => x.Is_Show == true)
                    .Select(b => new SelectListItem
                    {
                        Text = b.TagName,
                        Value = b.Banner_ID.ToString(),
                        Group = new SelectListGroup { Name = b.Type_Banner == 0 ? "Banner tuyên truyền" : "Banner liên kết (slide)" }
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