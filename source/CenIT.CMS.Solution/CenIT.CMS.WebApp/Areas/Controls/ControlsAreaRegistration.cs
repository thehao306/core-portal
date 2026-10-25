using System.Web.Mvc;

namespace CenIT.CMS.WebApp.Areas.Controls
{
    public class ControlsAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Controls";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Controls_WebApp_default",
                "Controls/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Areas.Controls.Controllers" }
            );

            context.MapRoute(
                "Controls_WebApp_with_culture",
                "{culture}/Controls/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new { culture = @"vi-vn|en-us" },
                new[] { "CenIT.CMS.WebApp.Areas.Controls.Controllers" }
            );
        }
    }
}
