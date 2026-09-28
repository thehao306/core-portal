using System.Collections.Generic;
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerHTML;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerHTML;
using TSFramework.App.Models;
using TSFramework.Core.Members.Caching;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerHTML
{
    [DataObject]
    public class ManagerHTMLCache : CacheLayer
    {
        private ManagerHTMLBiz _htmlAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "ManagerHTMLsCache"
        };

        private ManagerHTMLBiz Api => _htmlAPI ?? (_htmlAPI = new ManagerHTMLBiz());

        /// <summary>
        /// Lấy toàn bộ danh sách nội dung HTML theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<ManagerHTMLModel> Get(out int total, BaseSearchModel search = null)
        {
            var objectKey = EHashMD5.FromObject(search);

            var rawKey = string.Concat("ListManagerHTMLs-", objectKey);
            var rawKeyTotal = string.Concat(rawKey, "-Total");
            total = 0;
            var cacheTotal = (int?)GetCacheItem(rawKeyTotal);
            total = cacheTotal ?? 0;
            // See if the item is in the cache
            var htmls = GetCacheItem(rawKey) as List<ManagerHTMLModel>;
            if (htmls != null) return htmls;
            // Item not found in cache - retrieve it and insert it into the cache
            htmls = Api.GetList(out total, search);
            if (htmls == null) return null;
            AddCacheItem(rawKey, htmls);
            AddCacheItem(rawKeyTotal, total);
            return htmls;
        }

        /// <summary>
        /// Lấy thông tin chi tiết nội dung HTML theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public ManagerHTMLModel GetById(int htmlId)
        {
            if (htmlId < 0) return null;

            var rawKey = string.Concat("htmlID-", htmlId);

            // See if the item is in the cache
            var html = GetCacheItem(rawKey) as ManagerHTMLModel;
            if (html != null) return html;
            // Item not found in cache - retrieve it and insert it into the cache
            html = Api.GetById(htmlId);
            AddCacheItem(rawKey, html);

            return html;
        }

        /// <summary>
        /// Lấy thông tin chi tiết nội dung HTML theo keyHTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public ManagerHTMLModel GetByKey(string keyHTML)
        {
            if (keyHTML == null) return null;

            var rawKey = string.Concat("Module_HTML_GetByKey-", keyHTML);

            // See if the item is in the cache
            var key = GetCacheItem(rawKey) as ManagerHTMLModel;
            if (key != null) return key;
            // Item not found in cache - retrieve it and insert it into the cache
            key = Api.GetByKey(keyHTML);
            AddCacheItem(rawKey, key);

            return key;
        }

        /// <summary>
        /// Lưu thông tin nội dung HTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(ManagerHTMLModel model, string User)
        {
            var htmlId = Api.Save(model, User);
            // Invalidate the cache
            InvalidateCache();
            return htmlId;
        }

        /// <summary>
        /// Xóa nội dung HTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public bool Delete(ManagerHTMLModel model)
        {
            var isSuccess = Api.Delete(model);
            if (isSuccess)
                // Invalidate the cache
                InvalidateCache();
            return isSuccess;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách KeyHTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public List<ManagerHTMLModel> GetAllKeyHTML()
        {
            const string rawKey = "Module_HTML_GetAllKey";
            // See if the item is in the cache
            var lst = GetCacheItem(rawKey) as List<ManagerHTMLModel>;
            if (lst != null) return lst;
            // Item not found in cache - retrieve it and insert it into the cache
            lst = Api.GetAllKeyHTML();
            AddCacheItem(rawKey, lst);
            return lst;
        }
    }
}