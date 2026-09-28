using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{
    public class QTTBChuyenMucCache : CacheLayer
    {
        private QTTBChuyenMucBiz _chuyenmucAPI;

        protected override string[] MasterCacheKeyArray => new[] { "QTTBChuyenMucsCache", "CENIT.APP.Cache" };

        private QTTBChuyenMucBiz Api => _chuyenmucAPI ?? (_chuyenmucAPI = new QTTBChuyenMucBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách chuyên mục theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBChuyenMucModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListChuyenMucs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var cats = GetCacheItem(rawKey) as List<QTTBChuyenMucModel>;
            if (cats != null) return cats;
            // Item not found in cache - retrieve it and insert it into the cache
            cats = Api.GetList(out total, search);
            if (cats == null) return null;
            AddCacheItem(rawKey, cats);
            AddCacheItem(rawKeyTotal, total);
            return cats;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách chuyên mục theo giá trị lọc
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBChuyenMucModel> GetListCat()
        {
            var rawKey = "ListCat";
            // See if the item is in the cache
            var cats = GetCacheItem(rawKey) as List<QTTBChuyenMucModel>;
            if (cats != null) return cats;
            // Item not found in cache - retrieve it and insert it into the cache
            cats = Api.GetListCat();
            if (cats == null) return null;
            AddCacheItem(rawKey, cats);
            return cats;
        }

        /// <summary>
        /// Lấy thông tin chi tiết chuyên mục theo id
        /// </summary>
        /// <param name="catID"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QTTBChuyenMucModel GetById(string catID)
        {
            var rawKey = string.Concat("CatByID-", catID);

            // See if the item is in the cache
            var cat = GetCacheItem(rawKey) as QTTBChuyenMucModel;
            if (cat != null) return cat;
            // Item not found in cache - retrieve it and insert it into the cache
            cat = Api.GetById(catID);
            AddCacheItem(rawKey, cat);

            return cat;
        }

        /// <summary>
        /// Lưu thông tin chuyên mục
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QTTBChuyenMucModel model)
        {
            var catId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return catId;
        }

        /// <summary>
        /// Xóa Chuyên mục
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QTTBChuyenMucModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lay tat ca chuyen muc
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBChuyenMucModel> GetAll()
        {
            const string rawKey = "AllChuyenMucs-ForDropDonwList";
            // See if the item is in the cache
            var allChuyenMucs = GetCacheItem(rawKey) as List<QTTBChuyenMucModel>;
            if (allChuyenMucs != null) return allChuyenMucs;
            // Item not found in cache - retrieve it and insert it into the cache
            allChuyenMucs = Api.GetAll();
            AddCacheItem(rawKey, allChuyenMucs);
            return allChuyenMucs;
        }

        /// <summary>
        /// Lay tat ca chuyen muc Public Rss
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBChuyenMucModel> GetAllPublicRss(string culture)
        {
            AppProcessor.Logger.Message("Go to cache");
            var rawKey = string.Concat("AllChuyenMucs-", culture);
            // See if the item is in the cache
            var allChuyenMucs = GetCacheItem(rawKey) as List<QTTBChuyenMucModel>;
            if (allChuyenMucs != null) return allChuyenMucs;
            // Item not found in cache - retrieve it and insert it into the cache
            allChuyenMucs = Api.GetAllPublicRss(culture);
            AddCacheItem(rawKey, allChuyenMucs);
            return allChuyenMucs;
        }

        /// <summary>
        /// Lấy ds chuyên mục đa cấp theo CatID
        /// </summary>
        /// <param name="CatID"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBChuyenMucModel> GetRecurByID(string CatID)
        {
            var rawKey = string.Concat("CatGetRecurByID-", CatID);
            var lst = GetCacheItem(rawKey) as List<QTTBChuyenMucModel>;
            if (lst != null) return lst;
            lst = Api.GetRecurByID(CatID);
            AddCacheItem(rawKey, lst);
            return lst;
        }

    }
}