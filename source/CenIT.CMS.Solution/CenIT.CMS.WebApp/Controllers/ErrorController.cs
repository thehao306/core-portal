using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using TSFramework.App.Attributes;

namespace CenIT.CMS.WebApp.Controllers
{
    //[AllowAnyPermission]
    [AllowAnonymous]
    public class ErrorController : AppController
    {
        [AllowAnyPermission]
        public ActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }

        [AllowAnyPermission]
        public ActionResult NotFound()
        {
            Response.StatusCode = 404;
            return View();
        }

        [AllowAnyPermission]
        public ActionResult Error()
        {
            Response.StatusCode = 500;
            return View();
        }

        [AllowAnyPermission]
        public ActionResult Lock()
        {
            Response.StatusCode = 406;
            return View();
        }
    }
}