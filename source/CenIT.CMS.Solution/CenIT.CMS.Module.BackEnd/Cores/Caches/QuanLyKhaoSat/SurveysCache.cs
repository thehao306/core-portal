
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
    public class SurveysCache: CacheLayer
    {
        private SurveysBiz _surveyApi;
        private SurveysBiz Api => _surveyApi ?? (_surveyApi = new SurveysBiz());
        protected override string[] MasterCacheKeyArray =>
          new[] { "SurveyCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SurveyModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);
            var rawKey = string.Concat("ListSurveys-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");

            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var roles = GetCacheItem(rawKey) as List<SurveyModel>;
            if (roles != null) return roles;
            // Item not found in cache - retrieve it and insert it into the cache
            roles = Api.GetList(out total, search);
            AddCacheItem(rawKey, roles);
            AddCacheItem(rawKeyTotal, total);
            return roles;
        }


        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Save(SurveyModel model,string username)
        {
            var Id = Api.Save(model, username);
            if (Id > 0)
                // Invalidate the cache
                InvalidateCache();
            return Id;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public SurveyModel GetById(int ID)
        {
            if (ID < 0) return null;

            var rawKey = string.Concat("SurveyByID-", ID);

            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as SurveyModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetById(ID);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(SurveyModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }
        //lay danh sach tat ca survey 
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SurveyModel> GetAll(out int total)
        {
            var rawKey = string.Concat("ListAllSurveys-");
            total = 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<SurveyModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetAll(out total);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }
        //lay danh sach tat ca survey chua het han
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<SurveyModel> GetToday(out int total)
        {
            var rawKey = string.Concat("ListAllSurveysToday-");
            total = 0;
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<SurveyModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.GetToday(out total);
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }
        [DataObjectMethod(DataObjectMethodType.Update, false)]
        public int? Vote(int id)
        {
            var Id = Api.Vote(id);
            // handle ip 
            return Id;
        }
    }
}