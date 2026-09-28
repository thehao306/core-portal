using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Home;
using System;
using System.Web.Mvc;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class HomeController : AppController
    {
        private readonly DashboardBiz dashBiz = new DashboardBiz();

        // GET: BackEnd/Home
        [HttpGet]
        public ActionResult Index()
        {
            var model = new DashboardModel();
            return View(model);
        }

        // Dashboard
        [HttpGet]
        public ActionResult GetStatictis(string forMonth)
        {
            DashboardModel model = new DashboardModel();
            model.Thang = DateTime.Parse(forMonth);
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
