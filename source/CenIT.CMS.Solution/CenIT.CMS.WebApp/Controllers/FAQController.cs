using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Question;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Processors;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class FAQController : AppController
    {
        private readonly SysConfigCache _sysConfigCache;
        private readonly QA_QuestionsCache _FAQCache;
        private readonly string _dataTitle = AppProcessor.Messagor.GetMessage("QA_Question_Title");

        public FAQController()
        {
            PageKey = "FAQ-cau-hoi-thuong-gap";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("35E7DC99-E93B-4120-B40A-8E78959F56CD"),
                Guid.Parse("77CD49CB-7D6A-4F5E-A809-CB2B651CD35D")
            };

            _sysConfigCache = new SysConfigCache();
            _FAQCache = new QA_QuestionsCache();
        }

        public ActionResult Index()
        {
            ViewBag.Title = _dataTitle;
            var Faqs = _FAQCache.GetFE(culture);
            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_FAQ_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_FAQ_PageType").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_FAQ_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_FAQ_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return View(Faqs);
        }
    }
}