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
    public class QTTBNewsLogCache: CacheLayer
    {
        private QTTBNewsLogBiz _newsLogAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBNewsLogCache"
        };

        private QTTBNewsLogBiz Api => _newsLogAPI ?? (_newsLogAPI = new QTTBNewsLogBiz());

        public int? Save(QTTBNewsLogModel model)
        {
            var logId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return logId;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBNewsLogModel> Get(out int total, int newsId, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(newsId) + EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListLogBaiViet-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var ListLogBaiViet = GetCacheItem(rawKey) as List<QTTBNewsLogModel>;
            if (ListLogBaiViet != null) return ListLogBaiViet;
            // Item not found in cache - retrieve it and insert it into the cache
            ListLogBaiViet = Api.GetList(out total, newsId, search);
            AddCacheItem(rawKey, ListLogBaiViet);
            AddCacheItem(rawKeyTotal, total);
            return ListLogBaiViet;
        }
    }
}