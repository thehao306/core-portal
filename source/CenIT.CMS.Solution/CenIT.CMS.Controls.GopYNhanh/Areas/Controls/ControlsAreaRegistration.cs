using System.Web.Mvc;

namespace CenIT.CMS.Controls.GopYNhanh.Areas.Controls
{
    public class ControlsAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Controls";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Controls_GopYNhanh_default",
                "Controls/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}
