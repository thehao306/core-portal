using System.Web.Mvc;

namespace CenIT.CMS.Controls.NewsByCatCodeControl.Areas.Controls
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
                "Controls_NewsByCatCode_default",
                "Controls/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}