using System;
using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.WebApp.Models;
using System.Configuration;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class SearchArticleController : AppController
    {
        private readonly QTTBNewsCache _newsCache;
        private readonly QTTBQuanLyTagCache _tagCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png  
        public SearchArticleController()
        {
            PageKey = "tim-kiem";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("74EED2D7-5437-4E0A-B6EB-F142A83F02DC"),
                Guid.Parse("94140AFA-76FD-4E2E-9C47-B0B966D87B83")
            };

            _newsCache = new QTTBNewsCache();
            _tagCache = new QTTBQuanLyTagCache();
            _sysConfigCache = new SysConfigCache();
        }

        // GET: SearchArticle
        // tim-kiem?id=0&tg={tag_id}&q={noi_dung_tim_kiem}&m={cat_id}
        [ValidateInput(false)]
        public ActionResult Index(int id = 0, string tg = "", string q = "", string m = "")
        {
            // Giải mã HTML entities nếu có (ví dụ &#224; -> à) để truy vấn CSDL chính xác
            q = System.Web.HttpUtility.HtmlDecode(q ?? "").Trim();
            // Lọc an toàn chống XSS & script injection
            if (!string.IsNullOrEmpty(q))
            {
                q = System.Text.RegularExpressions.Regex.Replace(q, @"[<>""']", "").Trim();
            }
            m = (m ?? "").Trim();
            tg = (tg ?? "").Trim();

            var search = new SearchArticleModel
            {
                id = id, // ID
                tg = tg, // Tag
                q = q, // question
                m = m // CatID
            };

            // Hỗ trợ từ khóa từ 2 ký tự trở lên theo yêu cầu
            if (string.IsNullOrEmpty(q) || q.Length < 2)
            {
                ViewBag.Title = string.IsNullOrEmpty(q) ? "Tìm kiếm tin bài" : $"Tìm kiếm - {q}";
                ViewBag.SearchNotice = string.IsNullOrEmpty(q) 
                    ? "Vui lòng nhập từ khóa để tìm kiếm bài viết." 
                    : "Bạn cần nhập từ khóa tìm kiếm có số ký tự tối thiểu là 2.";
                search.lsCats = new List<CatModel>();
                return View(search);
            }

            // ds tin bài theo từ khóa tìm kiếm
            var listTin = _newsCache.SearchArticle(search.q, search.m) ?? new List<ArticleGroupByCat>();
            // ds chuyên mục
            search.lsCats = DSCat(listTin, m);
            ViewBag.Title = $"Tìm kiếm - {q}";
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
            return View(search);
        }

        /// <summary>
        /// Lấy ds chuyên mục
        /// </summary>
        /// <param name="lsTin"></param>
        /// <param name="catId"></param>
        /// <returns></returns>
        public List<CatModel> DSCat(List<ArticleGroupByCat> lsTin, string catId)
        {
            List<string> list = new List<string>();
            List<CatModel> listCat = new List<CatModel>();
            if (lsTin == null) return listCat;
            catId = catId ?? "";

            // Khi tìm kiếm theo chuyên mục 
            if (catId.Length > 0)
            {
                foreach (var cat in lsTin)
                {
                    if (cat.CatID == catId)
                    {
                        var newCatModel = new CatModel
                        {
                            CatID = cat.CatID,
                            CatName = cat.CatName,
                            SoLuong = cat.SoLuong,
                            lsArticles = DSArticle(lsTin, cat.CatID, Convert.ToBoolean(catId.Length))
                        };
                        listCat.Add(newCatModel);
                        // lấy bảng ghi đầu tiên rồi thoát
                        break;
                    }
                }
            }
            // Khi tìm kiếm ko có tên chuyên mục
            else
            {
                foreach (var cat in lsTin)
                {
                    /*
                        nếu chuỗi list không chưa CatId đó thì
                            add newCatModel vào listCat 
                            add CatId vào list
                     */
                    if (list.Contains(cat.CatID) == false)
                    {
                        var newCatModel = new CatModel
                        {
                            CatID = cat.CatID,
                            CatName = cat.CatName,
                            SoLuong = cat.SoLuong,
                            lsArticles = DSArticle(lsTin, cat.CatID, Convert.ToBoolean(catId.Length))
                        };
                        listCat.Add(newCatModel);
                        list.Add(cat.CatID);
                    }
                }
            }
            return listCat;
        }

        /// <summary>
        /// Lấy danh sách tin bài từ lsTin theo catID
        /// </summary>
        /// <param name="lsTin"></param>
        /// <param name="catId"></param>
        /// <returns></returns>
        public List<ArticleGroupByCat> DSArticle(List<ArticleGroupByCat> lsTin, string catId, bool searchHasCatId)
        {
            List<ArticleGroupByCat> listArticle = new List<ArticleGroupByCat>();
            if (searchHasCatId)
            {
                return lsTin;
            }
            else
            {
                foreach (var tinbai in lsTin)
                {
                    if (tinbai.CatID == catId)
                    {
                        listArticle.Add(tinbai);
                    }
                }
                return listArticle;
            }
        }

        #region tim kiem theo tag ID
        public ActionResult SearchArticelByTag(int id)
        {
            var tagModel = _tagCache.GetById(id);
            if (tagModel == null)
            {
                return RedirectToAction("NotFound", "Error");
            }
            ViewBag.Title = tagModel.TagsName;
            ViewBag.TagID = tagModel.Tags_ID;
            var searchArticelModel = new SearchArticleModel
            {
                tg = id.ToString(),
            };
            return View(searchArticelModel);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult GetSearchArticleByTag(SearchArticleModel searchArticleModel)
        {
            var culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var lstData = _newsCache.SearchArticleByTag(out total, searchArticleModel, dataSearch, culture);
            // xử lý render model thành dạng HTML
            List<TagNewsModel> lstNews = new List<TagNewsModel>();
            foreach (var news in lstData)
            {
                news.ImageUrl = SetDefaultImge.SetImage(
                  news.ImageUrl,
                  _defImg);
                string htmlNews = RenderViewToString(ControllerContext, "_ArticleTemplate", news);
               
                lstNews.Add(new TagNewsModel(htmlNews));
            }
            var data = lstNews;
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }
        #endregion
    }
}