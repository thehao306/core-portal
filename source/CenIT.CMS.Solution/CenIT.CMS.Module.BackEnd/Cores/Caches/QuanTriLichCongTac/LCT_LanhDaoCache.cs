using CenIT.CMS.Module.BackEnd.Cores.Biz;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches
{
    public class LCT_LanhDaoCache : CacheLayer
    {
        private LCT_LanhDaoBiz _Api;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "LCT_LanhDaoCache", "CENIT.APP.Cache"
        };

        private LCT_LanhDaoBiz Api => _Api ?? (_Api = new LCT_LanhDaoBiz());

        /// <summary>
        /// 
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_LanhDao> GetSearch(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("LCT_LanhDao_GetSearch-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<LCT_LanhDao>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetSearch(out total, search);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            AddCacheItem(rawKeyTotal, total);
            return data;
        }

        /// <summary>
        /// Lấy thông tin chi tiết theo id
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public LCT_LanhDao GetById(int id)
        {
            if (id < 0) return null;
            var rawKey = string.Concat("LCT_LanhDao_GetById-", id);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as LCT_LanhDao;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(id);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lấy tất cả chi tiết thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_LanhDao> GetList(bool HienThi = true)
        {
            var rawKey = string.Concat("LCT_LanhDao_GetList-", HienThi);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<LCT_LanhDao>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetList(HienThi);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lưu thông tin thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(LCT_LanhDao model)
        {
            var data = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return data;
        }

        /// <summary>
        /// Xóa thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(LCT_LanhDao model)
        {
            var data = Api.Delete(model);
            // Invalidate the cache
            InvalidateCache();
            return data;
        }
    }
}