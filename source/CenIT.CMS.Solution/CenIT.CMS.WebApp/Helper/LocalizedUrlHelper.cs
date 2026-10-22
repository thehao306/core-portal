using System.Threading;
using System.Web.Mvc;
using System.Web.Routing;

namespace CenIT.CMS.WebApp.Helper
{
    public static class LocalizedUrlHelper
    {
        public static string LAction(this UrlHelper url, string action, string controller, object routeValues = null)
        {
            // Ưu tiên lấy culture từ RouteData của request hiện tại (đã parse từ URL)
            // Fallback về thread culture nếu không có (vd: request không có culture prefix)
            var culture = url.RequestContext.RouteData.Values["culture"]?.ToString()
                          ?? Thread.CurrentThread.CurrentUICulture.Name.ToLower();

            var dict = new RouteValueDictionary(routeValues ?? new { });
            dict["culture"] = culture;
            dict["controller"] = controller;
            dict["action"] = action;
            if (!dict.ContainsKey("area"))
            {
                dict["area"] = "Controls";
            }

            // Dùng tên route cụ thể, fallback tuần tự
            var result = url.RouteUrl("ControlsWithCulture_Unified", dict)
                         ?? url.RouteUrl("Controls_WebApp_with_culture", dict)
                         ?? url.RouteUrl("ControlsWithCulture", dict)
                         ?? url.Action(action, controller, dict);

            return result ?? $"/{culture}/Controls/{controller}/{action}";
        }
    }
}
