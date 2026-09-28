using CenIT.CMS.Module.BackEnd.Cores.Biz.Question;
using CenIT.CMS.Module.BackEnd.Cores.Models.Question;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Question
{
    public class QA_QuestionsCache : CacheLayer
    {
        private QA_QuestionsBiz _thongBaoApi;
        protected override string[] MasterCacheKeyArray => new[]
        {
            "QA_QuestionsCache"
        };

        private QA_QuestionsBiz Api => _thongBaoApi ?? (_thongBaoApi = new QA_QuestionsBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QA_QuestionsModel> Get(out int total, QA_QuestionsSearchModel m, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListThongBaos-", objectKey, EHashMD5.FromObject(m));
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<QA_QuestionsModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.LoadList(out total, m, search);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            AddCacheItem(rawKeyTotal, total);
            return data;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QA_QuestionsModel> GetFE(string lang)
        {
            var rawKey = string.Concat("GetFE", lang);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<QA_QuestionsModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetFE(lang);
            if (data == null) return null;
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lấy thông tin chi tiết thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QA_QuestionsModel GetById(Guid id)
        {
            if (id == null) return null;
            var rawKey = string.Concat("ThongBaoByID-", id);
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as QA_QuestionsModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(id);
            AddCacheItem(rawKey, data);
            return data;
        }

        /// <summary>
        /// Lưu thông tin thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QA_QuestionsModel model, string Username)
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
        public bool Delete(QA_QuestionsModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }
    }
}