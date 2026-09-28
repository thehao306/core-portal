using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan
{
    [DataObject]
    public class VbNoiBanHanhCache : CacheLayer
    {
        private VbNoiBanHanhBiz _loaiVanBanApi;

        private VbNoiBanHanhBiz Api => _loaiVanBanApi ?? (_loaiVanBanApi = new VbNoiBanHanhBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "VbNoiBanHanhCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbNoiBanHanhModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListNoiBanHanhs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<VbNoiBanHanhModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(VbNoiBanHanhModel model)
        {
            var noiBanHanhId = Api.Save(model);
            if (noiBanHanhId > 0)
                // Invalidate the cache
                InvalidateCache();
            return noiBanHanhId;
        }


        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public VbNoiBanHanhModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("NoiBanHanhByID-", ID);

            // See if the item is in the cache
            var noiBanHanh = GetCacheItem(rawKey) as VbNoiBanHanhModel;
            if (noiBanHanh != null) return noiBanHanh;
            // Item not found in cache - retrieve it and insert it into the cache
            noiBanHanh = Api.GetById(ID);
            if (noiBanHanh != null) AddCacheItem(rawKey, noiBanHanh);
            return noiBanHanh;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(VbNoiBanHanhModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lay tat ca noi ban hanh
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbNoiBanHanhModel> GetAll()
        {
            const string rawKey = "AllNoiBanHanhs";
            // See if the item is in the cache
            var AllNoiBanHanhs = GetCacheItem(rawKey) as List<VbNoiBanHanhModel>;
            if (AllNoiBanHanhs != null) return AllNoiBanHanhs;
            // Item not found in cache - retrieve it and insert it into the cache
            AllNoiBanHanhs = Api.GetAll();
            AddCacheItem(rawKey, AllNoiBanHanhs);

            return AllNoiBanHanhs;
        }
    }
}