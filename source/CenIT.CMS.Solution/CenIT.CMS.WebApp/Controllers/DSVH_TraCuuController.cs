using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Models;
using Syncfusion.DocIO.DLS;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class DSVH_TraCuuController : AppController
    {
        private readonly Cate_CapDiTichCache capDiTichCache;
        private readonly Cate_DiaBanCache diaBanCache;
        private readonly Cate_LoaiHinhDiTichCache loaiHinhDiTichCache;
        private readonly DSVH_DiSanVanHoaCache diSanVanHoaCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	
        public DSVH_TraCuuController()
        {
            PageKey = "di-san-van-hoa/danh-sach";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("5B7A40D8-5B06-45F6-A5CB-221BF5805941"),
                Guid.Parse("2304C3CE-10E6-467F-BE8A-B598767ADE0E")
            };
            capDiTichCache = new Cate_CapDiTichCache();
            diaBanCache = new Cate_DiaBanCache();
            loaiHinhDiTichCache = new Cate_LoaiHinhDiTichCache();
            diSanVanHoaCache = new DSVH_DiSanVanHoaCache();
            _sysConfigCache = new SysConfigCache();
        }


        // GET: DSVH_TraCuu
        public ActionResult Index(string tk, int? cdt, int? ldt, int? db, int page = 1, int pageSize = 10, string culture = "vi-vn")
        {
            var model = new DSVH_TraCuuModel()
            {
                LoaiHinhDiTichIDs = loaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                CapDiTichIDs = capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                DiaBanIDs = diaBanCache.GetAll().Where(x => x.HienThi == true).ToList(),
                Keyword = tk,
                CapDiTich_ID = cdt,
                DiaBan_ID = db,
                LoaiHinhDS_ID = ldt
            };

            var data = diSanVanHoaCache.GetTraCuu(model, culture);

            // ds chuyên mục
            model.lsCats = DSCat(data);

            if (model.lsCats != null && model.lsCats.Count > 0) {
                var allArticles = model.lsCats[0].lsArticles;
                ViewBag.Title = $"Tìm kiếm";

                var totalItems = allArticles.Count;
                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                // Lấy dữ liệu cho trang hiện tại
                var pagedArticles = allArticles
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                model.lsCats[0].lsArticles = pagedArticles;
                model.lsCats[0].CurrentPage = page;
                model.lsCats[0].TotalPages = totalPages;
                model.lsCats[0].PageSize = pageSize;
                model.lsCats[0].TotalItems = totalItems;
            }

            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_SearchArt_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_SearchArt_PageTitle").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_SearchArt_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_SearchArt_Keywords").ConfigValue;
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

        [HttpGet]
        public ActionResult LoadDSVH(string tk, int? cdt, int? ldt, int? db, int page = 1, int pageSize = 10, string lanKey = "vi-vn")
        {
            var model = new DSVH_TraCuuModel()
            {
                LoaiHinhDiTichIDs = loaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                CapDiTichIDs = capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                DiaBanIDs = diaBanCache.GetAll().Where(x => x.HienThi == true).ToList(),
                Keyword = tk,
                CapDiTich_ID = cdt,
                DiaBan_ID = db,
                LoaiHinhDS_ID = ldt
            };

            var data = diSanVanHoaCache.GetTraCuu(model, lanKey);

            // ds chuyên mục
            model.lsCats = DSCat(data);

            var result = new CatDSVHModel();

            if (model.lsCats != null && model.lsCats.Count > 0)
            {
                var allArticles = model.lsCats[0].lsArticles;
                ViewBag.Title = $"Tìm kiếm";

                var totalItems = allArticles.Count;
                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                // Lấy dữ liệu cho trang hiện tại
                var pagedArticles = allArticles
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                model.lsCats[0].lsArticles = pagedArticles;
                model.lsCats[0].CurrentPage = page;
                model.lsCats[0].TotalPages = totalPages;
                model.lsCats[0].PageSize = pageSize;
                model.lsCats[0].TotalItems = totalItems;

                result = model.lsCats[0];
            }

            return PartialView("_ArticlesInCate", result);
        }

        /// <summary>
        /// Lấy ds chuyên mục
        /// </summary>
        /// <param name="lsTin"></param>
        /// <param name="catId"></param>
        /// <returns></returns>
        public List<CatDSVHModel> DSCat(List<ArticleDSVHGroupByCat> lsTin)
        {
            List<CatDSVHModel> listCat = new List<CatDSVHModel>();

            if (lsTin != null && lsTin.Count > 0)
            {
                var newCatModel = new CatDSVHModel
                {
                    CatID = lsTin[0].CatID,
                    CatName = lsTin[0].CatName,
                    SoLuong = lsTin.Count,
                    lsArticles = DSArticle(lsTin)
                };
                listCat.Add(newCatModel);
            }
            return listCat;
        }

        /// <summary>
        /// Lấy danh sách tin bài từ lsTin theo catID
        /// </summary>
        /// <param name="lsTin"></param>
        /// <param name="catId"></param>
        /// <returns></returns>
        public List<ArticleDSVHGroupByCat> DSArticle(List<ArticleDSVHGroupByCat> lsTin)
        {
            List<ArticleDSVHGroupByCat> listArticle = new List<ArticleDSVHGroupByCat>();
            if (lsTin != null && lsTin.Count > 0) {
                foreach (var tinbai in lsTin)
                {

                    tinbai.ImageUrl = SetDefaultImge.SetImage(
                                tinbai.ImageUrl,
                                _defImg); ;
                    listArticle.Add(tinbai);
                }
            }
            return listArticle;
        }

    }
}