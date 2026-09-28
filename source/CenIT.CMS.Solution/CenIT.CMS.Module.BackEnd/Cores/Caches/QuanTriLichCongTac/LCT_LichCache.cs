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
    public class LCT_LichCache : CacheLayer
    {
        private LCT_LichBiz _Api;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "LCT_LichCache", "CENIT.APP.Cache"
        };

        private LCT_LichBiz Api => _Api ?? (_Api = new LCT_LichBiz());

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_Lich> GetSearch(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("LCT_Lich_GetSearch-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<LCT_Lich>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetSearch(out total, search);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            AddCacheItem(rawKeyTotal, total);
            return data;
        }

        /// <summary>
        /// Lấy chi tiết lịch theo id
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public LCT_Lich GetById(int id)
        {
            if (id < 0) return null;
            var rawKey = string.Concat("LCT_Lich_GetById-", id);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as LCT_Lich;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(id);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lấy chi tiết lịch theo tuần
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public LCT_Lich GetByTuan(int Tuan, int Nam, bool? ChinhThuc = true)
        {
            if (Tuan < 0) return null;
            var rawKey = string.Concat("LCT_Lich_GetByTuan-", Tuan, "-Nam-" + Nam, "" + ChinhThuc.GetValueOrDefault());
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as LCT_Lich;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetByTuan(Tuan, Nam, ChinhThuc);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lấy danh sách lịch theo năm
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_Lich> GetList(int Nam, bool ChinhThuc = true)
        {
            var rawKey = string.Concat("LCT_Lich_GetList-", Nam, "-", ChinhThuc);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<LCT_Lich>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetList(Nam, ChinhThuc);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lưu lịch
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(LCT_Lich model)
        {
            var data = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return data;
        }

        /// <summary>
        /// Xóa lịch
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(LCT_Lich model)
        {
            var data = Api.Delete(model);
            // Invalidate the cache
            InvalidateCache();
            return data;
        }
    }
}