using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Sys
{
    [DataObject]
    public class SysRegisterNewsCache : CacheLayer
    {
        private SysRegisterNewsBiz _api;

        private SysRegisterNewsBiz Api => _api ?? (_api = new SysRegisterNewsBiz());

        protected override string[] MasterCacheKeyArray => new[] { "SysRegisterNewsCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysRegisterNewsModel> GetAll()
        {
            const string rawKey = "RegisterNews_GetAll";
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<SysRegisterNewsModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetAll();
            AddCacheItem(rawKey, roles);

            return roles;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysRegisterNewsModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("RegisterNews_Get-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<SysRegisterNewsModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.Get(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);

            return roles;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysRegisterNewsModel GetById(int id)
        {
            if (id < 0) return null;

            var rawKey = string.Concat("RegisterNews_GetByID-", id);

            // See if the item is in the cache
            var role = GetCacheItem(rawKey) as SysRegisterNewsModel;
            if (role != null) return role;
            // Item not found in cache - retrieve it and insert it into the cache
            role = Api.GetById(id);
            if (role != null) AddCacheItem(rawKey, role);

            return role;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int Save(SysRegisterNewsModel model)
        {
            var id = Api.Save(model);
            if (id > 0) InvalidateCache();
            return id;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(SysRegisterNewsModel model)
        {
            var id = Api.Delete(model);
            if (id > 0) InvalidateCache();
            return id;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int DeleteByEmail(string email)
        {
            var id = Api.DeleteByEmail(email);
            if (id > 0) InvalidateCache();
            return id;
        }

    }
}