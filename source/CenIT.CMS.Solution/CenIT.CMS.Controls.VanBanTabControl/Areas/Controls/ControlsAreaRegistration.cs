using System.Web.Mvc;

namespace CenIT.CMS.Controls.VanBanTabControl.Areas.Controls
{
    public class ControlsAreaRegistration : AreaRegistration 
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
                "Controls_VanBanTab_WithCulture",
                "{culture}/Controls/VanBanTab/{action}/{id}",
                new { controller = "VanBanTab", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );

            context.MapRoute(
                "Controls_VanBanTab_default",
                "Controls/VanBanTab/{action}/{id}",
                new { controller = "VanBanTab", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}
