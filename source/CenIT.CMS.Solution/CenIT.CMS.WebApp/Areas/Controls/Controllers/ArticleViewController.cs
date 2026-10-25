using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Models;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class ArticleViewController : AppController
    {
        private readonly QTTBNewsCache _newsCache;
        private readonly QTTBChuyenMucCache _categoryCache;

        public ArticleViewController()
        {
            _newsCache = new QTTBNewsCache();
            _categoryCache = new QTTBChuyenMucCache();
        }

        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            string culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            string slug = RouteData.Values["slug"]?.ToString() ?? RouteData.Values["article"]?.ToString() ?? Request.QueryString["slug"];
            string cate = RouteData.Values["cate"]?.ToString() ?? Request.QueryString["cate"];
            string q = Request.QueryString["q"] ?? Request.QueryString["keyword"];

            var model = new ArticleViewModel();

            // 1. Chế độ tìm kiếm (Search Mode)
            if (!string.IsNullOrWhiteSpace(q))
            {
                model.Mode = "Search";
                model.Keyword = q;
                int total;
                var searchObj = new BaseSearchModel { StartIndex = 0, PageSize = 10 };
                var searchParam = new SearchArticleModel { q = q };
                model.ListArticles = _newsCache.SearchArticleByTag(out total, searchParam, searchObj, culture) ?? new List<QTTBNewsModel>();
                model.TotalItems = total;
                return PartialView("~/Areas/Controls/Views/ArticleView/Index.cshtml", model);
            }

            // 2. Chế độ chi tiết bài viết (Detail Mode)
            int articleId;
            if (!string.IsNullOrWhiteSpace(slug) && (int.TryParse(slug, out articleId) || int.TryParse(RouteData.Values["id"]?.ToString(), out articleId)))
            {
                var article = _newsCache.GetById(articleId);
                if (article != null)
                {
                    model.Mode = "Detail";
                    model.Article = article;
                    model.RelatedNews = _newsCache.GetRelatedNews(articleId, article.CatID.ToString(), 6, culture) ?? new List<QTTBNewsModel>();
                    return PartialView("~/Areas/Controls/Views/ArticleView/Index.cshtml", model);
                }
            }

            // 3. Chế độ xem theo chuyên mục (Category Mode)
            if (!string.IsNullOrWhiteSpace(cate))
            {
                int total;
                var searchObj = new BaseSearchModel { StartIndex = 0, PageSize = 10 };
                model.Mode = "Category";
                model.ListArticles = _newsCache.GetByCatID(cate, out total, culture, searchObj) ?? new List<QTTBNewsModel>();
                model.TotalItems = total;
                model.Category = _categoryCache.GetById(cate);
                return PartialView("~/Areas/Controls/Views/ArticleView/Index.cshtml", model);
            }

            // 4. Mặc định: Hiển thị danh sách tin mới nhất
            model.Mode = "Category";
            model.ListArticles = _newsCache.GetTinMoi(culture) ?? new List<QTTBNewsModel>();
            return PartialView("~/Areas/Controls/Views/ArticleView/Index.cshtml", model);
        }
    }
}
