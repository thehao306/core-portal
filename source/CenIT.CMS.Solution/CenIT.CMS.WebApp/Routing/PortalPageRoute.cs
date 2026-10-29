using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Portal;

namespace CenIT.CMS.WebApp.Routing
{
    /// <summary>
    /// [P2 UI-01 & UI-02] Dynamic Page Route thay thế route cứng trong RouteConfig.cs.
    /// Hỗ trợ Longest Prefix Match cho URL động và tự động chuyển tiếp tham số xuống các Control.
    /// </summary>
    public class PortalPageRoute : RouteBase
    {
        private static readonly HashSet<string> SystemPrefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "contents", "portals", "scripts", "bundles", "backend", "account", "controls",
            "api", "rss", "sitemap", "favicon.ico", "error", "redirect",
            "verifyauth", "login", "app_data", "bin", "images", "fonts", "__browserlink", "tim-kiem"
        };

        private readonly SysPageCache _pageCache;

        public PortalPageRoute()
        {
            _pageCache = new SysPageCache();
        }

        public override RouteData GetRouteData(HttpContextBase httpContext)
        {
            if (httpContext == null) return null;

            var request = httpContext.Request;
            var appPath = request.AppRelativeCurrentExecutionFilePath; // Ví dụ: "~/tin-bai/kinh-te/bai-1"
            if (string.IsNullOrEmpty(appPath)) return null;

            string rawPath = appPath.StartsWith("~/") ? appPath.Substring(2) : appPath.TrimStart('/');
            if (!string.IsNullOrEmpty(request.PathInfo))
            {
                rawPath = (rawPath + request.PathInfo).Trim('/');
            }
            rawPath = rawPath.Trim();

            // 1. Nếu là trang chủ ("" hoặc "/")
            if (string.IsNullOrEmpty(rawPath))
            {
                return CreateRouteDataForHome(httpContext, "vi-vn");
            }

            var segments = rawPath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 0)
            {
                return CreateRouteDataForHome(httpContext, "vi-vn");
            }

            // 2. Bóc tách culture tiền tố (vi-vn, en-us) nếu có
            string culture = "vi-vn";
            int segStart = 0;
            if (segments[0].Equals("vi-vn", StringComparison.OrdinalIgnoreCase) || 
                segments[0].Equals("en-us", StringComparison.OrdinalIgnoreCase))
            {
                culture = segments[0].ToLowerInvariant();
                segStart = 1;
            }

            // Nếu chỉ có culture: ví dụ "/vi-vn" hoặc "/vi-vn/trang-chu" -> nạp trang chủ
            if (segStart >= segments.Length || segments[segStart].Equals("trang-chu", StringComparison.OrdinalIgnoreCase))
            {
                var homeRoute = CreateRouteDataForHome(httpContext, culture);
                if (homeRoute != null) return homeRoute;
                var fallbackHome = new RouteData(this, new MvcRouteHandler());
                fallbackHome.Values["controller"] = "Home";
                fallbackHome.Values["action"] = "Index";
                fallbackHome.Values["culture"] = culture;
                fallbackHome.DataTokens["Namespaces"] = new[] { "CenIT.CMS.WebApp.Controllers" };
                return fallbackHome;
            }

            string firstSegment = segments[segStart];

            // 3. Bỏ qua các đường dẫn hệ thống / static files
            if (SystemPrefixes.Contains(firstSegment))
            {
                return null;
            }

            // Bỏ qua nếu có extension file (.css, .js, .png, .xml, .axd, v.v.)
            if (firstSegment.IndexOf('.') >= 0 || rawPath.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || rawPath.EndsWith(".axd", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            int portalId = PortalContext.Current?.PortalId ?? 0;
            var pathSegments = segments.Skip(segStart).ToArray();

            // 4. Cơ chế Longest Prefix Match (UI-02)
            // Thử khớp từ đường dẫn dài nhất xuống đến 1 segment:
            // Ví dụ: ["tin-bai", "kinh-te", "bai-viet-1"]
            // Thử 1: "tin-bai/kinh-te/bai-viet-1" -> không thấy
            // Thử 2: "tin-bai/kinh-te" -> không thấy
            // Thử 3: "tin-bai" -> tìm thấy trang! -> phần thừa ["kinh-te", "bai-viet-1"] trở thành route params.
            for (int len = pathSegments.Length; len >= 1; len--)
            {
                string candidatePath = string.Join("/", pathSegments.Take(len));
                var page = _pageCache.GetByUrlPath(portalId, candidatePath);
                if (page != null && page.PageId.HasValue && page.PageId.Value != Guid.Empty && page.IsActive)
                {
                    var extraSegments = pathSegments.Skip(len).ToArray();
                    return CreateRouteData(page, culture, candidatePath, extraSegments);
                }
            }

            // 5. Nếu không khớp bất kỳ Trang nào trong DB -> Trả về null để Fallback về các route mặc định trong RouteConfig
            return null;
        }

        private RouteData CreateRouteDataForHome(HttpContextBase httpContext, string culture)
        {
            var home = _pageCache.GetHomePage();
            if (home != null && home.PageId.HasValue)
            {
                return CreateRouteData(home, culture, "", new string[0]);
            }
            return null;
        }

        private RouteData CreateRouteData(SysPageModel page, string culture, string matchedPath, string[] extraSegments)
        {
            var routeData = new RouteData(this, new MvcRouteHandler());
            routeData.Values["controller"] = "PortalPage";
            routeData.Values["action"] = "Render";
            routeData.Values["pageId"] = page.PageId.Value.ToString();
            routeData.Values["pageKey"] = page.PageKey;
            routeData.Values["culture"] = culture;
            routeData.Values["matchedPath"] = matchedPath;

            // Truyền các tham số mở rộng xuống RouteData và Control
            if (extraSegments != null && extraSegments.Length > 0)
            {
                routeData.Values["cate"] = extraSegments[0];
                routeData.Values["detail"] = extraSegments.Length == 1 ? extraSegments[0] : string.Join("/", extraSegments);

                if (extraSegments.Length >= 2)
                {
                    routeData.Values["slug"] = extraSegments[1];
                    routeData.Values["article"] = extraSegments[1];
                    routeData.Values["id"] = extraSegments[1];
                }
                else
                {
                    routeData.Values["slug"] = extraSegments[0];
                    routeData.Values["article"] = extraSegments[0];
                    routeData.Values["id"] = extraSegments[0];
                }

                routeData.Values["extraPath"] = string.Join("/", extraSegments);
            }

            // Gán DataTokens cho View Engine
            routeData.DataTokens["Namespaces"] = new[] { "CenIT.CMS.WebApp.Controllers" };

            return routeData;
        }

        public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
        {
            if (values == null) return null;

            if (!string.Equals(values["controller"]?.ToString(), "PortalPage", StringComparison.OrdinalIgnoreCase))
                return null;

            string pageKey = values["pageKey"]?.ToString();
            string culture = values["culture"]?.ToString() ?? "vi-vn";
            string cate = values["cate"]?.ToString();
            string slug = values["slug"]?.ToString() ?? values["article"]?.ToString();

            if (string.IsNullOrEmpty(pageKey)) return null;

            string url;
            if (!string.IsNullOrEmpty(cate) && !string.IsNullOrEmpty(slug))
            {
                url = $"{culture}/{pageKey}/{cate}/{slug}";
            }
            else if (!string.IsNullOrEmpty(cate))
            {
                url = $"{culture}/{pageKey}/{cate}";
            }
            else
            {
                url = $"{culture}/{pageKey}";
            }

            return new VirtualPathData(this, url);
        }
    }
}
