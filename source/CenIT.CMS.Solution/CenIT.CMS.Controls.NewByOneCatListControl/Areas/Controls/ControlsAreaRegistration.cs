using System.Web.Mvc;

namespace CenIT.CMS.Controls.Controllers
{
    public class NewByOneCatListAreaRegistration : AreaRegistration 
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
                "Controls_NewByOneCatList_WithCulture",
                "{culture}/Controls/NewByOneCatList/{action}/{id}",
                new { controller = "NewByOneCatList", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );

            context.MapRoute(
                "Controls_NewByOneCatList_default",
                "Controls/NewByOneCatList/{action}/{id}",
                new { controller = "NewByOneCatList", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}
