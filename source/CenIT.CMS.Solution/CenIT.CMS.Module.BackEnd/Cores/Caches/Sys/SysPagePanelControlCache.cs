using System;
using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.Core.Members.Caching;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Sys
{
    [DataObject]
    public class SysPagePanelControlCache : CacheLayer
    {
        private SysPagePanelControlBiz _controlApi;

        private SysPagePanelControlBiz Api => _controlApi ?? (_controlApi = new SysPagePanelControlBiz());

        protected override string[] MasterCacheKeyArray => new[] { "SysPagePanelControlsCache", "CENIT.APP.Cache" };

        //[DataObjectMethod(DataObjectMethodType.Select, true)]
        //public List<SysPagePanelControlModel> GetAll()
        //{
        //    var rawKey = "AllControls";
        //    // See if the item is in the cache
        //    var controls = GetCacheItem(rawKey) as List<SysPagePanelControlModel>;
        //    if (controls != null) return controls;
        //    // Item not found in cache - retrieve it and insert it into the cache
        //    controls = Api.GetAll();
        //    AddCacheItem(rawKey, controls);

        //    return controls;
        //}

        //[DataObjectMethod(DataObjectMethodType.Select, true)]
        //public List<SysPagePanelControlModel> Get(out int total, BaseSearchModel search = null)
        //{
        //    var objectKey = EHashMD5.FromObject(search);
        //    var rawKey = string.Concat("ListControls-", objectKey);
        //    var rawKeyTotal = string.Concat(rawKey, "-Total");
        //    total = 0;
        //    // See if the item is in the cache
        //    var controls = GetCacheItem(rawKey) as List<SysPagePanelControlModel>;
        //    var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
        //    total = cacheTotal ?? 0;

        //    if (controls != null) return controls;
        //    // Item not found in cache - retrieve it and insert it into the cache
        //    controls = Api.GetList(out total, search);
        //    AddCacheItem(rawKey, controls);
        //    AddCacheItem(rawKeyTotal, total);

        //    return controls;
        //}

        //[DataObjectMethod(DataObjectMethodType.Select, false)]
        //public SysPagePanelControlModel GetById(Guid? pageId)
        //{
        //    if (pageId == null || Guid.Empty == pageId) return null;

        //    var rawKey = string.Concat("PageByID-", pageId);

        //    // See if the item is in the cache
        //    var page = GetCacheItem(rawKey) as SysPagePanelControlModel;
        //    if (page != null) return page;
        //    // Item not found in cache - retrieve it and insert it into the cache
        //    page = Api.GetById(pageId);
        //    if (page != null) AddCacheItem(rawKey, page);

        //    return page;
        //}

        //[DataObjectMethod(DataObjectMethodType.Delete, false)]
        //public bool Delete(SysPagePanelControlModel model)
        //{
        //    var isDeleted = Api.Delete(model);
        //    if (isDeleted)
        //        // Invalidate the cache
        //        InvalidateCache();
        //    return isDeleted;
        //}

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysPagePanelControlModel> GetViaPanel(Guid? pageId, Guid? panelId)
        {
            var rawKey = $"ListControls-{pageId}-{panelId}";
            // See if the item is in the cache
            var controls = GetCacheItem(rawKey) as List<SysPagePanelControlModel>;

            if (controls != null) return controls;
            // Item not found in cache - retrieve it and insert it into the cache
            controls = Api.GetViaPanel(pageId, panelId);
            AddCacheItem(rawKey, controls);

            return controls;
        }
    }
}