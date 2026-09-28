using CenIT.CMS.Module.BackEnd.Cores.Biz;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches
{
    [DataObject]
    public class Media_PictureCache : CacheLayer
    {
        private Media_PictureBiz _api;
        private Media_PictureBiz Api => _api ?? (_api = new Media_PictureBiz());
        protected override string[] MasterCacheKeyArray => new[] { "PictureCache", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public Media_PictureModel GetById(int ID)
        {
            if (ID < 0) return null;
            var rawKey = string.Concat("Picture", "GetById-", ID);
            var item = GetCacheItem(rawKey) as Media_PictureModel;
            if (item != null) return item;
            item = Api.GetById(ID);
            if (item != null) AddCacheItem(rawKey, item);
            return item;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<Media_PictureModel> Get(int Album_ID, out int total, BaseSearchModel search = null)
        {
            if (search == null)
            {
                search = new BaseSearchModel() { Order = "0", OrderDir = "DESC" }; // mặc định sắp xếp theo Picture_ID mới nhất
            }
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("Picture", "Get-", objectKey);
            rawKey += string.Concat("-Album_ID-", Album_ID);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            var lst = GetCacheItem(rawKey) as List<Media_PictureModel>;
            if (lst != null) return lst;
            lst = Api.GetList(Album_ID, out total, search);
            AddCacheItem(rawKey, lst);
            AddCacheItem(rawKeyTotal, total);
            return lst;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(Media_PictureModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess) InvalidateCache();
            return isSuccess;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int Update(Media_PictureModel model)
        {
            var id = Api.Update(model);
            if (id > 0) InvalidateCache();
            return id;
        }

        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int SaveList(DataTable Picture_tb, string TitlePicture, string User)
        {
            var ret = Api.SaveList(Picture_tb, TitlePicture, User);
            if (ret > 0) InvalidateCache();
            return ret;
        }

        /// <summary>
        /// Tăng lượt view hình ảnh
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


    }
}