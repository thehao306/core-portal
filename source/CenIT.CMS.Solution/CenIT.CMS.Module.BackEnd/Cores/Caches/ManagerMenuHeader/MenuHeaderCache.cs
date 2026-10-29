using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuHeader
{
    [DataObject]
    public class MenuHeaderCache : CacheLayer
    {
        private MenuHeaderBiz _headerAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "MenuHeadersCache"
        };

        private MenuHeaderBiz Api => _headerAPI ?? (_headerAPI = new MenuHeaderBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách menu theo giá trị lọc
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<MenuHeaderModel> Get(out int total, int? parentId, string userFor, int? statusShow, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = $"ListMenuHeaders-{parentId}-{userFor}-{statusShow}-{objectKey}";
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var headMenus = GetCacheItem(rawKey) as List<MenuHeaderModel>;
            if (headMenus != null) return headMenus;
            // Item not found in cache - retrieve it and insert it into the cache
            headMenus = Api.GetList(out total, parentId, userFor, statusShow, search);
            if (headMenus == null) return null;
            AddCacheItem(rawKey, headMenus);
            AddCacheItem(rawKeyTotal, total);
            return headMenus;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<MenuHeaderModel> GetAll(int? parentId = null, string userFor = null, int? statusShow = null)
        {
            var rawKey = $"AllMenuHeaders-{parentId}-{userFor}-{statusShow}";
            // See if the item is in the cache
            var headMenus = GetCacheItem(rawKey) as List<MenuHeaderModel>;
            if (headMenus != null) return headMenus;
            // Item not found in cache - retrieve it and insert it into the cache
            headMenus = Api.GetAll(parentId, userFor, statusShow);
            if (headMenus == null) return null;
            AddCacheItem(rawKey, headMenus);
            return headMenus;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<MenuHeaderModel> GetMenuViaType(int? parenId = null, string userFor = null, string languageKey = "vi-VN", int portalId = 0)
        {
            var rawKey = $"HeadMenus-{parenId}-{userFor}-{languageKey}-{portalId}";
            // See if the item is in the cache
            var headMenus = GetCacheItem(rawKey) as List<MenuHeaderModel>;
            if (headMenus != null) return headMenus;
            // Item not found in cache - retrieve it and insert it into the cache
            headMenus = Api.GetMenuViaType(parenId, userFor, languageKey, portalId);
            if (headMenus == null) return null;
            AddCacheItem(rawKey, headMenus);
            return headMenus;
        }

        /// <summary>
        /// Lấy thông tin chi tiết menu header theo id
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public MenuHeaderModel GetById(int menuID)
        {
            if (menuID < 0) return null;

            var rawKey = string.Concat("HeaderByID-", menuID);

            // See if the item is in the cache
            var header = GetCacheItem(rawKey) as MenuHeaderModel;
            if (header != null) return header;
            // Item not found in cache - retrieve it and insert it into the cache
            header = Api.GetById(menuID);
            AddCacheItem(rawKey, header);

            return header;
        }

        /// <summary>
        /// Lưu thông tin menu header
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(MenuHeaderModel model)
        {
            var headerId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return headerId;
        }

        /// <summary>
        /// Xóa menu header
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(MenuHeaderModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        // Lấy danh sách menu nằm dọc  theo UserFor
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<MenuHeaderModel> GetMenuVertical(string UserFor)
        {
            var rawKey = string.Concat("ListMenuHeaderVertical");
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<MenuHeaderModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetMenuVertical(UserFor);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }


        public List<MenuHeaderGetAllModel> GetAllMenu()
        {
            var rawKey = $"AllMenuHeaderssss";
            // See if the item is in the cache
            var headMenus = GetCacheItem(rawKey) as List<MenuHeaderGetAllModel>;
            if (headMenus != null) return headMenus;
            // Item not found in cache - retrieve it and insert it into the cache
            headMenus = Api.GetAllMenu();
            if (headMenus == null) return null;
            AddCacheItem(rawKey, headMenus);
            return headMenus;
        }

    }
}