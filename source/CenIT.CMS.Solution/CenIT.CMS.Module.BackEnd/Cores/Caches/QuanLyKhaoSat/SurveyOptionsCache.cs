using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyKhaoSat;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyKhaoSat
{
    [DataObject]
    public class SurveyOptionsCache: CacheLayer
    {
        private SurveyOptionsBiz _surveyOptionsApi;
        private SurveyOptionsBiz Api => _surveyOptionsApi ?? (_surveyOptionsApi = new SurveyOptionsBiz());
        protected override string[] MasterCacheKeyArray =>
          new[] { "SurveyOptionsCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SurveyOptionsModel> Get(out int total,int id, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListSurveyOptions-", objectKey+id);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<SurveyOptionsModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total,id, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(SurveyOptionsModel model)
        {
            var Id = Api.Save(model);
            if (Id > 0)
                // Invalidate the cache
                InvalidateCache();
            return Id;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public List<SurveyOptionsModel> GetOptionsByIdSurvey(out int total,int ID)
        {
            var rawKey = string.Concat("SurveyOptionsByID-", ID);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<SurveyOptionsModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetOptionsByIdSurvey(out total, ID);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SurveyOptionsModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("SurveyOptionsByID-", ID);

            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as SurveyOptionsModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(ID);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(SurveyOptionsModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

    }
}