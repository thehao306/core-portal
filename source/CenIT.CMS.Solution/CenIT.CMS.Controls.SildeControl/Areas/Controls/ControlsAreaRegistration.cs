using System.Web.Mvc;

namespace CenIT.CMS.Controls.SildeControl.Areas.Controls
{
    public class ControlsAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Controls";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Controls_SildeControl_default",
                "Controls/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}