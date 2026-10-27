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
    public class SysPageCache : CacheLayer
    {
        private SysPageBiz _pageApi;

        private SysPageBiz Api => _pageApi ?? (_pageApi = new SysPageBiz());

        protected override string[] MasterCacheKeyArray => new[] { "SysPagesCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysPageModel> GetAll()
        {
            var rawKey = "AllPages";
            // See if the item is in the cache
            var pages = GetCacheItem(rawKey) as List<SysPageModel>;
            if (pages != null && pages.Count > 0) return pages;
            // Item not found in cache - retrieve it and insert it into the cache
            pages = Api.GetAll();
            if (pages != null && pages.Count > 0)
                AddCacheItem(rawKey, pages);

            return pages;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SysPageModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListPages-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            // See if the item is in the cache
            var pages = GetCacheItem(rawKey) as List<SysPageModel>;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;

            if (pages != null && pages.Count > 0) return pages;
            // Item not found in cache - retrieve it and insert it into the cache
            pages = Api.GetList(out total, search);
            if (pages != null && pages.Count > 0)
            {
                AddCacheItem(rawKey, pages);
                AddCacheItem(rawKeyTotal, total);
            }

            return pages;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysPageModel GetByKey(string pageKey)
        {
            if (string.IsNullOrEmpty(pageKey)) return null;

            var rawKey = string.Concat("PageByKey-", pageKey);

            // See if the item is in the cache
            var page = GetCacheItem(rawKey) as SysPageModel;
            if (page != null) return page;
            // Item not found in cache - retrieve it and insert it into the cache
            page = Api.GetByKey(pageKey);
            if (page != null) AddCacheItem(rawKey, page);

            return page;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysPageModel GetHomePage()
        {
            var rawKey = "HomePage";

            // See if the item is in the cache
            var page = GetCacheItem(rawKey) as SysPageModel;
            if (page != null) return page;
            // Item not found in cache - retrieve it and insert it into the cache
            page = Api.GetHomePage();
            if (page != null) AddCacheItem(rawKey, page);

            return page;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysPageModel GetById(Guid? pageId)
        {
            if (pageId == null || Guid.Empty == pageId) return null;

            var rawKey = string.Concat("PageByID-", pageId);

            // See if the item is in the cache
            var page = GetCacheItem(rawKey) as SysPageModel;
            if (page != null) return page;
            // Item not found in cache - retrieve it and insert it into the cache
            page = Api.GetById(pageId);
            if (page != null) AddCacheItem(rawKey, page);

            return page;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(SysPageModel model)
        {
            var pageId = Api.Save(model);
            if (pageId > 0)
                // Invalidate the cache
                InvalidateCache();
            return pageId;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(SysPageModel model)
        {
            var isDeleted = Api.Delete(model);
            if (isDeleted)
                // Invalidate the cache
                InvalidateCache();
            return isDeleted;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? SavePanels(SysPageModel model)
        {
            var ret = Api.SavePanels(model);
            if (ret > 0)
                // Invalidate the cache
                InvalidateCache();
            return ret;
        }

        // [P1 CORE-04] Cache cay trang Portal
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<SysPageModel> GetTree(int portalId)
        {
            var rawKey = string.Concat("PageTree-Portal-", portalId);
            var tree = GetCacheItem(rawKey) as List<SysPageModel>;
            if (tree != null && tree.Count > 0) return tree;

            tree = Api.GetTree(portalId);
            if (tree != null && tree.Count > 0)
                AddCacheItem(rawKey, tree);
            return tree;
        }

        // [P1 CORE-04] Cache trang theo Url dong
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SysPageModel GetByUrlPath(int portalId, string urlPath)
        {
            if (string.IsNullOrEmpty(urlPath) || urlPath.Equals("trang-chu", StringComparison.OrdinalIgnoreCase) || urlPath.Equals("home", StringComparison.OrdinalIgnoreCase))
            {
                return GetHomePage();
            }
            var rawKey = string.Concat("PageByUrl-", portalId, "-", urlPath.ToLowerInvariant());
            var page = GetCacheItem(rawKey) as SysPageModel;
            if (page != null) return page;

            page = Api.GetByUrlPath(portalId, urlPath);
            if (page != null)
            {
                AddCacheItem(rawKey, page);
            }
            return page;
        }

    }
}
