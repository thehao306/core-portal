using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class SysToolController : AppController
    {
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ClearCache(string returnUrl = "")
        {
            HttpRuntime.UnloadAppDomain();
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
    }
}