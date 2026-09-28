using CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;


namespace CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa
{
    public class DSVH_DangKyThamQuanCache : CacheLayer
    {
        private DSVH_DangKyThamQuanBiz _DSVH_DangKyThamQuanApi;
        protected override string[] MasterCacheKeyArray => new[] { "DSVH_DangKyThamQuanCache", "CENIT.APP.Cache" };

        private DSVH_DangKyThamQuanBiz Api => _DSVH_DangKyThamQuanApi ?? (_DSVH_DangKyThamQuanApi = new DSVH_DangKyThamQuanBiz());
        /// <summary>
        /// Xóa theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(DSVH_DangKyThamQuanModel model, string username)
        {
            var isDeleted = Api.Delete(model, username);
            if (isDeleted > 0) InvalidateCache();
            return isDeleted;
        }

        /// <summary>
        /// Lưu thông tin DSVH_DangKyThamQuan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(DSVH_DangKyThamQuanModel model, string username)
        {
            var isSaved = Api.Save(model, username);
            if (isSaved > 0) InvalidateCache();
            return isSaved;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_DangKyThamQuan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_DangKyThamQuanModel> GetAll(bool? status)
        {
            var rawKey = string.Concat("GetAllDSVH_DangKyThamQuan", status);
            var data = GetCacheItem(rawKey) as List<DSVH_DangKyThamQuanModel>;
            if (data != null) return data;
            data = Api.GetAll(status);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy thông tinDSVH_DangKyThamQuan theo ID
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public DSVH_DangKyThamQuanModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("GetDSVH_DangKyThamQuanByID_", ID);
            var data = GetCacheItem(rawKey) as DSVH_DangKyThamQuanModel;
            if (data != null) return data;
            data = Api.LoadDetail(ID);
            AddCacheItem(rawKey, data); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_DangKyThamQuan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_DangKyThamQuanModel> Get(out int total, bool? status, BaseSearchModel search = null)
        {
            var rawKey = string.Concat("GetSearch_DSVH_DangKyThamQuan", EHashMD5.FromObject(search), status);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal); total = cacheTotal ?? 0;
            var data = GetCacheItem(rawKey) as List<DSVH_DangKyThamQuanModel>;
            if (data != null) return data;
            data = Api.LoadList(out total, search, status);
            AddCacheItem(rawKey, data); AddCacheItem(rawKeyTotal, total); return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_DangKyThamQuan
        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public DSVH_DangKyThamQuanModel GetSoLuongDaDangKy(DateTime NgayDangKy)
        {
            var data = Api.GetSoLuongDaDangKy(NgayDangKy);
            return data;
        }
        /// <summary>
        /// Lấy thông tinDSVH_DangKyThamQuan theo ID ra model Article

        /// </summary>
        /// <returns>Kết quả thực hiện</returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Approve(DSVH_DangKyThamQuanModel model, int maximum, string username)
        {
            var result = Api.Approve(model, maximum, username);
            if (result > 0) InvalidateCache();
            return result;
        }
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<DSVH_DangKyThamQuanModel> GetDSByMonthAndYear(int month, int year)
        {
            var rawKey = string.Concat("ListDSByMonthAndYear" , year, month);
            // See if the item is in the cache
            var lhds = GetCacheItem(rawKey) as List<DSVH_DangKyThamQuanModel>;
            if (lhds != null) return lhds;
            // Item not found in cache - retrieve it and insert it into the cache
            lhds = Api.GetList(month, year);
            if (lhds == null) return null;
            AddCacheItem(rawKey, lhds);

            return lhds;
        }
    }
}
