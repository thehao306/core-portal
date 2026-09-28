using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Controllers
{
    public class NotificationController : AppController
    {
        // GET: Notification
        //[ChildActionOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return PartialView("Index");
        }
    }
}