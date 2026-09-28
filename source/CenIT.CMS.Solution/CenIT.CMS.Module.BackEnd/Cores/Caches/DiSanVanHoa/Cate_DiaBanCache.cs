using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;


namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class Cate_DiaBanCache : CacheLayer
    {
        private Cate_DiaBanBiz _Cate_DiaBanApi;
        protected override string[] MasterCacheKeyArray => new[] { "Cate_DiaBanCache", "CENIT.APP.Cache" };

        private Cate_DiaBanBiz Api => _Cate_DiaBanApi ?? (_Cate_DiaBanApi = new Cate_DiaBanBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(Cate_DiaBanModel model, string username)
        {
            var isDeleted = Api.Delete(model, username);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin Cate_DiaBan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(Cate_DiaBanModel model, string username)
        {
            var isSaved = Api.Save(model, username);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_DiaBan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_DiaBanModel> GetAll()
        {
            var rawKey = string.Concat("GetAllCate_DiaBan");
            var data = GetCacheItem(rawKey) as List<Cate_DiaBanModel>;
            if (data != null) return data;
            data = Api.GetAll();
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinCate_DiaBan theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public Cate_DiaBanModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetCate_DiaBanByID_", ID);
            var data = GetCacheItem(rawKey) as Cate_DiaBanModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_DiaBan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_DiaBanModel> Get(out int total, BaseSearchModel search = null)
        {
            var rawKey = string.Concat("GetSearch_Cate_DiaBan", EHashMD5.FromObject(search));
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<Cate_DiaBanModel>;
            if (data != null) return data;
            data = Api.LoadList(out total, search);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }
    }
}
