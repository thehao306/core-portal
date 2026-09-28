using CenIT.CMS.Module.BackEnd.Cores.Biz.XemLuotTruyCap;
using CenIT.CMS.Module.BackEnd.Cores.Models.XemLuotTruyCap;
using System.ComponentModel;
using TSFramework.Core.Members.Caching;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.XemLuotTruyCap
{
    [DataObject]
    public class LuotTruyCapCache: CacheLayer
    {
        private XemLuotTruyCapBiz _luotTruyCapApi;
        private XemLuotTruyCapBiz Api => _luotTruyCapApi ?? (_luotTruyCapApi = new XemLuotTruyCapBiz());
        protected override string[] MasterCacheKeyArray =>
          new[] { "XemLuotTruyCapCahce", "CENIT.APP.Cache" };

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public LuotTruyCapModel Get()
        {
            var rawKey = string.Concat("XemLuotTruyCap-");

            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as LuotTruyCapModel;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.Get();
            if (data != null) AddCacheItem(rawKey, data);
            return data;
        }

        
        /// <summary>
        /// Lay so luong truy cap hien tai
        /// </summary>
        /// <returns></returns>
        public int getUserOnline()
        {
            var rawKey = "getUserOnline";
            var data = GetCacheItem(rawKey) as LuotTruyCapModel;
            if (data == null)
                return 1;
            else
                return data.HienTai;
        }

        /// <summary>
        /// Cong so luong truy cap hien tai
        /// </summary>
        public void plusCountUserOnline()
        {
            var rawKey = "getUserOnline";
            var luotTruyCap = GetCacheItem(rawKey) as LuotTruyCapModel;

            if (luotTruyCap == null)
            {
                luotTruyCap = new LuotTruyCapModel
                {
                    HienTai = 1
                };
            }
            else
            {
                luotTruyCap.HienTai += 1;
            }

            //Save db trong ngay
            Api.Save();

            AddCacheItem(rawKey, luotTruyCap);
        }

        /// <summary>
        /// Tru so luong nguoi online hien tai
        /// </summary>
        public void subCountUserOnline()
        {
            var rawKey = "getUserOnline";
            var luotTruyCap = GetCacheItem(rawKey) as LuotTruyCapModel;

            if (luotTruyCap == null)
            {
                luotTruyCap = new LuotTruyCapModel
                {
                    HienTai = 0
                };
            }
            else
            {
                luotTruyCap.HienTai -= 1;
            }

            AddCacheItem(rawKey, luotTruyCap);
        }
    }
}