using CenIT.CMS.Module.BackEnd.Cores.Biz;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Models.Gallery;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery
{
    [DataObject]
    public class Media_AlbumCache: CacheLayer
    {
        private Media_AlbumBiz _albumApi;

        private Media_AlbumBiz Api => _albumApi ?? (_albumApi = new Media_AlbumBiz());

        protected override string[] MasterCacheKeyArray =>
            new[] { "AlbumCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Media_AlbumModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListAlbums-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<Media_AlbumModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(Media_AlbumModel model)
        {
            var albumId = Api.Save(model);
            if (albumId > 0)
                // Invalidate the cache
                InvalidateCache();
            return albumId;
        }


        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public Media_AlbumModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("AlbumByID-", ID);

            // See if the item is in the cache
            var album = GetCacheItem(rawKey) as Media_AlbumModel;
            if (album != null) return album;
            // Item not found in cache - retrieve it and insert it into the cache
            album = Api.GetById(ID);
            if (album != null) AddCacheItem(rawKey, album);
            return album;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int Delete(Media_AlbumModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess > 0)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }


        /// <summary>
        /// Tăng lượt view album
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool AddView(int id)
        {
            var isSuccess = Api.AddView(id);
            if (isSuccess) InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lay tat ca album
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Media_AlbumModel> GetAllAlbums()
        {
            const string rawKey = "AllMediaAlbums";
            // See if the item is in the cache
            var albums = GetCacheItem(rawKey) as List<Media_AlbumModel>;
            if (albums != null) return albums;
            // Item not found in cache - retrieve it and insert it into the cache
            int iTotal;
            albums = Api.GetList(out iTotal);
            AddCacheItem(rawKey, albums);

            return albums;
        }

        /// <summary>
        /// Lay tat ca album
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Photo_AlbumModel> GetAll()
        {
            const string rawKey = "AllAlbums";
            // See if the item is in the cache
            var albums = GetCacheItem(rawKey) as List<Photo_AlbumModel>;
            if (albums != null) return albums;
            // Item not found in cache - retrieve it and insert it into the cache
            albums = Api.AlbumPhoto_GetAll();
            AddCacheItem(rawKey, albums);

            return albums;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public Photo_AlbumModel AlbumDetailGetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("AlbumDetaiByID-", ID);

            // See if the item is in the cache
            var album = GetCacheItem(rawKey) as Photo_AlbumModel;
            if (album != null) return album;
            // Item not found in cache - retrieve it and insert it into the cache
            album = Api.AlbumDetailGetById(ID);
            if (album != null) AddCacheItem(rawKey, album);
            return album;
        }


        /// <summary>
        /// Lay tat ca album video
        /// </summary>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QLMVideoGetAllAlbumModel> AlbumVideo_GetAll()
        {
            const string rawKey = "AllAlbumVideos";
            // See if the item is in the cache
            var albums = GetCacheItem(rawKey) as List<QLMVideoGetAllAlbumModel>;
            if (albums != null) return albums;
            // Item not found in cache - retrieve it and insert it into the cache
            albums = Api.AlbumVideo_GetAll();
            AddCacheItem(rawKey, albums);
            return albums;
        }
    }
}