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
    public class QTTBRSSCache : CacheLayer
    {
        private QTTBQuanLyRSSBiz _rssAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBRSSsCache"
        };

        private QTTBQuanLyRSSBiz Api => _rssAPI ?? (_rssAPI = new QTTBQuanLyRSSBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách RSS theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBQuanLyRSSModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListRSSs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var RSSs = GetCacheItem(rawKey) as List<QTTBQuanLyRSSModel>;
            if (RSSs != null) return RSSs;
            // Item not found in cache - retrieve it and insert it into the cache
            RSSs = Api.GetList(out total, search);
            if (RSSs == null) return null;
            AddCacheItem(rawKey, RSSs);
            AddCacheItem(rawKeyTotal, total);
            return RSSs;
        }

        /// <summary>
        /// Lưu thông tin RSS
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(QTTBQuanLyRSSModel model, string User)
        {
            var rssId = Api.Save(model, User);
            // Invalidate the cache
            InvalidateCache();
            return rssId;
        }

        /// <summary>
        /// Lấy thông tin chi tiết RSS theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QTTBQuanLyRSSModel GetById(int rssId)
        {
            if (rssId < 0) return null;

            var rawKey = string.Concat("RSSByID-", rssId);

            // See if the item is in the cache
            var rss = GetCacheItem(rawKey) as QTTBQuanLyRSSModel;
            if (rss != null) return rss;
            // Item not found in cache - retrieve it and insert it into the cache
            rss = Api.GetById(rssId);
            AddCacheItem(rawKey, rss);

            return rss;
        }

        /// <summary>
        /// Xóa RSS
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QTTBQuanLyRSSModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lấy danh sach tin bài theo thể loại id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetNews_byCategoryId(string Id)
        {
            if (Id == null) return null;

            var rawKey = string.Concat("RssByCategoryID-", Id);

            // See if the item is in the cache
            var user = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (user != null) return user;
            // Item not found in cache - retrieve it and insert it into the cache
            user = Api.GetNews_byCategoryId(Id);
            AddCacheItem(rawKey, user);

            return user;
        }


        /// <summary>
        /// lấy ds tin bài thuộc bằng chuyên mục cha truyên vao 
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<QTTBNewsModel> GetAllNews_byCategoryIdParennt(string Id)
        {
            if (Id == null) return null;

            var rawKey = string.Concat("Rss_AllNews_ByCategoryID-", Id);

            // See if the item is in the cache
            var news = GetCacheItem(rawKey) as List<QTTBNewsModel>;
            if (news != null) return news;
            // Item not found in cache - retrieve it and insert it into the cache
            news = Api.GetAllNews_byCategoryIdParennt(Id);
            AddCacheItem(rawKey, news);
            return news;
        }
    }
}