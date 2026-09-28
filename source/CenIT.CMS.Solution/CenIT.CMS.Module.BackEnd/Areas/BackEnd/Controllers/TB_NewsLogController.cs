using System;
using System.Net;
using System.Net.Sockets;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TB_NewsLogController : AppController
    {
        private readonly QTTBNewsLogCache _logCache;

        public TB_NewsLogController()
        {
            _logCache = new QTTBNewsLogCache();
        }

        #region Danh sách log
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(QTTBMucLucModel model, int newsID)
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _logCache.Get(out total, newsID, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }
        #endregion
    }

    /// <summary>
    /// Class chứa hàm lưu lịch sử thao tác trên bài viết
    /// </summary>
    public class NewsLog
    {
        private readonly QTTBNewsLogCache _logCache;

        public NewsLog()
        {
            _logCache = new QTTBNewsLogCache();
        }
        #region lưu lịch sử thao tác trên bài viết (int NewsID, int IntAction, int IntKetQua)
        /* IntAction: 
         *      1. Them moi
         *      2. Chinh sua
         *      3. Duyet
         *      4. Khong duyet / cho duyet
         * IntKetQua:
         *      > 0: thanh cong
         *      = 0: that bai
         */
        /// <summary>
        /// </summary>
        /// <param name="NewsID"></param>
        /// <param name="IntAction"></param>
        /// <param name="IntKetQua"></param>
        /// <param name="UserName"></param>
        public void AddLog(int NewsID, int IntAction, int IntKetQua, string UserName)
        {
            var model = new QTTBNewsLogModel
            {
                News_ID = NewsID,
                ActionID = IntAction,
                KetQuaID = IntKetQua,
                IPThucHien = GetIPAddress(),
                Username = UserName
            };
            _logCache.Save(model);
        }

        /// <summary>
        /// Hàm lấy địa chỉ IP
        /// </summary>
        /// <returns></returns>
        private string GetIPAddress()
        {
            string ipAddress = string.Empty;
            var hostname = Environment.MachineName;
            var host = Dns.GetHostEntry(hostname);
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    ipAddress = Convert.ToString(ip);
                }
            }
            return ipAddress;
        }
        #endregion
    }
}