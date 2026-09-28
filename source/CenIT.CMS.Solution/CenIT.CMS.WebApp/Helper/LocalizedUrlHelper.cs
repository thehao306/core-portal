using System.Threading;
using System.Web.Mvc;
using System.Web.Routing;


//public static class LocalizedUrlHelper
//{
//    public static string LAction(
//        this UrlHelper url,
//        string action,
//        string controller,
//        object routeValues = null)
//    {
//        var culture = url.RequestContext.RouteData.Values["culture"];

//        var dict = new RouteValueDictionary(routeValues ?? new { });
//        dict["culture"] = culture;

//        return url.Action(action, controller, dict);
//    }
//}
public static class LocalizedUrlHelper
{
    //public static string LAction(
    //    this UrlHelper url,
    //    string action,
    //    string controller,
    //    object routeValues = null)
    //{
    //    var culture = Thread.CurrentThread.CurrentUICulture.Name;

    //    var dict = new RouteValueDictionary(routeValues ?? new { });
    //    dict["culture"] = culture;

    //    return url.Action(action, controller, dict);
    //}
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

        // Dùng tên route cụ thể
        return url.RouteUrl("ControlsWithCulture", dict);
    }
}

