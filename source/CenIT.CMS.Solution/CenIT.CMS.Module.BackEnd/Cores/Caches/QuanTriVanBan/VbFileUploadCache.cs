using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan
{
    [DataObject]
    public class VbFileUploadCache : CacheLayer
    {
        private VbFileUploadBiz _api;

        private VbFileUploadBiz Api => _api ?? (_api = new VbFileUploadBiz());

        protected override string[] MasterCacheKeyArray => new[] { "VbFileUploadCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public VbFileUploadModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("FileUpload", "GetById-", ID);
            var item = GetCacheItem(rawKey) as VbFileUploadModel;
            if (item != null) return item;
            item = Api.GetById(ID);
            if (item != null) AddCacheItem(rawKey, item);
            return item;
        }

        //[DataObjectMethod(DataObjectMethodType.Select, true)]
        //public List<VbFileUploadModel> Get(out int total, BaseSearchModel search = null, FileUploadSearchModel vanBanSearchModel = null)
        //{
        //    var objectKey = EHashMD5.FromObject(search) + EHashMD5.FromObject(vanBanSearchModel);
        //    //var objectKey = EHashMD5.FromObject(search);
        //    var rawKey = string.Concat("FileUpload-Get-", objectKey);
        //    var rawKeyTotal = string.Concat(rawKey, "-Total");
        //    var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
        //    total = cacheTotal ?? 0;
        //    // See if the item is in the cache
        //    var lst = GetCacheItem(rawKey) as List<VbFileUploadModel>;
        //    if (lst != null) return lst;
        //    // Item not found in cache - retrieve it and insert it into the cache
        //    lst = Api.GetList(out total, search, vanBanSearchModel);
        //    AddCacheItem(rawKey, lst);
        //    AddCacheItem(rawKeyTotal, total);
        //    return lst;
        //}

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbFileUploadModel> GetListByVBID(int VBID, out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("FileUpload-GetListByVBID-" + VBID, objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            var lst = GetCacheItem(rawKey) as List<VbFileUploadModel>;
            if (lst != null) return lst;
            lst = Api.GetListByVBID(VBID, out total, search);
            AddCacheItem(rawKey, lst);
            AddCacheItem(rawKeyTotal, total);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<VbFileUploadModel> GetByVBID(int VBID)
        {
            var rawKey = string.Concat("FileUpload-GetByVBID-" + VBID);
            var lst = GetCacheItem(rawKey) as List<VbFileUploadModel>;
            if (lst != null) return lst;
            lst = Api.GetByVBID(VBID);
            AddCacheItem(rawKey, lst);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(VbFileUploadModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess) InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool DeleteByVBID(int VBID)
        {
            var isSuccess = Api.DeleteByVBID(VBID);
            if (isSuccess) InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int Save(VbFileUploadModel model)
        {
            var id = Api.Save(model);
            if (id > 0) InvalidateCache();
            return id;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int SaveList(DataTable FileUpload_tb)
        {
            var id = Api.SaveList(FileUpload_tb);
            if (id > 0) InvalidateCache();
            return id;
        }

    }
}