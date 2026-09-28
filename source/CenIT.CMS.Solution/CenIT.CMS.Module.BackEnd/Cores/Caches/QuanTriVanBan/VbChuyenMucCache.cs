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
    public class VbChuyenMucCache : CacheLayer
    {
        private VbChuyenMucBiz _chuyenMucApi;

        private VbChuyenMucBiz Api => _chuyenMucApi ?? (_chuyenMucApi = new VbChuyenMucBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "vbChuyenMucCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbChuyenMucModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListChuyenMucs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            var items = GetCacheItem(rawKey) as List<VbChuyenMucModel>;
            if (items != null) return items;

            items = Api.GetList(out total, search);
            AddCacheItem(rawKey, items);
            AddCacheItem(rawKeyTotal, total);
            return items;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(VbChuyenMucModel model)
        {
            var chuyenMucId = Api.Save(model);
            if (chuyenMucId > 0)
                InvalidateCache();
            return chuyenMucId;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public VbChuyenMucModel GetById(int chuyenMucId)
        {
            if (chuyenMucId < 0) return null;

            var rawKey = string.Concat("ChuyenMucByID-", chuyenMucId);
            var chuyenMuc = GetCacheItem(rawKey) as VbChuyenMucModel;
            if (chuyenMuc != null) return chuyenMuc;

            chuyenMuc = Api.GetById(chuyenMucId);
            if (chuyenMuc != null) AddCacheItem(rawKey, chuyenMuc);
            return chuyenMuc;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(VbChuyenMucModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbChuyenMucModel> GetAll()
        {
            const string rawKey = "AllChuyenMucs";
            var chuyenMucs = GetCacheItem(rawKey) as List<VbChuyenMucModel>;
            if (chuyenMucs != null) return chuyenMucs;

            chuyenMucs = Api.GetAll();
            AddCacheItem(rawKey, chuyenMucs);

            return chuyenMucs;
        }
    }
}