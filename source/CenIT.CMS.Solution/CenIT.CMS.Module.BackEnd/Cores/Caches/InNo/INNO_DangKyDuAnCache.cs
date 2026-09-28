using CenIT.CMS.Module.BackEnd.Cores.Biz.InNo;
using CenIT.CMS.Module.BackEnd.Cores.Models.InNo;
using System.ComponentModel;
using TSFramework.Core.Members.Caching;

namespace CenIT.CMS.Module.BackEnd.Cores.Caches.InNo
{
    public class INNO_DangKyDuAnCache : CacheLayer
    {
        private INNO_DangKyDuAnBiz _newsAPI;

        protected override string[] MasterCacheKeyArray => new[]
        {
            "INNO_DangKyDuAnCache"
        };

        private INNO_DangKyDuAnBiz Api => _newsAPI ?? (_newsAPI = new INNO_DangKyDuAnBiz());

        /// <summary>
        ///  Lấy toàn bộ danh sách tác giả theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="INNO_DangKyDuAnSearchMdoel"></param>
        /// <returns></returns>
       

        /// <summary>
        /// Lưu thông tin bai viet
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public int Save(INNO_DangKyDuAnModel model, string Username)
        {
            var newsID = Api.Save(model, Username);
            // Invalidate the cache
            if (newsID > 0)
            {
                InvalidateCache();
            }

            return newsID;
        }

    }
}