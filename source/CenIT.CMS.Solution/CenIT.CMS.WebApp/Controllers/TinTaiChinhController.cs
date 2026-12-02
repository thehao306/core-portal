using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class TinTaiChinhController : AppController
    {
        private readonly Cate_TinTaiChinhCache _tintcCache;
        private readonly SysConfigCache _sysConfigCache;

        public TinTaiChinhController()
        {
            PageKey = "tin-tai-chinh";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("9E3A2C47-8F6D-4B9F-9C21-7D8F3C6B1A42"),
                Guid.Parse("F4B8D2A1-6E5C-4A7B-9E03-2C9D7A5B8F61")
            };
            _tintcCache = new Cate_TinTaiChinhCache();
            _sysConfigCache = new SysConfigCache();
        }

        #region Load tin tài chính
        public ActionResult Index(string cate = null)
        {
            var search = new BaseSearchModel
            {
                Search = null,
                Order = "0",
                OrderDir = "DESC",
                StartIndex = 0,
                PageSize = 10
            };

            List<Cate_TinTaiChinhModel> listNews;
            try
            {
                int total;
                listNews = _tintcCache.Get(out total, culture, search) ?? new List<Cate_TinTaiChinhModel>();
            }
            catch (Exception)
            {
                listNews = new List<Cate_TinTaiChinhModel>();
            }

            return View("Index", listNews);
        }

        [HttpGet]
        public ActionResult LoadTinTaiChinh(int pageIndex = 0)
        {
            if (pageIndex < 0) pageIndex = 0;

            var search = new BaseSearchModel
            {
                Search = null,
                Order = "0",
                OrderDir = "DESC",
                StartIndex = pageIndex * 10,
                PageSize = 10
            };

            List<Cate_TinTaiChinhModel> listNews;
            try
            {
                int total;
                listNews = _tintcCache.Get(out total, culture, search) ?? new List<Cate_TinTaiChinhModel>();
            }
            catch (Exception)
            {
                listNews = new List<Cate_TinTaiChinhModel>();
            }

            ViewBag.PageIndex = pageIndex;

            return PartialView("_TinTaiChinhList", listNews);
        }
        #endregion
    }
}
