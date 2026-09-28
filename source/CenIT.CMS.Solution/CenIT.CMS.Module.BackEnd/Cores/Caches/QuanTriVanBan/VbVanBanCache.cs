using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan
{
    [DataObject]
    public class VbVanBanCache : CacheLayer
    {
        private VbVanBanBiz _vanBanApi;

        private VbVanBanBiz Api => _vanBanApi ?? (_vanBanApi = new VbVanBanBiz());

        private const string VANBAN_GETALLNAMPHATHANH = "VanBan-GetAllNamPhatHanh";

        protected override string[] MasterCacheKeyArray => new[] { "VbVanBanCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public VbVanBanModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("VanBan", "GetById-", ID);
            var item = GetCacheItem(rawKey) as VbVanBanModel;
            if (item != null) return item;
            item = Api.GetById(ID);
            if (item != null) AddCacheItem(rawKey, item);
            return item;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbVanBanModel> Get(out int total, BaseSearchModel search = null, VanBanSearchModel vanBanSearchModel = null, string culture ="vi-VN")
        {
            var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(vanBanSearchModel) + EHashMD5.FromObject(culture);
            //var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("VanBan-Get-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var lst = GetCacheItem(rawKey) as List<VbVanBanModel>;
            if (lst != null) return lst;
            // Item not found in cache - retrieve it and insert it into the cache
            lst = Api.GetList(out total, search, vanBanSearchModel, culture);
            AddCacheItem(rawKey, lst);
            AddCacheItem(rawKeyTotal, total);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbNamPhatHanhModel> GetAllNamPhatHanh()
        {
            var rawKey = VANBAN_GETALLNAMPHATHANH;
            var rawKeyTotal = VANBAN_GETALLNAMPHATHANH + "-Total";
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            var lst = GetCacheItem(rawKey) as List<VbNamPhatHanhModel>;
            if (lst != null) return lst;
            lst = Api.GetAllNamPhatHanh();
            AddCacheItem(rawKey, lst);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(VbVanBanModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
            {
                InvalidateCache();
                // xóa cache ds năm phát hành
                InvalidateCache(VANBAN_GETALLNAMPHATHANH);
                InvalidateCache(VANBAN_GETALLNAMPHATHANH + "-Total");
            }
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int Save(VbVanBanModel model, DataTable vbLinhvucs)
        {
            var id = Api.Save(model, vbLinhvucs);
            if (id > 0)
            {
                InvalidateCache();
                // xóa cache ds năm phát hành
                InvalidateCache(VANBAN_GETALLNAMPHATHANH);
                InvalidateCache(VANBAN_GETALLNAMPHATHANH + "-Total");
            }
            return id;
        }

        /// <summary>
        /// Tăng lượt download
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool AddDownload(int id)
        {
            var isSuccess = Api.AddDownload(id);
            if (isSuccess) InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Tăng lượt view
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool AddView(int id)
        {
            var isSuccess = Api.AddView(id);
            if (isSuccess) InvalidateCache();
            return isSuccess;
        }

        public List<VbVanBanMoiModel> Get5News()
        {
            var rawKey = "Get5VanBanMoi-Total";
            var lst = GetCacheItem(rawKey) as List<VbVanBanMoiModel>;
            if (lst != null) return lst;
            lst = Api.Get5News();
            AddCacheItem(rawKey, lst);
            return lst;
        }
    }
}