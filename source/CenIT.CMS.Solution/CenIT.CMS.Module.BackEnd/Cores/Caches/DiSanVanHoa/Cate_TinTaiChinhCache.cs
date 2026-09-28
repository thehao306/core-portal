using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;


namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class Cate_TinTaiChinhCache : CacheLayer
    {
        private Cate_TinTaiChinhBiz _Cate_TinTaiChinhApi;
        protected override string[] MasterCacheKeyArray => new[] { "Cate_TinTaiChinhCache", "CENIT.APP.Cache" };

        private Cate_TinTaiChinhBiz Api => _Cate_TinTaiChinhApi ?? (_Cate_TinTaiChinhApi = new Cate_TinTaiChinhBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(Cate_TinTaiChinhModel model, string username)
        {
            var isDeleted = Api.Delete(model, username);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin Cate_TinTaiChinh
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(Cate_TinTaiChinhModel model, string username)
        {
            var isSaved = Api.Save(model, username);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_TinTaiChinh
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_TinTaiChinhModel> GetAll(string culture)
        {
            var rawKey = string.Concat("GetAllCate_TinTaiChinh", culture);
            var data = GetCacheItem(rawKey) as List<Cate_TinTaiChinhModel>;
            if (data != null) return data;
            data = Api.GetAll(culture);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinCate_TinTaiChinh theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public Cate_TinTaiChinhModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetCate_TinTaiChinhByID_", ID);
            var data = GetCacheItem(rawKey) as Cate_TinTaiChinhModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_TinTaiChinh
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_TinTaiChinhModel> Get(out int total, string culture, BaseSearchModel search = null, string LanguageKey = null)
        {
            var rawKey = string.Concat("GetSearch_Cate_TinTaiChinh", EHashMD5.FromObject(search), culture, LanguageKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<Cate_TinTaiChinhModel>;
            if (data != null) return data;
            data = Api.LoadList(out total, search, culture,LanguageKey);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }

        /// <summary>
        /// Lấy thông tinCate_TinTaiChinh theo ID ra model Article
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public ArticleModel GetViewById(int ID, string culture = "vi-VN")
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetCate_TinTaiChinhArticleByID_", ID, culture);
            var data = GetCacheItem(rawKey) as ArticleModel;
            if (data != null) return data;
            data = Api.GetViewById(ID, culture);
            AddCacheItem(rawKey, data); return data;
        }
    }
}
