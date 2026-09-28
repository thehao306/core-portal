using System;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.Core.Members.Caching;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Sys
{
    [DataObject]
    public class SysControlConfigCache : CacheLayer
    {
        private SysControlConfigBiz _controlConfigApi;

        private SysControlConfigBiz Api => _controlConfigApi ?? (_controlConfigApi = new SysControlConfigBiz());

        protected override string[] MasterCacheKeyArray => new[] { "SysControlConfigsCache", "CENIT.APP.Cache" };

        

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysControlConfigModel GetByControl(Guid? controllId)
        {
            if (controllId == null || Guid.Empty == controllId) return null;

            var rawKey = string.Concat("ControlConfigByControl-", controllId);

            // See if the item is in the cache
            var controlConfig = GetCacheItem(rawKey) as SysControlConfigModel;
            if (controlConfig != null) return controlConfig;
            // Item not found in cache - retrieve it and insert it into the cache
            controlConfig = Api.GetByControl(controllId);
            if (controlConfig != null) AddCacheItem(rawKey, controlConfig);

            return controlConfig;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(SysControlConfigModel model)
        {
            var controllId = Api.Save(model);
            if (controllId > 0)
                // Invalidate the cache
                InvalidateCache();
            return controllId;
        }
    }
}