using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuLink;

namespace CenIT.CMS.Controls.Controllers
{
    [AllowAnonymous]
    public class MenuLienKetController : AppController
    {
        private readonly MenuLinkBiz _linkBiz;
        //private readonly MenuLinkCache _linkCache;

        public MenuLienKetController()
        {
            _linkBiz = new MenuLinkBiz();
            //_linkCache = new MenuLinkCache();
        }

        [OutputCache(Duration = 60)]
        public ActionResult Index()
        {
            var lstLinks = _linkBiz.GetAll();
            return PartialView("Index", lstLinks);
        }
    }
}