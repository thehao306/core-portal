using System.Web.Mvc;

namespace CenIT.CMS.Controls.Controllers
{
    public class NewByOneCatV2AreaRegistration : AreaRegistration 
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
                "Controls_NewByOneCatV2_WithCulture",
                "{culture}/Controls/NewByOneCatV2/{action}/{id}",
                new { controller = "NewByOneCatV2", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );

            context.MapRoute(
                "Controls_NewByOneCatV2_default",
                "Controls/NewByOneCatV2/{action}/{id}",
                new { controller = "NewByOneCatV2", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}
