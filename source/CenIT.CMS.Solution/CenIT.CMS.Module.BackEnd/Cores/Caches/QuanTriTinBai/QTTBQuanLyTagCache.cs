using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{
    public class QTTBQuanLyTagCache : CacheLayer
    {
        private QTTBQuanLyTagBiz _tagAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBTagsCache"
        };

        private QTTBQuanLyTagBiz Api => _tagAPI ?? (_tagAPI = new QTTBQuanLyTagBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách tag theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBQuanLyTagModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListQTTBTags-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var tags = GetCacheItem(rawKey) as List<QTTBQuanLyTagModel>;
            if (tags != null) return tags;
            // Item not found in cache - retrieve it and insert it into the cache
            tags = Api.GetList(out total, search);
            if (tags == null) return null;
            AddCacheItem(rawKey, tags);
            AddCacheItem(rawKeyTotal, total);
            return tags;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tag theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QTTBQuanLyTagModel GetById(int Tags_ID)
        {
            if (Tags_ID < 0) return null;

            var rawKey = string.Concat("TagsID-", Tags_ID);

            // See if the item is in the cache
            var tag = GetCacheItem(rawKey) as QTTBQuanLyTagModel;
            if (tag != null) return tag;
            // Item not found in cache - retrieve it and insert it into the cache
            tag = Api.GetById(Tags_ID);
            AddCacheItem(rawKey, tag);

            return tag;
        }

        /// <summary>
        /// Lưu thông tin tag
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QTTBQuanLyTagModel model, string User)
        {
            var tagId = Api.Save(model, User);
            // Invalidate the cache
            InvalidateCache();
            return tagId;
        }

        /// <summary>
        /// Xóa tag
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QTTBQuanLyTagModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                InvalidateCache();
            return isSuccess;
        }


        /// <summary>
        /// Lấy tất cả Tag
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBQuanLyTagModel> GetAll()
        {
            const string rawKey = "AllTags";
            // See if the item is in the cache
            var AllTags = GetCacheItem(rawKey) as List<QTTBQuanLyTagModel>;
            if (AllTags != null) return AllTags;
            // Item not found in cache - retrieve it and insert it into the cache
            AllTags = Api.GetAll();
            AddCacheItem(rawKey, AllTags);
            return AllTags;
        }
    }
}