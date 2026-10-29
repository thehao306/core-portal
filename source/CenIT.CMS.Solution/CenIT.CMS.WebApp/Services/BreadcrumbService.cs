using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Routing;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.WebApp.Models.Navigation;

namespace CenIT.CMS.WebApp.Services
{
    /// <summary>
    /// [P4 NAV-04..05] Dịch vụ tự động suy diễn cây Breadcrumb đa tầng
    /// và sinh dữ liệu cấu trúc Schema.org BreadcrumbList (JSON-LD) chuẩn SEO Google.
    /// </summary>
    public class BreadcrumbService
    {
        private static readonly SysPageBiz _pageBiz = new SysPageBiz();
        private static readonly QTTBChuyenMucBiz _catBiz = new QTTBChuyenMucBiz();

        /// <summary>
        /// Xây dựng đối tượng BreadcrumbResult từ ngữ cảnh Request và RouteData hiện tại.
        /// </summary>
        public static BreadcrumbResult BuildBreadcrumb(HttpContextBase httpContext, RouteData routeData, int portalId = 0, string culture = "vi-vn")
        {
            var result = new BreadcrumbResult();
            if (httpContext == null) return result;

            culture = (culture ?? "vi-vn").ToLowerInvariant();
            string rawUrl = httpContext.Request.RawUrl ?? "/";
            string path = httpContext.Request.Path ?? "/";
            string cleanPath = path.Trim('/').ToLowerInvariant();

            // 1. Kiểm tra Trang chủ: Nếu là Trang chủ thì không hiển thị thanh Breadcrumb
            if (IsHomePage(cleanPath, culture, routeData))
            {
                return result; // Trả về rỗng cho trang chủ
            }

            // 2. Phần tử gốc luôn là "Trang chủ"
            var items = new List<BreadcrumbItem>
            {
                new BreadcrumbItem
                {
                    Title = culture.Equals("en-us", StringComparison.OrdinalIgnoreCase) ? "Home" : "Trang chủ",
                    Url = $"/{culture}",
                    Icon = "fa fa-home",
                    Position = 1,
                    IsActive = false
                }
            };

            // 3. Suy diễn ngữ cảnh trang từ URL hoặc RouteData
            string pathWithoutCulture = cleanPath;
            if (pathWithoutCulture.StartsWith(culture + "/"))
            {
                pathWithoutCulture = pathWithoutCulture.Substring(culture.Length + 1);
            }
            else if (pathWithoutCulture.Equals(culture, StringComparison.OrdinalIgnoreCase))
            {
                pathWithoutCulture = "";
            }

            // Tách các phân đoạn đường dẫn
            string[] segments = pathWithoutCulture.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length > 0)
            {
                string firstSegment = segments[0].ToLowerInvariant();

                if (firstSegment == "chuyen-muc")
                {
                    // Chuyên mục tin tức: /chuyen-muc/{catSlug}
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Tin tức",
                        Url = $"/{culture}/chuyen-muc",
                        IsActive = segments.Length == 1
                    });

