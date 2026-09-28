using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongBao;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyThongBao
{
    public class QLTBThongBaoFileCache : CacheLayer
    {
        private QLTBThongBaoFileBiz _thongBaoApi;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QLTBThongBaoFileCache"
        };

        private QLTBThongBaoFileBiz Api => _thongBaoApi ?? (_thongBaoApi = new QLTBThongBaoFileBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách file thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLTBThongBaoFileModel> Get(int thongBaoId, out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListFileThongBaos-", objectKey, "-", thongBaoId);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<QLTBThongBaoFileModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetList(thongBaoId, out total, search);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            AddCacheItem(rawKeyTotal, total);
            return data;
        }

        /// <summary>
        /// Lấy thông tin chi tiết file thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QLTBThongBaoFileModel GetById(int id)
        {
            if (id < 0) return null;
            var rawKey = string.Concat("FileThongBaoByID-", id);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as QLTBThongBaoFileModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(id);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lấy thông tin chi tiết file thông báo theo id thong bao
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QLTBThongBaoFileModel> GetByIDThongBao(int id)
        {
            if (id < 0) return null;
            var rawKey = string.Concat("FileThongBaoByThongBaoID-", id);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<QLTBThongBaoFileModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetByIDThongBao(id);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lưu thông tin file thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int SaveList(DataTable FileUpload_tb)
        {
            var id = Api.SaveList(FileUpload_tb);
            if (id > 0) InvalidateCache();
            return id;
        }

        /// <summary>
        /// Xóa file thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QLTBThongBaoFileModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }
    }
}