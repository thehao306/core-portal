using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Helpers;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;
using Newtonsoft;
using Newtonsoft.Json;
using CenIT.CMS.WebApp.Models;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class LichCongTacController : AppController
    {
        private readonly SysConfigCache _sysConfigCache = new SysConfigCache();
        private readonly LCT_LichCache _lichCache = new LCT_LichCache();
        private readonly string _dataTitle = AppProcessor.Messagor.GetMessage("LCT_Lich") + " " + AppProcessor.Messagor.GetMessage("LCT_Lich_Tuan");

        public LichCongTacController()
        {
            PageKey = "lich-cong-tac";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("DD646265-9140-4034-B326-05E409B7394D"),
                Guid.Parse("47F704B6-2CE7-4BB0-AD66-A87B054F3E07")
            };
        }

        public ActionResult Index()
        {
            var culture = (string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            var isEnglish = culture.StartsWith("en", StringComparison.OrdinalIgnoreCase);

            var model = new LCT_Lich(); // mặc định có sẵn lịch tuần hiện tại
            var lich = _lichCache.GetByTuan(model.Tuan, model.Nam);
            if (lich != null)
            {
                model.ViewerSrc = this.CreateViewerSrc(lich.PathFile);
            }
            else
            {
                model.ViewerSrc = "";
            }
            // lấy ngày tuần để hiển thị
            model.WeekCurrent = EWeekISO.GetWeek(model.Nam, model.Tuan);

            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_LCT_PageType").ConfigValue;
            TempData["PageTitle"] = isEnglish ? "Work schedule" : _sysConfigCache.GetViaKey("meta_LCT_PageTitle").ConfigValue;
            TempData["Description"] = isEnglish ? "Work schedule - Portal Trung Tam Ward Web Portal" : _sysConfigCache.GetViaKey("meta_LCT_Description").ConfigValue;
            TempData["Keywords"] = isEnglish ? "work schedule, tay nha trang" : _sysConfigCache.GetViaKey("meta_LCT_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion

            return View(model);
        }

        /// <summary>
        /// xử lý thay đổi thời gian
        /// step: -2 là giảm năm; 
        /// step: -1 là giảm tuần; 
        /// step: 0 là thay đổi thời gian
        /// step: +1 là tăng tuần; 
        /// step: +2 là tăng năm; 
        /// </summary>
        [AjaxOnly]
        [HttpPost]
        public ActionResult ChangeTime(int nam, int tuan, int step, string culture = null)
        {
            var currentCulture = !string.IsNullOrEmpty(culture) ? culture : ((string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture());
            if (!string.IsNullOrEmpty(currentCulture))
            {
                try
                {
                    var ci = new System.Globalization.CultureInfo(currentCulture);
                    System.Threading.Thread.CurrentThread.CurrentCulture = ci;
                    System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
                }
                catch { }
            }
            var tuanmoi = new WeekISO();
            switch (step)
            {
                case -2:
                    tuanmoi = EWeekISO.GetWeek(nam - 1, tuan); // giảm một năm
                    break;
                case -1:
                    tuanmoi = EWeekISO.PrevWeek(nam, tuan); // giảm một tuần
                    break;
                case 0:
                    tuanmoi = EWeekISO.GetWeek(nam, tuan); // thay đổi thời gian
                    break;
                case 1:
                    tuanmoi = EWeekISO.NextWeek(nam, tuan); // tăng một tuần 
                    break;
                case 2:
                    tuanmoi = EWeekISO.GetWeek(nam + 1, tuan); // tăng một năm
                    break;
            }

            // tìm lịch tuần mới chính thức
            var model = _lichCache.GetByTuan(tuanmoi.WeekNumber, tuanmoi.WeekYear, true);
            if (model != null)
            {
                // lấy theo lịch tuần mới
                model.ViewerSrc = this.CreateViewerSrc(model.PathFile);
            }
            else
            {
                // tạo lịch tuần tạm để hiển thị
                model = new LCT_Lich(tuanmoi);
                model.ViewerSrc = "";
            }
            // lấy ngày tuần mới để hiển thị
            model.WeekCurrent = tuanmoi;
            return PartialView("_Info", model);
        }

        /// <summary>
        /// tạo đường dẫn tuyệt đối cho viewer
        /// </summary>
        [NonAction]
        private string CreateViewerSrc(string path)
        {
            string _viewerSrc = (ConfigurationManager.AppSettings["ViewerSrc"] ?? "https://docs.google.com/viewer?url={0}&amp;embedded=true");
            string srcPath = string.Format(_viewerSrc, Request.Url.Scheme + "://" + Request.Url.Host + path);
            return srcPath;
        }

    }
}