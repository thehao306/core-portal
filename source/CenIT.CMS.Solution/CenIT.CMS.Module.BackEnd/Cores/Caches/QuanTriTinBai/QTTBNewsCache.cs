using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{
    [DataObject]
    public class QTTBNewsCache : CacheLayer
    {
        private QTTBNewsBiz _newsAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBNewsCache"
        };

        private QTTBNewsBiz Api => _newsAPI ?? (_newsAPI = new QTTBNewsBiz());

        /// <summary>
        ///  Lấy toàn bộ danh sách tác giả theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="qTTBNewsSearchMdoel"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBNewsModel> Get(out int total, BaseSearchModel search = null, QTTBNewsSearchMdoel qTTBNewsSearchMdoel = null)
        {
            var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(qTTBNewsSearchMdoel);

            var rawKey = string.Concat("ListBaiViets-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListBaiViets = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (ListBaiViets != null) return ListBaiViets;
            // Item not found in cache - retrieve it and insert it into the cache
            ListBaiViets = Api.GetList(out total, search, qTTBNewsSearchMdoel);
            if (ListBaiViets == null) return null;
            AddCacheItem(rawKey, ListBaiViets);
            AddCacheItem(rawKeyTotal, total);
            return ListBaiViets;
        }

        /// <summary>
        /// Lấy thông tin chi tiết bài viets theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QTTBNewsModel GetById(int id)
        {
            if (id < 0) return null;

            var rawKey = string.Concat("NewsByID-", id);

            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as QTTBNewsModel;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetById(id);
            AddCacheItem(rawKey, news);
            return news;
        }

        /// <summary>
        /// Lưu thông tin bai viet
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(QTTBNewsModel model, DataTable dtTags = null)
        {
            var newsID = Api.Save(model, dtTags);
            // Invalidate the cache
            if (newsID > 0)
            {
                InvalidateCache();
            }

            return newsID;
        }

        /// <summary>
        /// Lấy danh sách năm bản tin
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<YearNewsModel> GetYear()
        {
            var rawKey = string.Concat("YearNews");
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<YearNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetYear();
            AddCacheItem(rawKey, news);
            return news;
        }

        /// <summary>
        /// Lấy danh sách bản tin theo năm
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetNews_ByYear(int year)
        {
            var rawKey = string.Concat("NewsByID-", year);
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetNews_ByYear(year);
            AddCacheItem(rawKey, news);
            return news;
        }

        /// <summary>
        /// Cập nhật trạng thái duyệt tin 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="StatusType"></param> (0: chờ duyệt | 1: đã duyệt | 2: không duyệt)
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int UpdateStatus(QTTBNewsModel model, int StatusType)
        {
            var newsID = Api.UpdateStatus(model, StatusType);
            // Invalidate the cache
            if (newsID > 0)
            {
                InvalidateCache();
            }
            return newsID;
        }

        /// <summary>
        /// lấy tin nổi bật
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetHot(string culture)
        {
            /*
            var rawKey = string.Concat("News_GetHot-");
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetHot();
            AddCacheItem(rawKey, news);
            return news;
            */
            return Api.GetHot(culture); // không cache để lấy mới nhất !
        }

        /// <summary>
        /// lấy tin nổi bật
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetTinMoi(string culture)
        {
            /*
            var rawKey = string.Concat("News_GetHot-");
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetHot();
            AddCacheItem(rawKey, news);
            return news;
            */
            return Api.GetTinMoi(culture); // không cache để lấy mới nhất !
        }

        /// <summary>

        /// lấy tin tuyên truyền quảng bá nổi bật
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetHotTinTuyenTruyenQuangBa(string culture)
        {
            /*
            var rawKey = string.Concat("News_GetHot-");
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetHot();
            AddCacheItem(rawKey, news);
            return news;
            */
            return Api.GetHotTuyenTruyenQuangBa(culture); // không cache để lấy mới nhất !
        }

        /// <summary>
		/// <summary>

        /// lấy tin khong bao gồm chuyên mục thông báo
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetNewsWithoutNotificationCat(string ChuyenMucIDs, string culture)
        { 
            return Api.GetNewWithoutNotification(ChuyenMucIDs, culture); 
        }

        /// lấy tin khong bao gồm chuyên mục thông báo
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetTinTucHienThiDangLuoi(string ChuyenMucIDs, string culture, int SoLuong)
        {
            return Api.GetTinTucHienThiDangLuoi(ChuyenMucIDs, culture,SoLuong);
        }
        /// </summary>
        /// <param name="CatID"></param>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBNewsModel> GetByCatID(string CatID, out int total, string culture, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("News_GetByCatID-", culture + "-" + CatID + "-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var lst = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (lst != null) return lst;
            // Item not found in cache - retrieve it and insert it into the cache
            lst = Api.GetByCatID(CatID, out total, search, culture);
            if (lst == null) return null;
            AddCacheItem(rawKey, lst);
            AddCacheItem(rawKeyTotal, total);
            return lst;
        }

        /// <summary>
        /// Update total View
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int UpdateTotalView(QTTBNewsModel model)
        {
            var newsID = Api.UpdateTotalView(model);
            // Invalidate the cache
            if (newsID > 0)
            {
                InvalidateCache();
            }
            return newsID;
        }

        /// <summary>
        /// Danh gia bai viet
        /// </summary>
        /// <param name="model"></param>
        /// <param name="DiemDanhGia"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int DanhGia(int ID, int DiemDanhGia)
        {
            var newsID = Api.DanhGia(ID, DiemDanhGia);
            // Invalidate the cache
            if (newsID > 0)
            {
                InvalidateCache();
            }
            return newsID;
        }

        /// <summary>
        /// tim kiem tin bai [frontEnd]
        /// </summary>
        /// <param name="SearchData"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<ArticleGroupByCat> SearchArticle(string SearchData, string CatId)
        {
            var objectKey = EHashMD5.FromObject(SearchData) + EHashMD5.FromObject(CatId);
            var rawKey = string.Concat("SearchArticleBySearchData-", objectKey);
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<ArticleGroupByCat>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.SearchArticle(SearchData, CatId);
            AddCacheItem(rawKey, news);
            return news;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="TagID"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBNewsModel> SearchArticleByTag(out int total, SearchArticleModel searchArticleModel, BaseSearchModel search = null, string culture = "vi-vn")
        {
            var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(searchArticleModel.tg) + EHashMD5.FromObject(culture);

            var rawKey = string.Concat("SearchArticleBySearchDataByCat-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListBaiViets = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (ListBaiViets != null) return ListBaiViets;
            // Item not found in cache - retrieve it and insert it into the cache
            ListBaiViets = Api.SearchArticleByTagGetList(out total, searchArticleModel, search, culture);
            if (ListBaiViets == null) return null;
            AddCacheItem(rawKey, ListBaiViets);
            AddCacheItem(rawKeyTotal, total);
            var baiVietCoTieuDeKhongDau = new List<QTTBNewsModel>();
            foreach (var baiviet in ListBaiViets)
            {
                var tinBai = new QTTBNewsModel();
                tinBai = baiviet;
                tinBai.HeadlineKhongDau = EString.ConvertToUnSign(baiviet.Headline.Replace(" ", "-"));
                baiVietCoTieuDeKhongDau.Add(tinBai);
            }
            return baiVietCoTieuDeKhongDau;
        }

        /// <summary>
        /// Xoa tin bai
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QTTBNewsModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục
        /// </summary>
        /// <returns></returns>
        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục (tương thích đa ngôn ngữ cho các controls)
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetNewsByCacheNews(string CatID, int DisplayNumber)
        {
            var culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            return GetNewsByCacheNews(CatID, DisplayNumber, culture);
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetNewsByCacheNews(string CatID)
        {
            var culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            return GetNewsByCacheNews(CatID, 1, culture);
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetNewsByCacheNews()
        {
            var culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            return GetNewsByCacheNews("", 1, culture);
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public ArticleModel GetViewById(int id, string culture = "")
        {
            if (id < 0) return null;
            if (string.IsNullOrEmpty(culture))
            {
                culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }

            var rawKey = string.Concat("NewsByIDInTrangChu-", id, "-", culture);

            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as ArticleModel;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetViewById(id, culture);
            AddCacheItem(rawKey, news);
            return news;
        }

        //[DataObjectMethod(DataObjectMethodType.Select, false)]
        //public List<QTTBTinBaiMoiByCatModel> GetAllChuyenMucForCache()
        //{
        //    var rawKey = string.Concat("GetAllChuyenMucForCache-frontend");
        //    // lấy dữ liệu từ BL
        //    var news = GetCacheItem(rawKey) as List<QTTBTinBaiMoiByCatModel>;
        //    if (news == null || news.Count == 0)
        //    {
        //        news = Api.GetCacheNews();
        //        AddCacheItem(rawKey, news);
        //    }
        //    return news == null ? new List<QTTBTinBaiMoiByCatModel>() : news;
        //}

        /// <summary>
        /// Lấy ds chuyên mục con theo id chuyên mục cha
        /// </summary>
        /// <param name="CatID"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBChuyenMucModel> GetRecurByParentID(string CatID)
        {
            var rawKey = string.Concat("GetRecurByParentID-", CatID);
            var lst = GetCacheItem(rawKey) as List<QTTBChuyenMucModel>;
            if (lst != null) return lst;
            lst = Api.GetRecurByParentID(CatID);
            AddCacheItem(rawKey, lst);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetNewsByCacheNews(string CatID = "", int DisplayNumber = 1, string culture = "")
        {
            if (string.IsNullOrEmpty(culture))
            {
                culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }
            var rawKey = string.Concat("CacheDataNews_FrontEnd_", culture);
            // lấy dữ liệu từ BL
            var news = GetCacheItem(rawKey) as List<QTTBTinBaiMoiByCatModel>;
            if (news == null || news.Count == 0)
            {
                news = Api.GetCacheNews(culture);
                AddCacheItem(rawKey, news);
            }
            var listCat = GetRecurByParentID(CatID);

            var listNewsOutput = new List<QTTBTinBaiMoiByCatModel>();

            listNewsOutput = news.Where(n => (string.IsNullOrEmpty(n.LanguageKey) || n.LanguageKey.Equals(culture, System.StringComparison.OrdinalIgnoreCase)) && listCat.Any(c => n.CatID.Contains(c.CatID))).Take(DisplayNumber).ToList();

            return listNewsOutput == null ? new List<QTTBTinBaiMoiByCatModel>() : listNewsOutput;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetThongBaoNews(string CatID, int DisplayNumber)
        {
            var culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            return GetThongBaoNews(CatID, DisplayNumber, culture);
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetThongBaoNews(string CatID = "", int DisplayNumber = 1, string culture = "")
        {
            if (string.IsNullOrEmpty(culture))
            {
                culture = CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }
            var rawKey = string.Concat("CacheDataThongBaoNews_FrontEnd_", culture);
            // lấy dữ liệu từ BL
            var news = GetCacheItem(rawKey) as List<QTTBTinBaiMoiByCatModel>;
            if (news == null || news.Count == 0)
            {
                news = Api.GetThongBaoNews(culture);
                AddCacheItem(rawKey, news);
            }
            var listCat = GetRecurByParentID(CatID);

            var listNewsOutput = new List<QTTBTinBaiMoiByCatModel>();
            
            listNewsOutput = news.Where(n => listCat.Any(c => n.CatID.Contains(c.CatID))).Take(DisplayNumber).ToList();

            return listNewsOutput == null ? new List<QTTBTinBaiMoiByCatModel>() : listNewsOutput;
        }
        /// <summary>
        /// Lấy ds tin bài theo code chuyên mục 
        /// </summary>
        /// <param name="CatCode"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBTinBaiMoiByCatModel> GetNewsByCatCode(string CatCode = "", int DisplayNumber = 1)
        {
            var rawKey = string.Concat("GetNewsByCatCode-", CatCode);
            // lấy dữ liệu từ cache
            var lst = GetCacheItem(rawKey) as List<QTTBTinBaiMoiByCatModel>;
            if (lst == null || lst.Count == 0)
            {
                // lấy dữ liệu từ db
                lst = Api.GetNewsByCatCode(CatCode);
                AddCacheItem(rawKey, lst);
            }
            return (lst == null ? new List<QTTBTinBaiMoiByCatModel>() : lst.Take(DisplayNumber).ToList());
        }

        /// <summary>
        /// Lấy ds tin bài thoong baos
        /// </summary>
        /// <param name="CatCode"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetThongBao(int pageSize, string culture = "vi-vn")
        {
            var rawKey = string.Concat("GetNewsThongBao-", culture);
            // lấy dữ liệu từ cache
            var lst = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (lst == null || lst.Count == 0)
            {
                // lấy dữ liệu từ db
                lst = Api.GetThongBao(pageSize, culture);
                AddCacheItem(rawKey, lst);
            }
            return lst ?? new List<QTTBNewsModel>();
        }


        /// <summary>
        /// Lấy ds tin bài theo lượt xem
        /// </summary>
        /// <param name="CatCode"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetTinXemNhieu(string culture, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("GetNewsByTotalView-", objectKey, culture);
            // lấy dữ liệu từ cache
            var lst = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (lst == null || lst.Count == 0)
            {
                // lấy dữ liệu từ db
                lst = Api.GetTinXemNhieu(culture, search);
                AddCacheItem(rawKey, lst);
            }
            return lst ?? new List<QTTBNewsModel>();
        }

		/// <summary>
        /// lấy tin lien quan
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetRelatedNews(int newsId, string newsType, int limit = 10, string culture = "vi-VN")
        {
            /*
            var rawKey = string.Concat("News_GetHot-");
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetHot();
            AddCacheItem(rawKey, news);
            return news;
            */
            return Api.GetRelatedNews(newsId, newsType, limit = 10, culture); 
        }
    }
}