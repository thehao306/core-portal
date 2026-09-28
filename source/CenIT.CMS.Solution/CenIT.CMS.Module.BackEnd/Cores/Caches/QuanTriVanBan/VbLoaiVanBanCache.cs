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
    public class VbLoaiVanBanCache : CacheLayer
    {
        private VbLoaiVanBanBiz _loaiVanBanApi;

        private VbLoaiVanBanBiz Api => _loaiVanBanApi ?? (_loaiVanBanApi = new VbLoaiVanBanBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "vbLoaiVanBanCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbLoaiVanBanModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListLoaiVanBans-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<VbLoaiVanBanModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(VbLoaiVanBanModel model)
        {
            var loaiVB_Id = Api.Save(model);
            if (loaiVB_Id > 0)
                // Invalidate the cache
                InvalidateCache();
            return loaiVB_Id;
        }


        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public VbLoaiVanBanModel GetById(int loaiVanBanId)
        {
            if (loaiVanBanId < 0) return null;

            var rawKey = string.Concat("LoaiVanBanByID-", loaiVanBanId);

            // See if the item is in the cache
            var loaiVanBan = GetCacheItem(rawKey) as VbLoaiVanBanModel;
            if (loaiVanBan != null) return loaiVanBan;
            // Item not found in cache - retrieve it and insert it into the cache
            loaiVanBan = Api.GetById(loaiVanBanId);
            if (loaiVanBan != null) AddCacheItem(rawKey, loaiVanBan);
            return loaiVanBan;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(VbLoaiVanBanModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lay tat ca loai van ban
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbLoaiVanBanModel> GetAll()
        {
            const string rawKey = "AllLoaiVBs";
            // See if the item is in the cache
            var loaiVBs = GetCacheItem(rawKey) as List<VbLoaiVanBanModel>;
            if (loaiVBs != null) return loaiVBs;
            // Item not found in cache - retrieve it and insert it into the cache
            loaiVBs = Api.GetAll();
            AddCacheItem(rawKey, loaiVBs);

            return loaiVBs;
        }
    }
}