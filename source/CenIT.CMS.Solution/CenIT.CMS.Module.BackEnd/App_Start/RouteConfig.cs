using System.Web.Mvc;
using System.Web.Routing;

namespace CenIT.CMS.Module.BackEnd
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "News",
                url: "Post/{catID}/{id}",
                defaults: new { controller = "DetailNews", action = "Index", catID = UrlParameter.Optional, id = UrlParameter.Optional }
            );
        }
    }
}
