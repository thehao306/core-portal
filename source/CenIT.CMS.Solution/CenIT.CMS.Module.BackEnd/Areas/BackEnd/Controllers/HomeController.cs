using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Home;
using System;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class HomeController : AppController
    {
        private readonly DashboardBiz dashBiz = new DashboardBiz();

        // GET: BackEnd/Home
        // [ATTT] Dashboard mở cho mọi user đã đăng nhập (không gắn [ActionType]
        // sẽ bị fail-closed chặn nhầm). Vẫn yêu cầu đăng nhập qua [CustomAuthenticate].
        [AllowAnyPermission]
        [HttpGet]
        public ActionResult Index()
        {
            var model = new DashboardModel();
            model.MenuGroups = GetUserMenuTree() ?? new System.Collections.Generic.List<CenIT.CMS.Module.BackEnd.Cores.Models.Sys.SysMenuViewModel>();
            return View(model);
        }

        // Dashboard
        // [ATTT] AJAX nạp số liệu cho dashboard -> mở như trang Index.
        [AllowAnyPermission]
        [HttpGet]
        [ValidateInput(false)]
        public ActionResult GetStatictis(string forMonth)
        {
            DashboardModel model = new DashboardModel();
            DateTime parsedDate;
            if (!DateTime.TryParse(forMonth, out parsedDate))
            {
                parsedDate = DateTime.Now;
            }
            model.Thang = parsedDate;
            model.DateStart = model.Thang;
            model.DateEnd = model.Thang.AddMonths(1).AddDays(-1);
            model.Writer = "";
            model.ListAuthors = dashBiz.GetTK_Author_CalMoney(model);
            model.ListCategorys = dashBiz.GetTK_Category_CalNews(model);
            model.ListLoaiVanBans = dashBiz.GetTK_LoaiVanBan_CalVanBans(model);
            return PartialView("_Dashboard", model);
        }

    }
}
