using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongBao;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyThongBao
{
    public class QLTBThongBaoCache : CacheLayer
    {
        private QLTBThongBaoBiz _thongBaoApi;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QLTBThongBaoCache"
        };

        private QLTBThongBaoBiz Api => _thongBaoApi ?? (_thongBaoApi = new QLTBThongBaoBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLTBThongBaoModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListThongBaos-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<QLTBThongBaoModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetList(out total, search);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            AddCacheItem(rawKeyTotal, total);
            return data;
        }

        /// <summary>
        /// Lấy thông tin chi tiết thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QLTBThongBaoModel GetById(int id)
        {
            if (id < 0) return null;
            var rawKey = string.Concat("ThongBaoByID-", id);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as QLTBThongBaoModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(id);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lấy tất cả chi tiết thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLTBThongBaoModel> GetAll()
        {
            const string rawKey = "GetAllThongBao";
            // See if the item is in the cache
            var allTB = GetCacheItem(rawKey) as List<QLTBThongBaoModel>;
            if (allTB != null) return allTB;
            // Item not found in cache - retrieve it and insert it into the cache
            allTB = Api.GetAll();
            AddCacheItem(rawKey, allTB);
            return allTB;
        }

        /// <summary>
        /// Lấy tất cả chi tiết thông báo và tin liên quan
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLTBThongBaoModel> GetByIDView(int id)
        {
            var rawKey = String.Concat("GetByIDView-",id);
            // See if the item is in the cache
            var allTB = GetCacheItem(rawKey) as List<QLTBThongBaoModel>;
            if (allTB != null) return allTB;
            // Item not found in cache - retrieve it and insert it into the cache
            allTB = Api.GetByIDView(id);
            AddCacheItem(rawKey, allTB);
            return allTB;
        }

        /// <summary>
        /// Lưu thông tin thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QLTBThongBaoModel model, string Username)
        {
            var dataId = Api.Save(model, Username);
            // Invalidate the cache
            InvalidateCache();
            return dataId;
        }

        /// <summary>
        /// Xóa thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QLTBThongBaoModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }
    }
}