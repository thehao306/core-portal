using System.Web.Mvc;

namespace CenIT.CMS.Controls.ThongBaoSlideControl.Areas.Controls
{
    public class ControlsAreaRegistration : AreaRegistration 
    {
        public override string AreaName => "Controls";

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Controls_ThongBaoSlide_default",
                "Controls/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}