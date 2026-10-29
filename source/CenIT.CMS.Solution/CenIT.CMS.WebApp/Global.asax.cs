using CenIT.CMS.WebApp.Services;
using System;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.XemLuotTruyCap;
//using CenIT.CMS.WebApp.Jobs;
using Microsoft.AspNet.SignalR;
using TSFramework.App.BaseApps;
using TSFramework.Core.Providers;

namespace CenIT.CMS.WebApp
{
    public class WebApiApplication : BaseHttpApplication
    {
        private void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            // [ATTT SEC-08] Khóa cứng TypeNameHandling.None chống lỗ hổng JSON Insecure Deserialization
            Newtonsoft.Json.JsonConvert.DefaultSettings = () => new Newtonsoft.Json.JsonSerializerSettings { TypeNameHandling = Newtonsoft.Json.TypeNameHandling.None };
            GlobalHost.DependencyResolver.Register(typeof(IUserIdProvider), () => new SignalRUserProvider());
            ////chạy job gửi tin bài mới đến email đăng ký nhận tin
            //JobSendNewsForRegisterEmailSchedule.Start();
        }

        //protected void Application_BeginRequest(object sender, EventArgs e)
        //{
        //    var culture = "vi-vn"; // mặc định

        //    var segments = HttpContext.Current.Request.Url
        //                    .AbsolutePath
        //                    .Split('/');

        //    if (segments.Length > 1)
        //        culture = segments[1];

        //    var ci = new CultureInfo(culture);

        //    Thread.CurrentThread.CurrentCulture = ci;
        //    Thread.CurrentThread.CurrentUICulture = ci;

        //    if (ConfigurationManager.AppSettings["MaintenanceMode"] != "true")
        //    {
        //        var ipRequestCache = new SysIpRequestCache();
        //        var ipRequestModel = ipRequestCache.GetByIp(Request.UserHostAddress);
        //        if (ipRequestModel == null || !ipRequestModel.IsLock) return;
        //        if (ipRequestModel.IsLock)
        //        {
        //            HttpContext.Current.RewritePath("~/Error/Lock");
        //            return;
        //        }
        //        Response.Clear();
        //        Response.Status = "301 Moved Permanently";
        //    }

        //    if (!Request.IsLocal) HttpContext.Current.RewritePath("AppOffline.htm");
        //}
        //protected void Application_BeginRequest(object sender, EventArgs e)
        //{
        //    // ===== Culture =====
        //    var culture = "vi-vn";
        //    var segments = Request.Url.AbsolutePath.Split('/');
        //    if (segments.Length > 1)
        //    {

        //        try
        //        {
        //            if (segments[0] == "/")
        //            {
        //                HttpContext.Current.Response.Redirect("/vi-vn/");
        //                return;
        //            }

        //            culture = CultureInfo.GetCultureInfo(segments[1]).Name;
        //        }
        //        catch { }
        //    }

        //    var ci = new CultureInfo(culture);
        //    Thread.CurrentThread.CurrentCulture = ci;
        //    Thread.CurrentThread.CurrentUICulture = ci;

        //    // ===== Maintenance =====
        //    if (ConfigurationManager.AppSettings["MaintenanceMode"] == "true"
        //        && !Request.IsLocal)
        //    {
        //        Context.RewritePath("~/AppOffline.htm");
        //        Context.ApplicationInstance.CompleteRequest();
        //        return;
        //    }
        //}
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // ===== Culture =====
            var defaultCulture = "vi-vn";
            var supportedCultures = new[] { "vi-vn", "en-us" };

            var path = Request.Url.AbsolutePath.Trim('/');
            var segments = path.Split('/');

            string culture = defaultCulture;

            if (segments.Length > 0)
            {
                var candidate = segments[0];

                if (supportedCultures.Any(c =>
                    c.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
                {
                    culture = candidate;
                }
            }

            var ci = new CultureInfo(culture);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;

            // ===== Maintenance =====
            if (ConfigurationManager.AppSettings["MaintenanceMode"] == "true"
                && !Request.IsLocal)
            {
                Context.RewritePath("~/AppOffline.htm");
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }

        public override string GetVaryByCustomString(HttpContext context, string custom)
        {
            if (string.Equals(custom, "culture", StringComparison.OrdinalIgnoreCase))
            {
                return CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            }
            return base.GetVaryByCustomString(context, custom);
        }

        /// re-login nếu token hết hạn hoặc không khớp
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();

            // [ATTT SEC] Chặn an toàn HttpRequestValidationException (XSS trên QueryString/Form) tránh lỗi sập 500
            if (exception is HttpRequestValidationException)
            {
                Server.ClearError();
                Response.Clear();
                Response.StatusCode = 400;
                Response.ContentType = "text/html; charset=utf-8";
                Response.Write("<!DOCTYPE html><html><head><meta charset='utf-8'><title>400 - Yêu cầu không hợp lệ</title></head><body style='font-family:sans-serif;padding:40px;text-align:center;'><h2>Cảnh báo An toàn thông tin (ATTT)</h2><p>Tham số yêu cầu chứa chuỗi ký tự tiềm ẩn nguy cơ XSS. Yêu cầu đã bị hệ thống chặn an toàn.</p><a href='/'>Quay lại Trang chủ</a></body></html>");
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Kiểm tra nếu lỗi đúng là do AntiForgeryToken hết hạn/không khớp
            if (exception is HttpAntiForgeryException)
            {
                Server.ClearError(); // Xóa lỗi hệ thống để tránh hiển thị màn hình vàng (Yellow Screen)

                var httpContext = HttpContext.Current;
                var request = httpContext.Request;
                var response = httpContext.Response;

                response.Clear();

                // 1. Trường hợp gọi bằng AJAX
                if (new HttpContextWrapper(httpContext).Request.IsAjaxRequest())
                {
                    response.StatusCode = 403; // Forbidden
                    response.Write("Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại hoặc tải lại trang.");
                    response.End();
                }
                else
                {
                    // 2. Trường hợp Submit Form thông thường: lấy đường dẫn URL của request hiện tại (đổi về chữ thường để so sánh)
                    string currentPath = request.Url?.AbsolutePath.ToLower() ?? "";

                    // Kiểm tra nếu Route chứa /backend hoặc /login
                    if (currentPath.Contains("/backend") || currentPath.Contains("/login"))
                    {
                        // Chuyển hướng trực tiếp về trang đăng nhập
                        response.Redirect("~/login");
                    }
                    else
                    {
                        // Đối với các trang ngoài (Frontend): Reload lại trang cũ để lấy Token mới
                        string refererUrl = request.UrlReferrer?.ToString();
                        if (!string.IsNullOrEmpty(refererUrl))
                        {
                            response.Redirect(refererUrl);
                        }
                        else
                        {
                            response.Redirect("~/");
                        }
                    }
                }
            }
        }

        new void Session_Start(object sender, EventArgs e)
        {
            Application.Lock();
            //Cong so nguoi dang online
            var luotTruyCapCache = new LuotTruyCapCache();
            luotTruyCapCache.plusCountUserOnline();
            Application.UnLock();
        }

        void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            //Tru so nguoi dang online
            var luotTruyCapCache = new LuotTruyCapCache();
            luotTruyCapCache.subCountUserOnline();
            Application.UnLock();
        }
    }
}
