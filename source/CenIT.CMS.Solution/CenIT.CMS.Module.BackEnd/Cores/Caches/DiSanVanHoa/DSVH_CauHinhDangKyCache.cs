using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;


namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class DSVH_CauHinhDangKyCache : CacheLayer
    {
        private DSVH_CauHinhDangKyBiz _DSVH_CauHinhDangKyApi;
        protected override string[] MasterCacheKeyArray => new[] { "DSVH_CauHinhDangKyCache", "CENIT.APP.Cache" };

        private DSVH_CauHinhDangKyBiz Api => _DSVH_CauHinhDangKyApi ?? (_DSVH_CauHinhDangKyApi = new DSVH_CauHinhDangKyBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(DSVH_CauHinhDangKyModel model, string username)
        {
            var isDeleted = Api.Delete(model, username);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin DSVH_CauHinhDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(DSVH_CauHinhDangKyModel model, string username)
        {
            var isSaved = Api.Save(model, username);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_CauHinhDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_CauHinhDangKyModel> GetAll()
        {
            var rawKey = string.Concat("GetAllDSVH_CauHinhDangKy");
            var data = GetCacheItem(rawKey) as List<DSVH_CauHinhDangKyModel>;
            if (data != null) return data;
            data = Api.GetAll();
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinDSVH_CauHinhDangKy theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public DSVH_CauHinhDangKyModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetDSVH_CauHinhDangKyByID_", ID);
            var data = GetCacheItem(rawKey) as DSVH_CauHinhDangKyModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_CauHinhDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_CauHinhDangKyModel> Get(out int total, BaseSearchModel search = null)
        {
            var rawKey = string.Concat("GetSearch_DSVH_CauHinhDangKy", EHashMD5.FromObject(search));
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<DSVH_CauHinhDangKyModel>;
            if (data != null) return data;
            data = Api.LoadList(out total, search);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }
    }
}
