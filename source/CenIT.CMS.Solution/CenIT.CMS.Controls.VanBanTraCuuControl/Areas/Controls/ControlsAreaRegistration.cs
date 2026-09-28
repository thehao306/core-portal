using System.Web.Mvc;

namespace CenIT.CMS.Controls.VanBanTraCuuControl.Areas.Controls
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
                "Controls_VanBanTraCuu_WithCulture",
                "{culture}/Controls/VanBanTraCuu/{action}/{id}",
                new { controller = "VanBanTraCuu", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );

            context.MapRoute(
                "Controls_VanBanTraCuu_default",
                "Controls/VanBanTraCuu/{action}/{id}",
                new { controller = "VanBanTraCuu", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}
