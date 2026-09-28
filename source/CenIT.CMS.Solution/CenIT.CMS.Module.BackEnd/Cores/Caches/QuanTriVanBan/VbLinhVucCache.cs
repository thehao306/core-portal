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
    public class VbLinhVucCache : CacheLayer
    {
        private VbLinhVucBiz _linhVucApi;

        private VbLinhVucBiz Api => _linhVucApi ?? (_linhVucApi = new VbLinhVucBiz());

        protected override string[] MasterCacheKeyArray => new[] { "VbLinhVucCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbLinhVucModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListLinhVucs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var linhVucs = GetCacheItem(rawKey) as List<VbLinhVucModel>;
            if (linhVucs != null) return linhVucs;
            // Item not found in cache - retrieve it and insert it into the cache
            linhVucs = Api.GetList(out total, search);
            AddCacheItem(rawKey, linhVucs);
            AddCacheItem(rawKeyTotal, total);
            return linhVucs;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(VbLinhVucModel model)
        {
            var linhVucId = Api.Save(model);
            if (linhVucId > 0)
                // Invalidate the cache
                InvalidateCache();
            return linhVucId;
        }


        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public VbLinhVucModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("LinhVucByID-", ID);

            // See if the item is in the cache
            var linhvuc = GetCacheItem(rawKey) as VbLinhVucModel;
            if (linhvuc != null) return linhvuc;
            // Item not found in cache - retrieve it and insert it into the cache
            linhvuc = Api.GetById(ID);
            if (linhvuc != null) AddCacheItem(rawKey, linhvuc);
            return linhvuc;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(VbLinhVucModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lay tat ca linh vuc
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbLinhVucModel> GetAll()
        {
            const string rawKey = "AllLinhVucs";
            // See if the item is in the cache
            var AllLinhVucs = GetCacheItem(rawKey) as List<VbLinhVucModel>;
            if (AllLinhVucs != null) return AllLinhVucs;
            // Item not found in cache - retrieve it and insert it into the cache
            AllLinhVucs = Api.GetAll();
            AddCacheItem(rawKey, AllLinhVucs);
            return AllLinhVucs;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbLinhVucModel> GetAllByVBID(int VBID)
        {
            string rawKey = string.Concat("LinhVuc-", "GetAllByVBID-", VBID.ToString());
            var lst = GetCacheItem(rawKey) as List<VbLinhVucModel>;
            if (lst != null) return lst;
            lst = Api.GetAllByVBID(VBID);
            AddCacheItem(rawKey, lst);
            return lst;
        }

    }
}