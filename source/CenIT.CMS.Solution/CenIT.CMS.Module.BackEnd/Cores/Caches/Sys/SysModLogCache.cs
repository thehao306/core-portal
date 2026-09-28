using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Sys
{
    [DataObject]
    public class SysModLogCache : CacheLayer
    {
        private SysModLogBiz _logAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "SysModLogsCache"
        };

        private SysModLogBiz Api => _logAPI ?? (_logAPI = new SysModLogBiz());

        /// <summary>
        /// Lấy toàn bộ log theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="logModel"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysModLogModel> Get(out int total, BaseSearchModel search = null, SysModLogModel logModel = null)
        {
            var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(logModel);

            var rawKey = string.Concat("SysModLogs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var lstMods = GetCacheItem(rawKey) as List<SysModLogModel>;
            if (lstMods != null) return lstMods;
            // Item not found in cache - retrieve it and insert it into the cache
            lstMods = Api.GetList(out total, search, logModel); // tạm thời không dùng cache
            if (lstMods == null) return null;
            //AddCacheItem(rawKey, lstMods);
            //AddCacheItem(rawKeyTotal, total);
            return lstMods;
        }
    }
}