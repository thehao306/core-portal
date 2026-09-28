using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace CenIT.CMS.Core.Helper
{
    public static class CultureHelper
    {
        private static readonly string[] SupportedCultures = { "vi-vn", "en-us" };
        private const string DefaultCulture = "vi-vn";

        public static string GetCurrentCulture()
        {
            try
            {
                var httpContext = HttpContext.Current;
                if (httpContext == null) return DefaultCulture;

                // 1. Thử lấy từ RouteData
                var routeData = httpContext.Request.RequestContext?.RouteData;
                if (routeData?.Values["culture"] != null)
                {
                    var culture = routeData.Values["culture"].ToString().ToLower();
                    if (SupportedCultures.Contains(culture))
                        return culture;
                }

                // 2. Thử lấy từ URL
                var path = httpContext.Request.Url.AbsolutePath.Trim('/');
                var segments = path.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

                if (segments.Length > 0)
                {
                    var candidate = segments[0].ToLower();
                    if (SupportedCultures.Contains(candidate))
                        return candidate;
                }

                // 3. Thử lấy từ CurrentThread
                var threadCulture = Thread.CurrentThread.CurrentCulture.Name.ToLower();
                if (SupportedCultures.Contains(threadCulture))
                    return threadCulture;

                return DefaultCulture;
            }
            catch
            {
                return DefaultCulture;
            }
        }
    }
}
