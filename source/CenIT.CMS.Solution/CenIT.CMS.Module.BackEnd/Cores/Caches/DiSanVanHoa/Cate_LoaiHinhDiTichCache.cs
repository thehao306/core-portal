using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class Cate_LoaiHinhDiTichCache : CacheLayer
    {
        private Cate_LoaiHinhDiTichBiz _Cate_LoaiHinhDiTichApi;
        protected override string[] MasterCacheKeyArray => new[] { "Cate_LoaiHinhDiTichCache", "CENIT.APP.Cache" };

        private Cate_LoaiHinhDiTichBiz Api => _Cate_LoaiHinhDiTichApi ?? (_Cate_LoaiHinhDiTichApi = new Cate_LoaiHinhDiTichBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(Cate_LoaiHinhDiTichModel model, string username)
        {
            var isDeleted = Api.Delete(model, username);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin Cate_LoaiHinhDiTich
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(Cate_LoaiHinhDiTichModel model, string username)
        {
            var isSaved = Api.Save(model, username);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_LoaiHinhDiTich
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_LoaiHinhDiTichModel> GetAll()
        {
            var rawKey = string.Concat("GetAllCate_LoaiHinhDiTich");
            var data = GetCacheItem(rawKey) as List<Cate_LoaiHinhDiTichModel>;
            if (data != null) return data;
            data = Api.GetAll();
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinCate_LoaiHinhDiTich theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public Cate_LoaiHinhDiTichModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetCate_LoaiHinhDiTichByID_", ID);
            var data = GetCacheItem(rawKey) as Cate_LoaiHinhDiTichModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_LoaiHinhDiTich
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Cate_LoaiHinhDiTichModel> Get(out int total, BaseSearchModel search = null)
        {
            var rawKey = string.Concat("GetSearch_Cate_LoaiHinhDiTich", EHashMD5.FromObject(search));
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<Cate_LoaiHinhDiTichModel>;
            if (data != null) return data;
            data = Api.LoadList(out total, search);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }
    }
}
