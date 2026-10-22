using CenIT.CMS.Controls.LuotTruyCapControl.Areas.Controls.Model;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.XemLuotTruyCap;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Transports;
using System.Web.Mvc;
using TSFramework.App.Processors;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class LuotTruyCapController : AppController
    {
        private readonly LuotTruyCapCache _luotTruyCapCache;
        // GET: Controls/LuotTruyCap
        public LuotTruyCapController()
        {
            _luotTruyCapCache = new LuotTruyCapCache();
        }
        public ActionResult Index()
        {
            //Lay thong tin nguoi truy cap website Trong Ngay, Thang, Tat Ca
            var currentConfigLuotTruyCap = new LuotTruyCapConfigModel
            {
                data = _luotTruyCapCache.Get(),
                //currentConfigLuotTruyCap.DangTruyCap = soluongOnlineHienTai;
                //var soluongOnlineHienTai = _luotTruyCapCache.getUserOnline();
                //Lay thong tin nguoi dang truy cap
                DangTruyCap = AppProcessor.Notifider.UsersOnline()
                //DangTruyCap = GlobalHost.DependencyResolver.Resolve<ITransportHeartbeat>().GetConnections().Count
            };

            return PartialView(currentConfigLuotTruyCap);
        }
    }
}