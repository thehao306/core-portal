using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{
    [DataObject]
    public class QTTBTacGiaCache : CacheLayer
    {
        private QTTBTacGiaBiz _tacgiaAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBTacGiasCache"
        };

        private QTTBTacGiaBiz Api => _tacgiaAPI ?? (_tacgiaAPI = new QTTBTacGiaBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách tác giả theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBTacGiaModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListTacGias-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var tacGias = GetCacheItem(rawKey) as List<QTTBTacGiaModel>;
            if (tacGias != null) return tacGias;
            // Item not found in cache - retrieve it and insert it into the cache
            tacGias = Api.GetList(out total, search);
            if (tacGias == null) return null;
            AddCacheItem(rawKey, tacGias);
            AddCacheItem(rawKeyTotal, total);

            return tacGias;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tác giả theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QTTBTacGiaModel GetById(int TacGia_ID)
        {
            if (TacGia_ID < 0) return null;

            var rawKey = string.Concat("TacGiaByID-", TacGia_ID);

            // See if the item is in the cache
            var tacgia = GetCacheItem(rawKey) as QTTBTacGiaModel;
            if (tacgia != null) return tacgia;
            // Item not found in cache - retrieve it and insert it into the cache
            tacgia = Api.GetById(TacGia_ID);
            AddCacheItem(rawKey, tacgia);

            return tacgia;
        }

        /// <summary>
        /// Lưu thông tin tác giả
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QTTBTacGiaModel model)
        {
            var tacgiaId = Api.Save(model);
            // Invalidate the cache
            InvalidateCache();
            return tacgiaId;
        }

        /// <summary>
        /// Xóa tác giả
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QTTBTacGiaModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lay tat ca tac gia nhuan but
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBTacGiaModel> TacGiaGetMoney()
        {
            const string rawKey = "AllTacGiaNhuanButs";
            // See if the item is in the cache
            var AllTacGias = GetCacheItem(rawKey) as List<QTTBTacGiaModel>;
            if (AllTacGias != null) return AllTacGias;
            // Item not found in cache - retrieve it and insert it into the cache
            AllTacGias = Api.TacGiaGetMoney();
            AddCacheItem(rawKey, AllTacGias);
            return AllTacGias;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBTacGiaModel> TacGiaIsNotLock()
        {
            const string rawKey = "AllTacGiaIsNotLocks";
            // See if the item is in the cache
            var AllTacGiaIsNotLocks = GetCacheItem(rawKey) as List<QTTBTacGiaModel>;
            if (AllTacGiaIsNotLocks != null) return AllTacGiaIsNotLocks;
            // Item not found in cache - retrieve it and insert it into the cache
            AllTacGiaIsNotLocks = Api.TacGiaIsNotLock();
            AddCacheItem(rawKey, AllTacGiaIsNotLocks);
            return AllTacGiaIsNotLocks;
        }
    }
}