using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Models;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class CategoryController : AppController
    {
        private readonly QTTBChuyenMucCache _cateCl;
        private readonly QTTBNewsCache _newCl;
        private readonly SysConfigCache _sysConfigCache;

        public CategoryController()
        {
            PageKey = "chuyen-muc";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("25A3EC78-7200-4AF5-A626-02642B7D6E39"),
                Guid.Parse("C6606245-1B46-4773-A3B8-B7FAEC2F4895")
            };
            _cateCl = new QTTBChuyenMucCache();
            _newCl = new QTTBNewsCache();
            _sysConfigCache = new SysConfigCache();
        }

        #region Chuyên Mục

        public ActionResult Index(string cate = null, int page = 1)
        {
            if (string.IsNullOrEmpty(culture))
            {
                culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }

            var cateArticle = _cateCl.GetById(cate);
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            if (cateArticle == null)
            {
                #region Infor meta
                TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_Category_PageTitle").ConfigValue;
                TempData["Description"] = _sysConfigCache.GetViaKey("meta_Category_Description").ConfigValue;
                TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_Category_Keywords").ConfigValue;
                #endregion
                // lấy ds chuyên mục đệ quy
                cateArticle = new QTTBChuyenMucModel
                {
                    ListCatRecur = new List<QTTBChuyenMucModel>(),
                    CatName = AppProcessor.Messagor.GetMessage("Title_ChuyenMuc")
                };
            }
            else
            {
                // lấy ds chuyên mục đệ quy
                cateArticle.ListCatRecur = _cateCl.GetRecurByID(cate);
                #region Infor meta
                TempData["PageTitle"] = cateArticle.CatName;
                TempData["Description"] = cateArticle.Description;
                TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_Category_Keywords").ConfigValue + cateArticle.CatName;
                #endregion
            }

            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Category_PageType").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;

            // [ATTT B2 & B3 FIX] Kết xuất nội dung phía máy chủ (SSR) và phân trang chuẩn GET
            int pageSize = 10;
            if (page < 1) page = 1;
            int total = 0;
            var dataSearch = new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "DESC",
                StartIndex = (page - 1) * pageSize,
                PageSize = pageSize
            };
            List<QTTBNewsModel> lstData = null;
            if (!string.IsNullOrEmpty(cate))
            {
                lstData = _newCl.GetByCatID(cate, out total, culture, dataSearch);
            }
            ViewBag.Articles = lstData ?? new List<QTTBNewsModel>();
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CatID = cate;

            return View(cateArticle);
        }

        // lấy danh sách tin theo chuyên mục
        [HttpPost]
        public ActionResult ArticleGetByCatID(string CatID)
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = "1",
                OrderDir = "DESC",
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            List<QTTBNewsModel> lstData = _newCl.GetByCatID(CatID, out total, culture, dataSearch);
            // xử lý render model thành dạng HTML
            List<CatNewsModel> lstNews = new List<CatNewsModel>();
            foreach (var news in lstData)
            {
                string htmlNews = RenderViewToString(ControllerContext, "_ArticleTemplate", news);
                lstNews.Add(new CatNewsModel(htmlNews));
            }
            var data = lstNews;
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        #endregion

        public ActionResult NotFound()
        {
            return PartialView("_NotFound");
        }
    }
}