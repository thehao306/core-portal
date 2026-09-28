/*
using System.ComponentModel;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using TSFramework.Core.Members.Caching;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai
{

    [DataObject]
    public class QTTBDangKyNhanTinCache : CacheLayer
    {
        private QTTBDangKyNhanTinBiz _dangkynhantinAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "QTTBDangKyNhanTinCache"
        };

        private QTTBDangKyNhanTinBiz Api => _dangkynhantinAPI ?? (_dangkynhantinAPI = new QTTBDangKyNhanTinBiz());

        /// <summary>
        /// Lưu thông tin tác giả
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int? Save(string email)
        {
            var registerId = Api.Save(email);
            // Invalidate the cache
            InvalidateCache();
            return registerId;
        }

        /// <summary>
        /// Xóa tác giả
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Delete, false)]
        public int? Delete(string email)
        {
            var isSuccess = Api.Delete(email);
            InvalidateCache();
            return isSuccess;
        }

    }
}
*/