                    if (segments.Length > 1)
                    {
                        string catSlug = segments[1];
                        ResolveCategoryHierarchy(catSlug, culture, items);
                    }
                }
                else if (firstSegment == "tin-bai")
                {
                    // Chi tiết tin bài: /tin-bai/{catSlug}/{articleSlug}
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Tin tức",
                        Url = $"/{culture}/chuyen-muc",
                        IsActive = false
                    });

                    if (segments.Length > 1)
                    {
                        string catSlug = segments[1];
                        ResolveCategoryHierarchy(catSlug, culture, items);
                    }

                    if (segments.Length > 2)
                    {
                        string articleSlug = segments[2];
                        string friendlyTitle = FormatSlugTitle(articleSlug);
                        items.Add(new BreadcrumbItem
                        {
                            Title = friendlyTitle,
                            Url = $"/{culture}/{pathWithoutCulture}",
                            IsActive = true
                        });
                    }
                }
                else if (firstSegment == "van-ban")
                {
                    // Văn bản: /van-ban hoặc /van-ban/{id}
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Văn bản chỉ đạo điều hành",
                        Url = $"/{culture}/van-ban",
                        IsActive = segments.Length == 1
                    });

                    if (segments.Length > 1)
                    {
                        items.Add(new BreadcrumbItem
                        {
                            Title = "Chi tiết văn bản",
                            Url = $"/{culture}/{pathWithoutCulture}",
                            IsActive = true
                        });
                    }
                }
                else if (firstSegment == "tim-kiem")
                {
                    // Tìm kiếm
                    string query = httpContext.Request.QueryString["q"] ?? "";
                    query = HttpUtility.HtmlDecode(query).Trim();
                    if (!string.IsNullOrEmpty(query))
                    {
                        query = System.Text.RegularExpressions.Regex.Replace(query, @"[<>""']", "").Trim();
                    }
                    string searchLabel = string.IsNullOrEmpty(query) ? "Tìm kiếm" : $"Tìm kiếm: \"{query}\"";
                    items.Add(new BreadcrumbItem
                    {
                        Title = searchLabel,
                        Url = $"/{culture}/tim-kiem",
                        IsActive = true
                    });
                }
                else if (firstSegment == "album")
                {
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Thư viện hình ảnh",
                        Url = $"/{culture}/album",
                        IsActive = true
                    });
                }
                else if (firstSegment == "video")
                {
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Thư viện Video",
                        Url = $"/{culture}/video",
                        IsActive = true
                    });
                }
                else if (firstSegment == "lich-cong-tac")
                {
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Lịch công tác",
                        Url = $"/{culture}/lich-cong-tac",
                        IsActive = true
                    });
                }
                else if (firstSegment == "contact" || firstSegment == "lien-he")
                {
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Liên hệ",
                        Url = $"/{culture}/contact",
                        IsActive = true
                    });
                }
                else if (firstSegment.Equals("faq-cau-hoi-thuong-gap", StringComparison.OrdinalIgnoreCase))
                {
                    items.Add(new BreadcrumbItem
                    {
                        Title = "Câu hỏi thường gặp",
                        Url = $"/{culture}/FAQ-cau-hoi-thuong-gap",
                        IsActive = true
                    });
                }
                else
                {
                    // Tra cứu cây trang Sys_Pages
                    bool pageResolved = ResolvePageHierarchy(pathWithoutCulture, portalId, culture, items);
                    if (!pageResolved)
                    {
                        // Fallback chung cho URL khác
                        for (int i = 0; i < segments.Length; i++)
                        {
                            string seg = segments[i];
                            string segUrl = $"/{culture}/" + string.Join("/", segments.Take(i + 1));
                            items.Add(new BreadcrumbItem
                            {
                                Title = FormatSlugTitle(seg),
                                Url = segUrl,
                                IsActive = (i == segments.Length - 1)
                            });
                        }
                    }
                }
            }

            // Gán lại position 1..N
            for (int i = 0; i < items.Count; i++)
            {
                items[i].Position = i + 1;
                if (i == items.Count - 1) items[i].IsActive = true;
            }

            result.Items = items;
            result.Html = RenderHtml(items);
            result.JsonLd = RenderJsonLd(items, httpContext.Request.Url);

            return result;
        }

        private static bool IsHomePage(string cleanPath, string culture, RouteData routeData)
        {
            if (string.IsNullOrEmpty(cleanPath) || cleanPath == "/") return true;
            if (cleanPath.Equals(culture, StringComparison.OrdinalIgnoreCase)) return true;
            if (cleanPath.Equals($"{culture}/trang-chu", StringComparison.OrdinalIgnoreCase)) return true;
            if (cleanPath.Equals("trang-chu", StringComparison.OrdinalIgnoreCase)) return true;

            string ctrl = routeData?.Values["controller"]?.ToString()?.ToLowerInvariant();
            string act = routeData?.Values["action"]?.ToString()?.ToLowerInvariant();
            if (ctrl == "home" && (act == "index" || string.IsNullOrEmpty(act)) && (string.IsNullOrEmpty(cleanPath) || cleanPath == culture))
            {
                return true;
            }

            return false;
        }

        private static bool ResolvePageHierarchy(string pathWithoutCulture, int portalId, string culture, List<BreadcrumbItem> items)
        {
            try
            {
                var pages = _pageBiz.GetTree(portalId);
                if (pages == null || pages.Count == 0) return false;

                // Tìm trang khớp với đường dẫn hiện tại
                var currentPage = pages.FirstOrDefault(p =>
                    string.Equals(p.UrlPath, pathWithoutCulture, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(p.PageKey, pathWithoutCulture, StringComparison.OrdinalIgnoreCase));

                if (currentPage == null) return false;

                // Duyệt ngược cây cha lên tới gốc
                var chain = new List<SysPageModel> { currentPage };
                var walker = currentPage;
                while (walker.ParentId.HasValue && walker.ParentId.Value != Guid.Empty)
                {
                    var parent = pages.FirstOrDefault(p => p.PageId == walker.ParentId.Value);
                    if (parent != null && !chain.Contains(parent))
                    {
                        chain.Add(parent);
                        walker = parent;
                    }
                    else
                    {
                        break;
                    }
                }

                // Đảo ngược chuỗi từ cha xuống con
                chain.Reverse();

                for (int i = 0; i < chain.Count; i++)
                {
                    var p = chain[i];
                    bool isLast = (i == chain.Count - 1);
                    string pageUrl = $"/{culture}/{p.UrlPath ?? p.PageKey}".TrimEnd('/');
                    items.Add(new BreadcrumbItem
                    {
                        Title = p.PageName,
                        Url = pageUrl,
                        Icon = p.IconClass,
                        IsActive = isLast
                    });
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void ResolveCategoryHierarchy(string catSlug, string culture, List<BreadcrumbItem> items)
        {
            try
            {
                var cats = _catBiz.GetAll();
                if (cats == null) return;

                var currentCat = cats.FirstOrDefault(c =>
                    string.Equals(c.CategoryCode, catSlug, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(c.CatID, catSlug, StringComparison.OrdinalIgnoreCase));

                if (currentCat != null)
                {
                    // Nếu có chuyên mục cha
                    if (!string.IsNullOrEmpty(currentCat.ParentID) && currentCat.ParentID != "0")
                    {
                        var parentCat = cats.FirstOrDefault(c => c.CatID == currentCat.ParentID);
                        if (parentCat != null)
                        {
                            items.Add(new BreadcrumbItem
                            {
                                Title = parentCat.CatName,
                                Url = $"/{culture}/chuyen-muc/{parentCat.CategoryCode ?? parentCat.CatID}",
                                IsActive = false
                            });
                        }
                    }

                    items.Add(new BreadcrumbItem
                    {
                        Title = currentCat.CatName,
                        Url = $"/{culture}/chuyen-muc/{currentCat.CategoryCode ?? currentCat.CatID}",
                        IsActive = true
                    });
                }
                else
                {
                    items.Add(new BreadcrumbItem
                    {
                        Title = FormatSlugTitle(catSlug),
                        Url = $"/{culture}/chuyen-muc/{catSlug}",
                        IsActive = true
                    });
                }
            }
            catch
            {
                items.Add(new BreadcrumbItem
                {
                    Title = FormatSlugTitle(catSlug),
                    Url = $"/{culture}/chuyen-muc/{catSlug}",
                    IsActive = true
                });
            }
        }

        private static string FormatSlugTitle(string slug)
        {
            if (string.IsNullOrEmpty(slug)) return string.Empty;

            // Xóa phần ID số ở cuối nếu có (vd: ban-thuong-vu-tinh-uy-201 -> Ban thuong vu tinh uy)
            string clean = System.Text.RegularExpressions.Regex.Replace(slug, @"-\d+$", "");
            string[] words = clean.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return slug;

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpperInvariant(words[i][0]) + words[i].Substring(1).ToLowerInvariant();
                }
            }
            string title = string.Join(" ", words);

            // Cắt ngắn nếu quá dài
            if (title.Length > 70)
            {
                title = title.Substring(0, 67) + "...";
            }
            return title;
        }

        private static string SafeHtmlEncode(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("&", "&amp;")
                       .Replace("<", "&lt;")
                       .Replace(">", "&gt;")
                       .Replace("\"", "&quot;")
                       .Replace("'", "&#39;");
        }

        private static string RenderHtml(List<BreadcrumbItem> items)
        {
            if (items == null || items.Count <= 1) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine("<style>.gov-breadcrumb-nav .breadcrumb-item + .breadcrumb-item::before { content: \"\\f105\" !important; font-family: \"Font Awesome 5 Free\" !important; font-weight: 900 !important; font-size: 11px !important; color: #94a3b8 !important; padding: 0 8px !important; display: inline-block !important; vertical-align: middle; }</style>");
            sb.AppendLine("<nav aria-label='breadcrumb' class='gov-breadcrumb-nav my-2'>");
            sb.AppendLine("  <ol class='breadcrumb bg-transparent p-0 m-0 d-flex align-items-center flex-wrap'>");

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                string title = SafeHtmlEncode(item.Title);
                string url = HttpUtility.HtmlAttributeEncode(item.Url);

                if (i == items.Count - 1)
                {
                    sb.AppendLine($"    <li class='breadcrumb-item active font-weight-bold text-primary' aria-current='page'>{title}</li>");
                }
                else
                {
                    string iconHtml = !string.IsNullOrEmpty(item.Icon) ? $"<i class='{HttpUtility.HtmlAttributeEncode(item.Icon)} mr-1'></i>" : "";
                    sb.AppendLine($"    <li class='breadcrumb-item'><a href='{url}'>{iconHtml}{title}</a></li>");
                }
            }

            sb.AppendLine("  </ol>");
            sb.AppendLine("</nav>");
            return sb.ToString();
        }

        private static string RenderJsonLd(List<BreadcrumbItem> items, Uri requestUrl)
        {
            if (items == null || items.Count <= 1 || requestUrl == null) return string.Empty;

            string baseUrl = $"{requestUrl.Scheme}://{requestUrl.Authority}";
            var sb = new StringBuilder();
            sb.AppendLine("<script type=\"application/ld+json\">");
            sb.AppendLine("{");
            sb.AppendLine("  \"@context\": \"https://schema.org\",");
            sb.AppendLine("  \"@type\": \"BreadcrumbList\",");
            sb.AppendLine("  \"itemListElement\": [");

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                string fullUrl = item.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? item.Url : baseUrl + item.Url;
                string titleEscaped = HttpUtility.JavaScriptStringEncode(item.Title);

                sb.Append("    {");
                sb.Append("\"@type\": \"ListItem\", ");
                sb.Append($"\"position\": {item.Position}, ");
                sb.Append($"\"name\": \"{titleEscaped}\", ");
                sb.Append($"\"item\": \"{fullUrl}\"");
                sb.Append("}");

                if (i < items.Count - 1) sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("  ]");
            sb.AppendLine("}");
            sb.AppendLine("</script>");

            return sb.ToString();
        }
    }
}
