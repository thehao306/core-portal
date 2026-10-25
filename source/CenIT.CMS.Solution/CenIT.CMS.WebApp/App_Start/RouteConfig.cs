using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Routing;

namespace CenIT.CMS.WebApp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // Bỏ qua tất cả các request gửi đến thư mục tĩnh và .well-known
            routes.IgnoreRoute(".well-known/{*pathInfo}");
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("assets/{*pathInfo}");
            routes.IgnoreRoute("Contents/{*pathInfo}");
            routes.IgnoreRoute("Portals/{*pathInfo}");
            routes.IgnoreRoute("Scripts/{*pathInfo}");
            routes.IgnoreRoute("favicon.ico");
            routes.MapMvcAttributeRoutes();

            // [P3 MOD-03..10] Định tuyến thống nhất ưu tiên cao nhất cho hệ thống Controls/Modules
            // Chèn lên đầu RouteTable (trước mọi legacy AreaRegistration) với UseNamespaceFallback = true
            var unifiedCultureRoute = new Route(
                "{culture}/Controls/{controller}/{action}/{id}",
                new RouteValueDictionary(new { action = "Index", id = UrlParameter.Optional }),
                new RouteValueDictionary(new { culture = @"vi-vn|en-us" }),
                new RouteValueDictionary(),
                new MvcRouteHandler()
            );
            unifiedCultureRoute.DataTokens = new RouteValueDictionary();
            unifiedCultureRoute.DataTokens["area"] = "Controls";
            unifiedCultureRoute.DataTokens["Namespaces"] = new[] { "CenIT.CMS.WebApp.Areas.Controls.Controllers", "CenIT.CMS.Controls.Controllers" };
            unifiedCultureRoute.DataTokens["UseNamespaceFallback"] = true;

            var unifiedDefaultRoute = new Route(
                "Controls/{controller}/{action}/{id}",
                new RouteValueDictionary(new { action = "Index", id = UrlParameter.Optional }),
                new RouteValueDictionary(),
                new RouteValueDictionary(),
                new MvcRouteHandler()
            );
            unifiedDefaultRoute.DataTokens = new RouteValueDictionary();
            unifiedDefaultRoute.DataTokens["area"] = "Controls";
            unifiedDefaultRoute.DataTokens["Namespaces"] = new[] { "CenIT.CMS.WebApp.Areas.Controls.Controllers", "CenIT.CMS.Controls.Controllers" };
            unifiedDefaultRoute.DataTokens["UseNamespaceFallback"] = true;

            routes.Add("ControlsWithCulture_Unified", unifiedCultureRoute);
            routes.Add("ControlsDefault_Unified", unifiedDefaultRoute);
            routes.Remove(unifiedCultureRoute);
            routes.Remove(unifiedDefaultRoute);
            routes.Insert(0, unifiedCultureRoute);
            routes.Insert(1, unifiedDefaultRoute);

            // [P2 UI-01 & UI-02] Dynamic Page Route (Mô hình DNN)
            routes.Insert(2, new CenIT.CMS.WebApp.Routing.PortalPageRoute());

            routes.MapRoute(
                "HomeRoute",
                "Home",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "BackEndRoute",
                "BackEnd",
                new { area = "BackEnd", controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers" }
            );

            routes.MapRoute(
                "LoginRoute",
                "account/login",
                new { controller = "Redirect", action = "Login", ReturnUrl = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "LoginRoute2",
                "Login",
                new { controller = "Account", action = "Login", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "VerifyAuthRoute",
                "VerifyAuth",
                new { controller = "Account", action = "VerifyAuth", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            #region Redirect URL

            /// Chuyển qua URL van-ban/{id}
            //Văn bản Chi Tiết
            routes.MapRoute(
                "VanBanRouteRedirect",
                "van-ban-chi-tiet/id/{id}",
                new { controller = "Redirect", action = "ChiTietVB", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            #endregion


            //RSS
            routes.MapRoute(
                "RSSMapRouteWithCulture",
                "{culture}/rss",
                new { controller = "RSS", action = "Index", detail = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us|vi-VN|en-US" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "RSSMapRoute",
                "rss",
                new { controller = "RSS", action = "Index", detail = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            // [WP-1.2] Friendly Public Routes cho các chuyên trang Nghị định 42/2022/NĐ-CP & Tiện ích công dân
            var publicModuleRoutes = new Dictionary<string, string>
            {
                { "cong-khai-ngan-sach", "BudgetModule" },
                { "quy-hoach", "PlanningModule" },
                { "thong-tin-doanh-nghiep", "EnterpriseModule" },
                { "du-an-dau-tu", "PublicProjectModule" },
                { "de-tai-khoa-hoc", "ScienceTopicModule" },
                { "thu-tuc-hanh-chinh", "AdminProcedureModule" },
                { "du-thao-van-ban", "DraftDocumentModule" },
                { "cong-bao", "OfficialGazetteModule" },
                { "doi-thoai-truc-tuyen", "OnlineDialogModule" },
                { "danh-ba-dien-tu", "OrganizationModule" },
                { "lich-tiep-cong-dan", "CitizenReceptionModule" },
                { "so-do-cong", "Navigation" },
                { "bieu-mau-dong", "DynamicFormModule" },
                { "emagazine", "EmagazineModule" },
                { "podcast", "AudioPlayerModule" },
                { "dong-su-kien", "TimelineModule" }
            };
            foreach (var kv in publicModuleRoutes)
            {
                var rCulture = routes.MapRoute(
                    "PublicSlug_" + kv.Key.Replace("-", "_") + "_Culture",
                    "{culture}/" + kv.Key,
                    new { controller = kv.Value, action = "Index", id = UrlParameter.Optional },
                    constraints: new { culture = @"vi-vn|en-us|vi-VN|en-US" },
                    namespaces: new[] { "CenIT.CMS.WebApp.Areas.Controls.Controllers" }
                );
                rCulture.DataTokens["area"] = "Controls";
                rCulture.DataTokens["UseNamespaceFallback"] = false;

                var rDefault = routes.MapRoute(
                    "PublicSlug_" + kv.Key.Replace("-", "_") + "_Default",
                    kv.Key,
                    new { controller = kv.Value, action = "Index", id = UrlParameter.Optional },
                    namespaces: new[] { "CenIT.CMS.WebApp.Areas.Controls.Controllers" }
                );
                rDefault.DataTokens["area"] = "Controls";
                rDefault.DataTokens["UseNamespaceFallback"] = false;
            }

            //SiteMap-file
            routes.MapRoute(
                "SiteMapFileRoute",
                "sitemap.xml",
                new { controller = "SiteMap", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //SiteMap-detail
            routes.MapRoute(
                "SiteMapDetailFileRoute",
                "{id}.xml",
                new { controller = "SiteMap", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //SiteMap
            routes.MapRoute(
                "SiteMapRoute",
                "sitemap",
                new { controller = "SiteMap", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Liên Hệ
            routes.MapRoute(
                "ContactRoute2",
                "{culture}/lien-he",
                new { controller = "Contact", action = "Index", detail = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Liên Hệ
            routes.MapRoute(
                "ContactRoute",
                "lien-he",
                new { controller = "Contact", action = "Index", detail = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Liên Hệ
            routes.MapRoute(
                "DangKyDuAnRoute",
                "{culture}/dang-ky-du-an",
                new { controller = "DangKyDuAn", action = "Index", detail = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
               "DangKyDuAnRoute2",
               "dang-ky-du-an",
               new { controller = "DangKyDuAn", action = "Index", detail = UrlParameter.Optional },
               new[] { "CenIT.CMS.WebApp.Controllers" }
           );

            //Danh sách theo thư viện
            routes.MapRoute(
                "AlbumRoute2",
                "{culture}/album/{detail}",
                new { controller = "Album", action = "Index", detail = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách theo thư viện
            routes.MapRoute(
                "AlbumRoute",
                "album/{detail}",
                new { controller = "Album", action = "Index", detail = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách video
            routes.MapRoute(
                "VideoRoute2",
                "{culture}/video/{id}",
                new { controller = "Videos", action = "Index", id = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách video
            routes.MapRoute(
                "VideoRoute",
                "video/{id}",
                new { controller = "Videos", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách thông  báo
            routes.MapRoute(
                "ThongBaoRoute",
                "thong-bao/{id}",
                new { controller = "ThongBao", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách dowload thông  báo
            routes.MapRoute(
                "ThongBaoDownloadRoute",
                "thong-bao/Download/{id}",
                new { controller = "ThongBao", action = "Download", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách tìm kiếm tin bài by tagID
            routes.MapRoute(
                "GetSearchArticleByTagRoute",
                "{culture}/SearchArticle/GetSearchArticleByTag",
                new { controller = "SearchArticle", action = "GetSearchArticleByTag" },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );
            routes.MapRoute(
                "SearchArticleByTagRoute2",
                "{culture}/tim-kiem/tags/{id}",
                new { controller = "SearchArticle", action = "SearchArticelByTag", id = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Danh sách tìm kiếm tin bài by tagID
            routes.MapRoute(
                "SearchArticleByTagRoute",
                "tim-kiem/tags/{id}",
                new { controller = "SearchArticle", action = "SearchArticelByTag", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //  tim - kiem ? id = 0 & tg ={ tag_id} &q ={ noi_dung_tim_kiem} &m ={ cat_id}
            //Danh sách tìm kiếm tin bài
            routes.MapRoute(
                "SearchArticleRoute1",
                "{culture}/tim-kiem",
                new { controller = "SearchArticle", action = "Index", id = UrlParameter.Optional, tg = UrlParameter.Optional, q = UrlParameter.Optional, m = UrlParameter.Optional },
                constraints: new
                {
                    culture = @"vi-vn|en-us"
                },
                 namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //  tim - kiem ? id = 0 & tg ={ tag_id} &q ={ noi_dung_tim_kiem} &m ={ cat_id}
            //Danh sách tìm kiếm tin bài
            routes.MapRoute(
                "SearchArticleRoute",
                "tim-kiem",
                new { controller = "SearchArticle", action = "Index", id = UrlParameter.Optional, tg = UrlParameter.Optional, q = UrlParameter.Optional, m = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
               "DSVHTraCuuRoute1",
               "{culture}/di-san-van-hoa/danh-sach",
                new { controller = "DSVH_TraCuu", action = "Index", tk = UrlParameter.Optional, cdt = UrlParameter.Optional, ldt = UrlParameter.Optional, db = UrlParameter.Optional },
               constraints: new
               {
                   culture = @"vi-vn|en-us"
               },
               namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            // Tìm kiếm di sản văn hóa
            routes.MapRoute(
                "DSVHTraCuuRoute",
                "di-san-van-hoa/danh-sach",
                new { controller = "DSVH_TraCuu", action = "Index", tk = UrlParameter.Optional, cdt = UrlParameter.Optional, ldt = UrlParameter.Optional, db = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            // Infographic/infographic-12666
            routes.MapRoute(
                "InfographicRoute",
                "infographic/{id}",
                new { controller = "Infographic", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            //Tin bài chi tiết
            //routes.MapRoute(
            //    "Article2Route",
            //    "tin-bai/{cate}/{article}",
            //    new { controller = "Article", action = "Index", cate = UrlParameter.Optional, article = UrlParameter.Optional },
            //    new[] { "CenIT.CMS.WebApp.Controllers" }
            //);
            routes.MapRoute(
                "Article2Route",
                "{culture}/tin-bai/{cate}/{article}",
                new
                {
                    controller = "Article",
                    action = "Index",
                    cate = UrlParameter.Optional,
                    article = UrlParameter.Optional
                },
                constraints: new
                {
                    culture = @"vi-vn|en-us"
                },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "Article5Route",
                "tin-bai/{cate}/{article}",
                new { controller = "Article", action = "Index", cate = UrlParameter.Optional, article = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "TinTaiChinhRoute",
                "{culture}/tin-tai-chinh",
                new
                {
                    controller = "TinTaiChinh",
                    action = "Index"
                },
                constraints: new
                {
                    culture = @"vi-vn|en-us"
                },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
             "TinTaiChinhRoute1",
             "tin-tai-chinh",
             new { controller = "TinTaiChinh", action = "Index", detail = UrlParameter.Optional },
             new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "DangKyThamQuanRoute",
                "{culture}/dang-ky-tham-quan",
                new
                {
                    controller = "DangKyThamQuan",
                    action = "Index"
                },
                constraints: new
                {
                    culture = @"vi-vn|en-us"
                },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "DangKyThamQuanRoute1",
                "dang-ky-tham-quan",
                new { controller = "DangKyThamQuan", action = "Index", detail = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );


            routes.MapRoute(
                "ArticleTinTCRoute",
                "{culture}/tin-tai-chinh/{cate}/{article}",
                new
                {
                    controller = "Article",
                    action = "Index",
                    cate = UrlParameter.Optional,
                    article = UrlParameter.Optional
                },
                constraints: new
                {
                    culture = @"vi-vn|en-us"
                },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );



            routes.MapRoute(
                "ArticleDiSanVanHoaRoute",
                "{culture}/disan-vanhoa/{cate}/{article}",
                new
                {
                    controller = "Article",
                    action = "Index",
                    cate = UrlParameter.Optional,
                    article = UrlParameter.Optional
                },
                constraints: new
                {
                    culture = @"vi-vn|en-us"
                },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );


            //Tin bài thuộc chuyên mục
            routes.MapRoute(
                "Category2Route",
                "chuyen-muc/{cate}",
                new { controller = "Category", action = "Index", cate = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
              "Category2RouteDNN",
              "{culture}/chuyen-muc/{cate}",
              new { controller = "Category", action = "Index", cate = UrlParameter.Optional },
              constraints: new
              {
                  culture = @"vi-vn|en-us"
              },
              namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
          );

            //Văn bản Tìm kiếm
            routes.MapRoute(
               "VanBanTimKiemRoute1",
               "{culture}/van-ban/timkiem/{id}",
               new
               {
                   controller = "VanBan",
                   action = "TimKiem",
                   id = UrlParameter.Optional
               },
               constraints: new
               {
                   culture = @"vi-vn|en-us"
               },
               namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
           );
            routes.MapRoute(
                "VanBanTimKiemRoute",
                "van-ban/timkiem/{id}",
                new { controller = "VanBan", action = "TimKiem", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );


            //Văn bản
            routes.MapRoute(
                    "VanBanRoute",
                    url: "{culture}/van-ban/{id}",
                    defaults: new
                    {
                        controller = "VanBan",
                        action = "Index",
                        id = UrlParameter.Optional
                    },
                    constraints: new
                    {
                        culture = @"vi-vn|en-us"
                    },
                    namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
                );
            // Văn bản k đa ngôn ngữ
            routes.MapRoute(
                 "VanBanRoute1",
                 "van-ban/{id}",
                 new { controller = "VanBan", action = "Index", id = UrlParameter.Optional },
                 new[] { "CenIT.CMS.WebApp.Controllers" }
             );
            // lịch công tác đa ngôn ngữ
            routes.MapRoute(
                "LichCongTacRoute2",
                "{culture}/lich-cong-tac/{id}",
                new { controller = "LichCongTac", action = "Index", id = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            // lịch công tác
            routes.MapRoute(
                "LichCongTacRoute",
                "lich-cong-tac/{id}",
                new { controller = "LichCongTac", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );


            routes.MapRoute(
                "FAQCauHoiThgGap2",
                "{culture}/FAQ-cau-hoi-thuong-gap",
                new { controller = "FAQ", action = "Index", detail = UrlParameter.Optional },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.WebApp.Controllers" }
            );

            routes.MapRoute(
                "FAQCauHoiThgGap",
                "FAQ-cau-hoi-thuong-gap",
                new { controller = "FAQ", action = "Index", detail = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );



            // [ViewAll] Trang "Xem tat ca" banner theo nhom - CO da ngon ngu.
            // LUU Y: TagName co dau tieng Viet + khoang trang nen KHONG dua vao
            // path segment (IIS RequestFiltering chan double-escape -> 404.11).
            // -> tag di qua QUERY STRING: /vi-vn/nhom-banner?tag=...
            // KHONG dat DataTokens["area"] = "Controls".
            // Ly do: khi dang nhap, _Main.cshtml goi RenderAction("Controls","Control")
            // -> _Control.cshtml dung Url.LAction() -> RouteUrl("ControlsWithCulture").
            // Route ten do dang ky trong AREA "Controls" (o CenIT.CMS.Controls.TinNoiBat).
            // Neu trang chay TRONG area "Controls" thi ngu canh route khac di,
            // RouteUrl co the tra ve null -> loi 500 (chi khi da dang nhap).
            // Cac trang thuong (Category/Article...) deu chay o area RONG -> chay tot.
            routes.MapRoute(
                "BannerSlideViewAllCulture",
                "{culture}/nhom-banner",
                new { controller = "BannerSlide", action = "ViewAll" },
                constraints: new { culture = @"vi-vn|en-us" },
                namespaces: new[] { "CenIT.CMS.Controls.Controllers" }
            );

            // [ViewAll] Ban khong co culture (mac dinh vi-vn)
            routes.MapRoute(
                "BannerSlideViewAll",
                "nhom-banner",
                new { controller = "BannerSlide", action = "ViewAll" },
                namespaces: new[] { "CenIT.CMS.Controls.Controllers" }
            );

            // ĐA ngôn ngữ
            routes.MapRoute(
            name: "Localized",
            url: "{culture}/{controller}/{action}/{id}",
            defaults: new
            {
                controller = "Home",
                action = "Index",
                id = UrlParameter.Optional,

            },
            constraints: new
            {
                culture = @"vi-vn|en-us"
            },
            namespaces: new[]
            {
                "CenIT.CMS.WebApp.Controllers"
            }
        );


            routes.MapRoute(
                "Default",
                "{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "CenIT.CMS.WebApp.Controllers" }
            );


        }
    }
}