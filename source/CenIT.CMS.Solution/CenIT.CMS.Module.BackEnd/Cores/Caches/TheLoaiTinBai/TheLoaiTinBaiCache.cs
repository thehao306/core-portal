using CenIT.CMS.Module.BackEnd.Cores.Biz.TheLoaiTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.TheLoaiTinBai
{
    [DataObject]
    public class TheLoaiTinBaiCache:CacheLayer
    {
        private TheLoaiTinBaiBiz _TheLoaiTinBaiApi;
        private TheLoaiTinBaiBiz Api => _TheLoaiTinBaiApi ?? (_TheLoaiTinBaiApi = new TheLoaiTinBaiBiz());
        protected override string[] MasterCacheKeyArray =>
          new[] { "TheLoaiTinBaiCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<TheLoaiTinBaiModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListTheLoaiTinBai-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<TheLoaiTinBaiModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(TheLoaiTinBaiModel model)
        {
            var Id = Api.Save(model);
            if (Id > 0)
                // Invalidate the cache
                InvalidateCache();
            return Id;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public TheLoaiTinBaiModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("TheLoaiTinBaiByID-", ID);

            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as TheLoaiTinBaiModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(ID);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(TheLoaiTinBaiModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lấy tất cả thể loại tin bài
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<TheLoaiTinBaiModel> GetAll()
        {
            const string rawKey = "AllTheLoaiTinBais";
            // See if the item is in the cache
            var AllTheLoaiTinBais = GetCacheItem(rawKey) as List<TheLoaiTinBaiModel>;
            if (AllTheLoaiTinBais != null) return AllTheLoaiTinBais;
            // Item not found in cache - retrieve it and insert it into the cache
            AllTheLoaiTinBais = Api.GetAll();
            AddCacheItem(rawKey, AllTheLoaiTinBais);
            return AllTheLoaiTinBais;
        }
    }
}