using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuLink;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuLink;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuLink
{
    [DataObject]
    public class MenuLinkCache : CacheLayer
    {
        private MenuLinkBiz _menuAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "LinkMenusCache"
        };

        private MenuLinkBiz Api => _menuAPI ?? (_menuAPI = new MenuLinkBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách link menu theo giá trị lọc và group ID
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<MenuLinkModel> Get(out int total, int Group_ID, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("LinkMenuHeaders-", objectKey, Group_ID);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var menus = GetCacheItem(rawKey) as List<MenuLinkModel>;
            if (menus != null) return menus;
            // Item not found in cache - retrieve it and insert it into the cache
            menus = Api.GetList(out total, Group_ID, search);
            if (menus == null) return null;
            AddCacheItem(rawKey, menus);
            AddCacheItem(rawKeyTotal, total);
            return menus;
        }

        /// <summary>
        /// Lấy thông tin chi tiết link menu theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public MenuLinkModel GetById(int menuId)
        {
            if (menuId < 0) return null;

            var rawKey = string.Concat("menuByID-", menuId);

            // See if the item is in the cache
            var menu = GetCacheItem(rawKey) as MenuLinkModel;
            if (menu != null) return menu;
            // Item not found in cache - retrieve it and insert it into the cache
            menu = Api.GetById(menuId);
            AddCacheItem(rawKey, menu);

            return menu;
        }

        /// <summary>
        /// Lưu thông tin link menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(MenuLinkModel model)
        {
            var menuId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return menuId;
        }

        /// <summary>
        /// Xóa link menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(MenuLinkModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<MenuLinkModel> GetAll()
        {
            var rawKey = string.Concat("MenuLinkModel-GetAll-");
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<MenuLinkModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetAll();
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }
    }
}