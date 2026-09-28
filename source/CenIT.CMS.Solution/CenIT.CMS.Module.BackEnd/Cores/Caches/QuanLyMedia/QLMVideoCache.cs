using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyMedia
{
    [DataObject]
    public class QLMVideoCache : CacheLayer
    {
        private QlMVideoBiz _videosApi;

        private QlMVideoBiz Api => _videosApi ?? (_videosApi = new QlMVideoBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "QLMVideoCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLMVideoModel> Get(out int total, BaseSearchModel search = null, int albumID = 0)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("Listvideos-", objectKey, albumID);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var videos = GetCacheItem(rawKey) as List<QLMVideoModel>;
            if (videos != null) return videos;
            // Item not found in cache - retrieve it and insert it into the cache
            videos = Api.Get(out total, search, albumID);
            AddCacheItem(rawKey, videos);
            AddCacheItem(rawKeyTotal, total);
            return videos;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(QLMVideoModel model, string user)
        {
            var linhVucId = Api.Save(model, user);
            if (linhVucId > 0)
                // Invalidate the cache
                InvalidateCache();
            return linhVucId;
        }
        
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public QLMVideoModel GetById(int id)
        {
            if (id < 0) return null;
            var objectKey = EHashMD5.FromObject(id);

            var rawKey = string.Concat("VideoByID-", objectKey);

            // See if the item is in the cache
            var linhvuc = GetCacheItem(rawKey) as QLMVideoModel;
            if (linhvuc != null) return linhvuc;
            // Item not found in cache - retrieve it and insert it into the cache
            linhvuc = Api.GetById(id);
            if (linhvuc != null) AddCacheItem(rawKey, linhvuc);
            return linhvuc;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(QLMVideoModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLMVideoModel> GetByAlbumID(int id)
        {
            var rawKey =String.Concat("AllVideoById-",id) ;
            // See if the item is in the cache
            var allVideoById = GetCacheItem(rawKey) as List<QLMVideoModel>;
            if (allVideoById != null) return allVideoById;
            // Item not found in cache - retrieve it and insert it into the cache
            allVideoById = Api.GetByAlbumID(id);
            AddCacheItem(rawKey, allVideoById);
            return allVideoById;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? UpViewVideo(int id)
        {
            var linhVucId = Api.UpViewVideo(id);
            if (linhVucId > 0)
                // Invalidate the cache
                InvalidateCache();
            return linhVucId;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLMVideoByAlbumModel> GetVideoByAlbum(int albumID, int displayNumber)
        {
            var rawKey = $"AllVideosByAlbum-{albumID}-{displayNumber}";
            // See if the item is in the cache
            var videosViaAlbum = GetCacheItem(rawKey) as List<QLMVideoByAlbumModel>;
            if (videosViaAlbum != null) return videosViaAlbum;
            // Item not found in cache - retrieve it and insert it into the cache
            videosViaAlbum = Api.GetVideoByAlbum(albumID, displayNumber);
            AddCacheItem(rawKey, videosViaAlbum);
            return videosViaAlbum;
        }
        
    }
}