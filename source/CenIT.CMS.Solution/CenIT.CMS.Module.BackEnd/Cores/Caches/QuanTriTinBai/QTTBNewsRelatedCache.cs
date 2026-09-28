using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{

    [DataObject]
    public class QTTBNewsRelatedCache : CacheLayer
    {
        private QTTBNewsRelatedBiz _newsRelatedCache;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBNewsLogCache"
        };

        private QTTBNewsRelatedBiz Api => _newsRelatedCache ?? (_newsRelatedCache = new QTTBNewsRelatedBiz());

        /// <summary>
        /// Lấy danh sách tin bài đã được chọn 
        /// </summary>
        /// <param name="total"></param>
        /// <param name="qTTBNewsRelatedSearchModel"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBNewsModel> Get(out int total, QTTBNewsRelatedSearchModel qTTBNewsRelatedSearchModel, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(qTTBNewsRelatedSearchModel.NewsID) + EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListNewsRlts-DaChon-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListNewsRlts = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (ListNewsRlts != null) return ListNewsRlts;
            // Item not found in cache - retrieve it and insert it into the cache
            ListNewsRlts = Api.GetList(out total, qTTBNewsRelatedSearchModel, search);
            AddCacheItem(rawKey, ListNewsRlts);
            AddCacheItem(rawKeyTotal, total);
            return ListNewsRlts;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QTTBNewsRelatedModel model)
        {
            var result = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return result;
        }

        /// <summary>
        /// Lấy danh sách tin bài chưa được chọn 
        /// </summary>
        /// <param name="total"></param>
        /// <param name="qTTBNewsRelatedSearchModel"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBNewsModel> GetListTinLienQuan(out int total, QTTBNewsRelatedSearchModel qTTBNewsRelatedSearchModel, BaseSearchModel search = null)
        {
            var objectKey = 
                EHashMD5.FromObject(qTTBNewsRelatedSearchModel.NewsID) +
                EHashMD5.FromObject(qTTBNewsRelatedSearchModel.CatID) +
                EHashMD5.FromObject(qTTBNewsRelatedSearchModel.TieuDe) +
                EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListNewsRlts-ChuaChon-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListNewsRlts = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (ListNewsRlts != null) return ListNewsRlts;
            // Item not found in cache - retrieve it and insert it into the cache
            ListNewsRlts = Api.GetListTinLienQuan(out total, qTTBNewsRelatedSearchModel, search);
            AddCacheItem(rawKey, ListNewsRlts);
            AddCacheItem(rawKeyTotal, total);
            return ListNewsRlts;
        }

        /// <summary>
        /// DS 10 tin cùng chuyên mục (5 tin mới nhật + 5 tin cũ nhất)
        /// </summary>
        /// <param name="NewsID"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> DS10TinCungChuyenMuc(int NewsID)
        {
            var objectKey = EHashMD5.FromObject(NewsID);
            var rawKey = string.Concat("DS10TinCungChuyenMuc-", objectKey);
            var ListNewsRlts = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (ListNewsRlts != null) return ListNewsRlts;
            // Item not found in cache - retrieve it and insert it into the cache
            ListNewsRlts = Api.DS10TinCungChuyenMuc(NewsID);
            return ListNewsRlts;
        }
    }
}