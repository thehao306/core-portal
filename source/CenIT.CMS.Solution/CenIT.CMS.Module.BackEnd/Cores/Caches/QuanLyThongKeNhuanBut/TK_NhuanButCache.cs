
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongKeNhuanBut;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongKeNhuanBut;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyThongKeNhuanBut
{
    public class TK_NhuanButCache : CacheLayer
    {
        private TK_NhuanButBiz _nhuanButApi;
        private TK_NhuanButBiz Api => _nhuanButApi ?? (_nhuanButApi = new TK_NhuanButBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "TKNhuanButCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]

        public List<TK_NhuanButModel> Get(out int total, TK_NhuanButSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListTKNhuanBut-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<TK_NhuanButModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }

    }
}