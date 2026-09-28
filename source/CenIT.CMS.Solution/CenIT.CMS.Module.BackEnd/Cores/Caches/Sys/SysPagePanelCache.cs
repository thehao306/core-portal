using System;
using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Sys
{
    [DataObject]
    public class SysPagePanelCache : CacheLayer
    {
        private SysPagePanelBiz _pagePanel;

        private SysPagePanelBiz Api => _pagePanel ?? (_pagePanel = new SysPagePanelBiz());

        protected override string[] MasterCacheKeyArray => new[] { "SysPagePanelsCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysPagePanelModel> GetAll(Guid? pageId = null)
        {
            var rawKey = $"AllPanles-{pageId}";
            // See if the item is in the cache
            var panels = GetCacheItem(rawKey) as List<SysPagePanelModel>;
            if (panels != null) return panels;
            // Item not found in cache - retrieve it and insert it into the cache
            panels = Api.GetAll();
            AddCacheItem(rawKey, panels);

            return panels;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysPagePanelModel> GetViaPage(Guid? pageId = null)
        {
            var rawKey = $"AllPanlesViaPage-{pageId}";
            // See if the item is in the cache
            var panels = GetCacheItem(rawKey) as List<SysPagePanelModel>;
            if (panels != null) return panels;
            // Item not found in cache - retrieve it and insert it into the cache
            panels = Api.GetViaPage(pageId);
            AddCacheItem(rawKey, panels);

            return panels;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysPagePanelModel> Get(out int total, Guid? pageId = null, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat($"ListPanles-{pageId}", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            // See if the item is in the cache
            var panels = GetCacheItem(rawKey) as List<SysPagePanelModel>;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;

            if (panels != null) return panels;
            // Item not found in cache - retrieve it and insert it into the cache
            panels = Api.GetList(out total, pageId, search);
            AddCacheItem(rawKey, panels);
            AddCacheItem(rawKeyTotal, total);

            return panels;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysPagePanelModel GetByKey(string pageKey)
        {
            if (string.IsNullOrEmpty(pageKey)) return null;

            var rawKey = string.Concat("PanelByKey-", pageKey);

            // See if the item is in the cache
            var page = GetCacheItem(rawKey) as SysPagePanelModel;
            if (page != null) return page;
            // Item not found in cache - retrieve it and insert it into the cache
            page = Api.GetByKey(pageKey);
            if (page != null) AddCacheItem(rawKey, page);

            return page;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysPagePanelModel GetById(Guid? pageId)
        {
            if (pageId == null || Guid.Empty == pageId) return null;

            var rawKey = string.Concat("PanelByID-", pageId);

            // See if the item is in the cache
            var page = GetCacheItem(rawKey) as SysPagePanelModel;
            if (page != null) return page;
            // Item not found in cache - retrieve it and insert it into the cache
            page = Api.GetById(pageId);
            if (page != null) AddCacheItem(rawKey, page);

            return page;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(SysPagePanelModel model)
        {
            var isDeleted = Api.Delete(model);
            if (isDeleted)
                // Invalidate the cache
                InvalidateCache();
            return isDeleted;
        }

    }
}