using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyBanner;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner
{
    [DataObject]
    public class TU_BannerCache: CacheLayer
    {
        private TU_BannerBiz _bannerApi;

        private TU_BannerBiz Api => _bannerApi ?? (_bannerApi = new TU_BannerBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "BannerCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<TU_BannerModel> Get(out int total, TU_BannerModel model = null, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListBanners-", EHashMD5.FromObject(model), "-", EHashMD5.FromObject(search));
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<TU_BannerModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, model, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(TU_BannerModel model)
        {
            var Id = Api.Save(model);
            if (Id > 0)
                // Invalidate the cache
                InvalidateCache();
            return Id;
        }


        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public TU_BannerModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("BannerByID-", ID);

            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as TU_BannerModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(ID);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(TU_BannerModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lấy toàn bộ nhóm banner
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<TU_BannerGetAllTagModel> GetAllTag()
        {
            const string rawKey = "AllTagNames";
            // See if the item is in the cache
            var AllKeyTags = GetCacheItem(rawKey) as List<TU_BannerGetAllTagModel>;
            if (AllKeyTags != null) return AllKeyTags;
            // Item not found in cache - retrieve it and insert it into the cache
            AllKeyTags = Api.GetAllTag();
            AddCacheItem(rawKey, AllKeyTags);
            return AllKeyTags;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách banner theo nhóm banner
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<TU_BannerModel> GetByTagName(string TagName, string language)
        {
            var objectKey = EHashMD5.FromObject(TagName);
            var rawKey = string.Concat("ListBannerByTagNames-", objectKey,"-", language);
            // See if the item is in the cache
            var banners = GetCacheItem(rawKey) as List<TU_BannerModel>;
            if (banners != null) return banners;
            // Item not found in cache - retrieve it and insert it into the cache
            banners = Api.GetByTagName(TagName, language);
            AddCacheItem(rawKey, banners);
            return banners;
        }
    }
}