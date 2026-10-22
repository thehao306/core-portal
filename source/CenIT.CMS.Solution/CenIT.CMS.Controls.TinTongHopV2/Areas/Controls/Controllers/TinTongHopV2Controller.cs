using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Controls.Controllers.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using System.Web.Hosting;
using System.Configuration;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class TinTongHopV2Controller : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsCache _newsCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public TinTongHopV2Controller()
        {
            _newsCache = new QTTBNewsCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Controls/TinTongHopV2
        public ActionResult Index(Guid? controlId = null)
        {
            if (string.IsNullOrEmpty(culture))
            {
                culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }
            controlId = controlId ?? Guid.NewGuid();
            var currentConfig = (TinTongHopV2ConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfig = JsonConvert.DeserializeObject<TinTongHopV2ConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfig = new TinTongHopV2ConfigModel { ControlId = controlId };
                }
            }
            //currentConfig.SelectedTag = _bannerCache.GetByTagName(currentConfig.TagName);

            // Stored procedure khong nhan tham so so luong, nen cat danh sach o day
            // theo cau hinh cua control. Chan duoi 1 de cau hinh loi (0/am) khong
            // lam control trong tron.
            var soNoiBat = currentConfig.SoTinNoiBat > 0 ? currentConfig.SoTinNoiBat : 10;
            var soTinMoi = currentConfig.SoTinMoi > 0 ? currentConfig.SoTinMoi : 10;

            var tinNoiBat = _newsCache.GetHot(culture).Take(soNoiBat).ToList();
            foreach (var t in tinNoiBat)
            {
                t.ImageUrl = SetDefaultImge.SetImage(
                   t.ImageUrl,
                   _defImg);
            }
            var tinMoi = _newsCache.GetTinMoi(culture).Take(soTinMoi).ToList();
            foreach (var t in tinMoi)
            {
                t.ImageUrl = SetDefaultImge.SetImage(
                   t.ImageUrl,
                   _defImg);
            }
            currentConfig.ListTinNoiBat = tinNoiBat;
            currentConfig.ListTinMoi = tinMoi;
            
            
            return PartialView("Index", currentConfig);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfig = (TinTongHopV2ConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfig = JsonConvert.DeserializeObject<TinTongHopV2ConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfig = new TinTongHopV2ConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            //var tags = _bannerCache.GetAllTag();
            //currentConfig.ListTinTongHopV2 = tags.Select(b => new SelectListItem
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
        public ActionResult Config(TinTongHopV2ConfigModel model)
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
                //model.ListTinTongHopV2 = banners.Select(b => new SelectListItem
                //{
                //    Text = b.TagName,
                //    Value = b.TagName
                //}).ToList();

                return PartialView("_ConfigBody", model);
            }

            // Luu xuong DB de cau hinh con lai sau khi het phien lam viec.
            var configControl = new SysControlConfigModel
            {
                ControlId = model.ControlId,
                FormData = JsonConvert.SerializeObject(model),
                UpdatedBy = User?.UserName
            };
            _configCache.Save(configControl);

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