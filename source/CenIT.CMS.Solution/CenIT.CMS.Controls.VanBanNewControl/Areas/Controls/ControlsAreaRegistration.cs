using System.Web.Mvc;

namespace CenIT.CMS.Controls.Controllers
{
    public class VanBanNewAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Controls";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Controls_VanBanNew_WithCulture",
                "{culture}/Controls/VanBanNew/{action}/{id}",
                new { controller = "VanBanNew", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );

            context.MapRoute(
                "Controls_VanBanNew_default",
                "Controls/VanBanNew/{action}/{id}",
                new { controller = "VanBanNew", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}