using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{
    [DataObject]
    public class QTTBMucLucCache : CacheLayer
    {
        private QTTBMucLucBiz _muclucAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBMucLucsCache"
        };

        private QTTBMucLucBiz Api => _muclucAPI ?? (_muclucAPI = new QTTBMucLucBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách mục lục theo UniqueKey và giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="QTTBMucLucModel"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBMucLucModel> Get(out int total, string UniqueKey, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("QTTBMucLucHeaders-", objectKey, UniqueKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var mucLucs = GetCacheItem(rawKey) as List<QTTBMucLucModel>;
            if (mucLucs != null) return mucLucs;
            // Item not found in cache - retrieve it and insert it into the cache
            mucLucs = Api.GetList(out total, UniqueKey, search);
            if (mucLucs == null) return null;
            AddCacheItem(rawKey, mucLucs);
            AddCacheItem(rawKeyTotal, total);
            return mucLucs;
        }

        /// <summary>
        /// Lấy thông tin chi tiết mục lục theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QTTBMucLucModel GetById(long muclucId)
        {
            if (muclucId < 0) return null;

            var rawKey = string.Concat("MucLucByID-", muclucId);

            // See if the item is in the cache
            var mucLuc = GetCacheItem(rawKey) as QTTBMucLucModel;
            if (mucLuc != null) return mucLuc;
            // Item not found in cache - retrieve it and insert it into the cache
            mucLuc = Api.GetById(muclucId);
            AddCacheItem(rawKey, mucLuc);
            return mucLuc;
        }

        /// <summary>
        /// Lưu thông tin mục lục
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QTTBMucLucModel model)
        {
            var muclucId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return muclucId;
        }

        /// <summary>
        /// Xóa mục lục
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QTTBMucLucModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBMucLucModel> GetMenuMucLucByUniqueKey(string uniqueKey)
        {
            var objectKey = EHashMD5.FromObject(uniqueKey);
            const string rawKey = "ListMucLucsByuniqueKey-";
            // See if the item is in the cache
            var AllMucLucs = GetCacheItem(rawKey + objectKey) as List<QTTBMucLucModel>;
            if (AllMucLucs != null) return AllMucLucs;
            // Item not found in cache - retrieve it and insert it into the cache
            AllMucLucs = Api.GetMenuMucLucByUniqueKey(uniqueKey);
            AddCacheItem(rawKey, AllMucLucs);
            return AllMucLucs;
        }

    }
}