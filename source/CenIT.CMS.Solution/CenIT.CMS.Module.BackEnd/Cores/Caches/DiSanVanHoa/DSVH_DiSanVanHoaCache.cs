using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class DSVH_DiSanVanHoaCache : CacheLayer
    {
        private DSVH_DiSanVanHoaBiz _newsAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "DSVH_DiSanVanHoaCache"
        };

        private DSVH_DiSanVanHoaBiz Api => _newsAPI ?? (_newsAPI = new DSVH_DiSanVanHoaBiz());

        /// <summary>
        ///  Lấy toàn bộ danh sách tác giả theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="DSVH_DiSanVanHoaSearchMdoel"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_DiSanVanHoaModel> Get(out int total, BaseSearchModel search = null, DSVH_DiSanVanHoaSearchModel DSVH_DiSanVanHoaSearchMdoel = null)
        {
            var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(DSVH_DiSanVanHoaSearchMdoel);

            var rawKey = string.Concat("ListDSVHs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListBaiViets = GetCacheItem(rawKey) as List<DSVH_DiSanVanHoaModel>;
            if (ListBaiViets != null) return ListBaiViets;
            // Item not found in cache - retrieve it and insert it into the cache
            ListBaiViets = Api.GetList(out total, search, DSVH_DiSanVanHoaSearchMdoel);
            if (ListBaiViets == null) return null;
            AddCacheItem(rawKey, ListBaiViets);
            AddCacheItem(rawKeyTotal, total);
            return ListBaiViets;
        }

        /// <summary>
        ///  Lấy toàn bộ danh sách tác giả theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="DSVH_DiSanVanHoaSearchMdoel"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<ArticleDSVHGroupByCat> GetTraCuu(DSVH_TraCuuModel DSVH_TraCuuModel = null, string culture = "")
        {
            var objectKey = EHashMD5.FromObject(DSVH_TraCuuModel);

            var rawKey = string.Concat("ListDSVHTraCuu-", objectKey, culture);
            // See if the item is in the cache
            var ListBaiViets = GetCacheItem(rawKey) as List<ArticleDSVHGroupByCat>;
            if (ListBaiViets != null) return ListBaiViets;
            // Item not found in cache - retrieve it and insert it into the cache
            ListBaiViets = Api.GetListTC(DSVH_TraCuuModel, culture);
            if (ListBaiViets == null) return null;
            AddCacheItem(rawKey, ListBaiViets);
            return ListBaiViets;
        }

        /// <summary>
        /// Lấy thông tin chi tiết bài viets theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public DSVH_DiSanVanHoaModel GetById(int id)
        {
            if (id < 0) return null;

            var rawKey = string.Concat("NewsByID-", id);

            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as DSVH_DiSanVanHoaModel;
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
        public int Save(DSVH_DiSanVanHoaModel model, DataTable dtTags = null)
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
        public List<DSVH_DiSanVanHoaModel> GetNews_ByYear(int year)
        {
            var rawKey = string.Concat("NewsByID-", year);
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<DSVH_DiSanVanHoaModel>;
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
        public int UpdateStatus(DSVH_DiSanVanHoaModel model, int StatusType)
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
        public List<DSVH_DiSanVanHoaModel> GetHot()
        {
            /*
            var rawKey = string.Concat("News_GetHot-");
            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<DSVH_DiSanVanHoaModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetHot();
            AddCacheItem(rawKey, news);
            return news;
            */
            return Api.GetHot(); // không cache để lấy mới nhất !
        }

        /// <summary>
        /// lấy danh sách tin theo chuyên mục
        /// </summary>
        /// <param name="CatID"></param>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_DiSanVanHoaModel> GetByCatID(string CatID, out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("News_GetByCatID-", CatID + "-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var lst = GetCacheItem(rawKey) as List<DSVH_DiSanVanHoaModel>;
            if (lst != null) return lst;
            // Item not found in cache - retrieve it and insert it into the cache
            lst = Api.GetByCatID(CatID, out total, search);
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
        public int UpdateTotalView(DSVH_DiSanVanHoaModel model)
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
        public List<DSVH_DiSanVanHoaModel> SearchArticleByTag(out int total, SearchArticleModel searchArticleModel, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(searchArticleModel.tg);

            var rawKey = string.Concat("SearchArticleBySearchDataByCat-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListBaiViets = GetCacheItem(rawKey) as List<DSVH_DiSanVanHoaModel>;
            if (ListBaiViets != null) return ListBaiViets;
            // Item not found in cache - retrieve it and insert it into the cache
            ListBaiViets = Api.SearchArticleByTagGetList(out total, searchArticleModel, search);
            if (ListBaiViets == null) return null;
            AddCacheItem(rawKey, ListBaiViets);
            AddCacheItem(rawKeyTotal, total);
            var baiVietCoTieuDeKhongDau = new List<DSVH_DiSanVanHoaModel>();
            foreach (var baiviet in ListBaiViets)
            {
                var tinBai = new DSVH_DiSanVanHoaModel();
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
        public bool Delete(DSVH_DiSanVanHoaModel model)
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
        //[DataObjectMethod(DataObjectMethodType.Select, false)]
        //public List<QTTBTinBaiMoiByCatModel> GetNewsByCacheNews(string CatID = "", int DisplayNumber = 1)
        //{
        //    var rawKey = string.Concat("CacheDataNews_FrontEnd");
        //    // lấy dữ liệu từ BL
        //    var news = GetCacheItem(rawKey) as List<QTTBTinBaiMoiByCatModel>;
        //    if (news == null || news.Count == 0)
        //    {
        //        news = Api.GetCacheNews();
        //        AddCacheItem(rawKey, news);
        //    }

        //    // Lấy các bài viết theo CatID và DisplayNumber
        //    if (!string.IsNullOrEmpty(CatID))
        //    {
        //        news = news.Where(p => p.CatID == CatID).Take(DisplayNumber).ToList();
        //    }


        //    return news == null ? new List<QTTBTinBaiMoiByCatModel>() : news;
        //}

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public ArticleModel GetViewById(int id)
        {
            if (id < 0) return null;

            var rawKey = string.Concat("NewsByIDInTrangChu-", id);

            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as ArticleModel;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetViewById(id);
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

        /// <summary>
        /// Lấy ds chuyên mục con theo id chuyên mục cha
        /// </summary>
        /// <param name="CatID"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<DSVH_DiSanVanHoaByCapDiTichModel> GetRecurByCapDiTichID(int CapDiTichID, int DiaBan_ID, int LoaiDiSanVH_ID, string culture)
        {
            var rawKey = string.Concat("GetRecurByCapDiTichID-", CapDiTichID, DiaBan_ID, LoaiDiSanVH_ID, culture);
            var lst = GetCacheItem(rawKey) as List<DSVH_DiSanVanHoaByCapDiTichModel>;
            if (lst != null) return lst;
            lst = Api.GetRecurByCapDiTichID(CapDiTichID, DiaBan_ID, LoaiDiSanVH_ID, culture);
            AddCacheItem(rawKey, lst);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<DSVH_DiSanVanHoaByCapDiTichModel> GetNewsByCapDiTich(int CapDiTichID, int DiaBan_ID, int LoaiDiSanVH_ID, string culture, int DisplayNumber = 1)
        {
            var rawKey = string.Concat("CacheDataDSVH_FrontEnd");
            // lấy dữ liệu từ BL
            var listDiSanVanHoa = GetRecurByCapDiTichID(CapDiTichID, DiaBan_ID, LoaiDiSanVH_ID, culture);
            var listNewsOutput = new List<DSVH_DiSanVanHoaByCapDiTichModel>();

            listNewsOutput = listDiSanVanHoa.Take(DisplayNumber).ToList();

            return listNewsOutput == null ? new List<DSVH_DiSanVanHoaByCapDiTichModel>() : listNewsOutput;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public ArticleModel GetViewArticleById(int id, string culture = "vi-VN")
        {
            if (id < 0) return null;

            var rawKey = string.Concat("NewsByIDInChiTiet-", id, culture);

            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as ArticleModel;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetViewArticleById(id, culture);
            AddCacheItem(rawKey, news);
            return news;
        }

    }
}