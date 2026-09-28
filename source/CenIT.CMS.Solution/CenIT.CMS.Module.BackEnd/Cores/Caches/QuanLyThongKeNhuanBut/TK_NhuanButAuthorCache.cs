
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.ComponentModel;
using TSFramework.Core.Members.Caching;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyThongKeNhuanBut
{
    public class TK_NhuanButAuthorCache: CacheLayer
    {
        private QTTBTacGiaBiz _authorApi;
        private QTTBTacGiaBiz Api => _authorApi ?? (_authorApi = new QTTBTacGiaBiz());
        //Get list author
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<QTTBTacGiaModel> Get(out int total)
        {
            total = 0;
            string rawKey = "AllAuthors";
            // See if the item is in the cache
            var data = GetCacheItem(rawKey) as List<QTTBTacGiaModel>;
            if (data != null) return data;
            // Item not found in cache - retrieve it and insert it into the cache
            data = Api.TacGiaGetMoney();
            AddCacheItem(rawKey, data);
            return data;
        }
    }
}