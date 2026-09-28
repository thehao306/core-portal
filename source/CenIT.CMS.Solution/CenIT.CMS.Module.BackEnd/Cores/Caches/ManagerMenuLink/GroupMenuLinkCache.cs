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
    public class GroupMenuLinkCache : CacheLayer
    {
        private GroupMenuLinkBiz _groupAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "GroupMenusCache"
        };

        private GroupMenuLinkBiz Api => _groupAPI ?? (_groupAPI = new GroupMenuLinkBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách group menu theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<GroupMenuLinkModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("GroupMenuHeaders-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var groupMenus = GetCacheItem(rawKey) as List<GroupMenuLinkModel>;
            if (groupMenus != null) return groupMenus;
            // Item not found in cache - retrieve it and insert it into the cache
            groupMenus = Api.GetList(out total, search);
            if (groupMenus == null) return null;
            AddCacheItem(rawKey, groupMenus);
            AddCacheItem(rawKeyTotal, total);
            return groupMenus;
        }

        /// <summary>
        /// Lấy thông tin chi tiết group menu theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public GroupMenuLinkModel GetById(int MenuGroup_ID)
        {
            if (MenuGroup_ID < 0) return null;

            var rawKey = string.Concat("MenuGroupByID-", MenuGroup_ID);

            // See if the item is in the cache
            var GroupMenu = GetCacheItem(rawKey) as GroupMenuLinkModel;
            if (GroupMenu != null) return GroupMenu;
            // Item not found in cache - retrieve it and insert it into the cache
            GroupMenu = Api.GetById(MenuGroup_ID);
            AddCacheItem(rawKey, GroupMenu);

            return GroupMenu;
        }

        /// <summary>
        /// Lưu thông tin group menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(GroupMenuLinkModel model)
        {
            var groupMenuId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return groupMenuId;
        }

        /// <summary>
        /// Xóa group menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(GroupMenuLinkModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }
    }
}