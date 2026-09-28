using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;


namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class Cate_LoaiTaiChinhCache : CacheLayer
    {
        private Cate_LoaiTaiChinhBiz _Cate_LoaiTaiChinhApi;
        protected override string[] MasterCacheKeyArray => new[] { "Cate_LoaiTaiChinhCache", "CENIT.APP.Cache" };

        private Cate_LoaiTaiChinhBiz Api => _Cate_LoaiTaiChinhApi ?? (_Cate_LoaiTaiChinhApi = new Cate_LoaiTaiChinhBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(Cate_LoaiTaiChinhModel model, string username)
        {
            var isDeleted = Api.Delete(model, username);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin Cate_LoaiTaiChinh
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(Cate_LoaiTaiChinhModel model, string username)
        {
            var isSaved = Api.Save(model, username);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_LoaiTaiChinh
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_LoaiTaiChinhModel> GetAll()
        {
            var rawKey = string.Concat("GetAllCate_LoaiTaiChinh");
            var data = GetCacheItem(rawKey) as List<Cate_LoaiTaiChinhModel>;
            if (data != null) return data;
            data = Api.GetAll();
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinCate_LoaiTaiChinh theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public Cate_LoaiTaiChinhModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetCate_LoaiTaiChinhByID_", ID);
            var data = GetCacheItem(rawKey) as Cate_LoaiTaiChinhModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_LoaiTaiChinh
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_LoaiTaiChinhModel> Get(out int total, BaseSearchModel search = null)
        {
            var rawKey = string.Concat("GetSearch_Cate_LoaiTaiChinh", EHashMD5.FromObject(search));
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<Cate_LoaiTaiChinhModel>;
            if (data != null) return data;
            data = Api.LoadList(out total, search);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }
    }
}
