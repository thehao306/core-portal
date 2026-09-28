using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class LCT_NgayKhoaDangKyCache : CacheLayer
    {
        private LCT_NgayKhoaDangKyBiz _LCT_NgayKhoaDangKyApi;
        protected override string[] MasterCacheKeyArray => new[] { "LCT_NgayKhoaDangKyCache", "CENIT.APP.Cache" };

        private LCT_NgayKhoaDangKyBiz Api => _LCT_NgayKhoaDangKyApi ?? (_LCT_NgayKhoaDangKyApi = new LCT_NgayKhoaDangKyBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(LCT_NgayKhoaDangKyModel model, string deletedBy)
        {
            var isDeleted = Api.Delete(model.ID, deletedBy);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin LCT_NgayKhoaDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(LCT_NgayKhoaDangKyModel model, string savedBy)
        {
            var isSaved = Api.Save(model, savedBy);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách LCT_NgayKhoaDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_NgayKhoaDangKyModel> GetAll()
        {
            var rawKey = string.Concat("GetAllLCT_NgayKhoaDangKy");
            var data = GetCacheItem(rawKey) as List<LCT_NgayKhoaDangKyModel>;
            if (data != null && data.Count() > 0) return data;
            data = Api.GetAll();
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinLCT_NgayKhoaDangKy theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public LCT_NgayKhoaDangKyModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetLCT_NgayKhoaDangKyByID_", ID);
            var data = GetCacheItem(rawKey) as LCT_NgayKhoaDangKyModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinLCT_NgayKhoaDangKy theo Ngay
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public LCT_NgayKhoaDangKyModel GetByNgay(DateTime Ngay)
        {
            if (Ngay == null) return null;
            var rawKey = string.Concat("GetLCT_NgayKhoaDangKyByNgay_", Ngay);
            var data = GetCacheItem(rawKey) as LCT_NgayKhoaDangKyModel;
            if (data != null) return data;
            data = Api.LoadDetailByDate(Ngay);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách LCT_NgayKhoaDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_NgayKhoaDangKyModel> Get(out int total, BaseSearchModel search = null)
        {
            var rawKey = string.Concat("GetSearch_LCT_NgayKhoaDangKy", EHashMD5.FromObject(search));
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<LCT_NgayKhoaDangKyModel>;
            if (data != null && data.Count() > 0) return data;
            data = Api.LoadList(out total, search);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách LCT_NgayKhoaDangKy
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<LCT_NgayKhoaDangKyModel> GetByMonthAndYear(int month, int year)
        {
            var rawKey = string.Concat("GetSearch_LCT_NgayKhoaDangKy_ByMonthAndYear", month, year);
            var data = GetCacheItem(rawKey) as List<LCT_NgayKhoaDangKyModel>;
            if (data != null && data.Count() > 0) return data;
            data = Api.LoadListByMonthAndYear(month, year);
            AddCacheItem(rawKey, data);
            return data;
        }
    }
}