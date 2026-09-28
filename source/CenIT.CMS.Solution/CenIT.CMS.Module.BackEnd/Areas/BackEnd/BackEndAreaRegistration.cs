using System.Web.Mvc;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd
{
    public class BackEndAreaRegistration : AreaRegistration 
    {
        public override string AreaName => "BackEnd";

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                name: "News",
                url: "BackEnd/DetailNews/{catID}/{id}",
                defaults: new { controller = "DetailNews", action = "Index", catID = UrlParameter.Optional, id = UrlParameter.Optional }
            );

            context.MapRoute(
                "BackEnd_default",
                "BackEnd/{controller}/{action}/{id}",
                new { area = "BackEnd", controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers" }
            );
        }
    }
}