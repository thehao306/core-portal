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

            // Dùng tên route cụ thể, kiểm tra an toàn chống crash nếu route chưa đăng ký tên
            string result = null;
            string[] candidateRouteNames = new[] { "ControlsWithCulture_Unified", "Controls_WebApp_with_culture", "ControlsWithCulture" };
            foreach (var rName in candidateRouteNames)
            {
                try
                {
                    if (RouteTable.Routes[rName] != null)
                    {
                        result = url.RouteUrl(rName, dict);
                        if (!string.IsNullOrEmpty(result)) break;
                    }
                }
                catch { }
            }

            if (string.IsNullOrEmpty(result))
            {
                try
                {
                    result = url.Action(action, controller, dict);
                }
                catch { }
            }

            return result ?? $"/{culture}/Controls/{controller}/{action}";
        }
    }
}
