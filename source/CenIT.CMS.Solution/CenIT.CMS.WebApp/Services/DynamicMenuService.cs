using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Caching;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuLink;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.WebApp.Models.Navigation;

namespace CenIT.CMS.WebApp.Services
{
    /// <summary>
    /// [P4 NAV-01..03] Dá»‹ch vá»¥ quáº£n lÃ½ vÃ  sinh Menu Ä‘a cáº¥p Ä‘á»™ng chuáº©n DNN.
    /// Há»— trá»£ mÃ´ hÃ¬nh Hybrid & Auto-Sync (Sys_Pages + TU_Menu_Header), phÃ¢n quyá»n báº£o máº­t (Security Trimming),
    /// bá»™ nhá»› Ä‘á»‡m RAM hiá»‡u nÄƒng cao, vÃ  sinh HTML responsive cho Desktop/Mobile/Sidebar/Footer.
    /// </summary>
    public class DynamicMenuService
    {
        private static readonly SysPageBiz _pageBiz = new SysPageBiz();
        private static readonly MenuHeaderBiz _menuHeaderBiz = new MenuHeaderBiz();
        private static readonly MenuHeaderCache _menuHeaderCache = new MenuHeaderCache();
        private static readonly MenuLinkBiz _linkBiz = new MenuLinkBiz();
        private static readonly QTTBChuyenMucBiz _catBiz = new QTTBChuyenMucBiz();

        /// <summary>
        /// Náº¡p cÃ¢y phÃ¢n cáº¥p Menu theo vá»‹ trÃ­, vÄƒn hÃ³a vÃ  phÃ¢n quyá»n ngÆ°á»i dÃ¹ng.
        /// </summary>
        public static List<MenuItemModel> GetMenuTree(int portalId, string culture, string location = "HORIZONTAL", int userId = 0, string sourceType = "Hybrid")
        {
            culture = (culture ?? "vi-vn").ToLowerInvariant();
            location = (location ?? "HORIZONTAL").ToUpperInvariant();
            sourceType = sourceType ?? "Hybrid";

            string cacheKey = $"DynamicMenu_{portalId}_{culture}_{location}_{userId}_{sourceType}";
            var cachedMenu = HttpRuntime.Cache[cacheKey] as List<MenuItemModel>;
            if (cachedMenu != null && cachedMenu.Count > 0)
            {
                return cachedMenu;
            }

            var menuTree = new List<MenuItemModel>();

            // 1. Láº¥y cÃ¢y trang Sys_Pages vÃ  lá»c phÃ¢n quyá»n VIEW (Deny Wins)
            var allPages = _pageBiz.GetTree(portalId) ?? new List<SysPageModel>();
            var accessiblePages = new List<SysPageModel>();
            foreach (var p in allPages)
            {
                if (!p.IsActive) continue;
                if (!p.PageId.HasValue) continue;

                // Kiá»ƒm tra tháº©m quyá»n xem trang
                bool canView = PagePermissionService.HasPermission(p.PageId.Value, userId, "VIEW");
                if (canView)
                {
                    accessiblePages.Add(p);
                }
            }

            if (sourceType.Equals("Pages", StringComparison.OrdinalIgnoreCase))
            {
                // Nguá»“n thuáº§n tÃºy Sys_Pages
                menuTree = BuildMenuFromPages(accessiblePages, null, culture, 0);
            }
            else if (sourceType.Equals("Categories", StringComparison.OrdinalIgnoreCase))
            {
                // Nguá»“n ChuyÃªn má»¥c tin tá»©c
                menuTree = BuildMenuFromCategories(culture, portalId);
            }
            else if (sourceType.Equals("QuickLinks", StringComparison.OrdinalIgnoreCase))
            {
                // Nguá»“n LiÃªn káº¿t nhanh
                menuTree = BuildMenuFromQuickLinks();
            }
            else
            {
                // MÃ´ hÃ¬nh Há»—n há»£p thÃ´ng minh (Hybrid & Auto-Sync)
                menuTree = BuildHybridMenu(portalId, culture, location, accessiblePages);
            }

            // Pruning: Cáº¯t tá»‰a cÃ¡c nhÃ¡nh menu rá»—ng (cha khÃ´ng cÃ³ link nhÆ°ng táº¥t cáº£ con bá»‹ áº©n do phÃ¢n quyá»n)
            menuTree = PruneEmptyBranches(menuTree);

            // LÆ°u vÃ o Cache RAM 10 phÃºt vá»›i Sliding Expiration
            if (menuTree != null && menuTree.Count > 0)
            {
                HttpRuntime.Cache.Insert(
                    cacheKey,
                    menuTree,
                    null,
                    Cache.NoAbsoluteExpiration,
                    TimeSpan.FromMinutes(10),
                    CacheItemPriority.Normal,
                    null
                );
            }

            return menuTree;
        }

        #region Hybrid & Tree Builders

        private static List<MenuItemModel> BuildHybridMenu(int portalId, string culture, string location, List<SysPageModel> accessiblePages)
        {
            var result = new List<MenuItemModel>();
            string dbLangKey = culture.Equals("en-us", StringComparison.OrdinalIgnoreCase) ? "en-US" : "vi-VN";

            // Náº¡p menu tÃ¹y biáº¿n tá»« TU_Menu_Header
            var rawList = _menuHeaderCache.GetMenuViaType(null, location, dbLangKey, portalId) ?? new List<MenuHeaderModel>();
            var topMenuItems = rawList.Where(m => m.ParentID == 0 || m.ParentID == null).OrderBy(m => m.Position).ToList();

            foreach (var rawItem in topMenuItems)
            {
                var menuItem = ConvertToMenuItem(rawItem, culture, accessiblePages);
                if (menuItem != null)
                {
                    menuItem.PortalId = portalId;
                    menuItem.Children = LoadChildMenuItems(rawItem.Menu_ID, location, dbLangKey, culture, accessiblePages, 1, portalId);
                    result.Add(menuItem);
                }
            }

            // Äá»“ng bá»™ 2 chiá»u (Auto-Sync): Náº¿u cÃ³ trang nÃ o trong Sys_Pages Ä‘Æ°á»£c báº­t ShowInMenu mÃ  chÆ°a cÃ³ trong TU_Menu_Header -> Tá»± Ä‘á»™ng Ä‘Æ°a lÃªn Menu
            var topPagesInMenu = accessiblePages.Where(p => p.ShowInMenu && (!p.ParentId.HasValue || p.ParentId.Value == Guid.Empty)).OrderBy(p => p.MenuOrder).ToList();
            var overflowItems = new List<MenuItemModel>();

            foreach (var page in topPagesInMenu)
            {
                string pageUrl = NormalizePageUrl(page.UrlPath, page.PageKey, culture);
                bool alreadyExists = ContainsUrlOrTitle(result, pageUrl, page.PageName);
                if (!alreadyExists)
                {
                    bool putInOverflow = location.Equals("HORIZONTAL", StringComparison.OrdinalIgnoreCase) && result.Count > 0;
                    int itemLevel = putInOverflow ? 1 : 0;
                    var pageItem = new MenuItemModel
                    {
                        Id = "page_" + page.PageId.Value.ToString("N"),
                        PageId = page.PageId,
                        Title = page.PageName,
                        Url = pageUrl,
                        Icon = page.IconClass,
                        Position = page.MenuOrder,
                        Level = itemLevel,
                        PageType = page.PageType,
                        ShowInMenu = true,
                        Children = BuildMenuFromPages(accessiblePages, page.PageId, culture, itemLevel + 1)
                    };

                    if (putInOverflow)
                    {
                        overflowItems.Add(pageItem);
                    }
                    else
                    {
                        result.Add(pageItem);
                    }
                }
            }

            if (overflowItems.Count > 0)
            {
                result.Add(new MenuItemModel
                {
                    Id = "menu_more",
                    Title = culture.Equals("en-us", StringComparison.OrdinalIgnoreCase) ? "More" : "Xem thêm",
                    Url = "#",
                    Icon = "fa fa-th-large",
                    Position = 9999,
                    Level = 0,
                    ShowInMenu = true,
                    Children = overflowItems
                });
            }

            return result;
        }

        private static bool ContainsUrlOrTitle(List<MenuItemModel> items, string url, string title)
        {
            if (items == null || items.Count == 0) return false;
            foreach (var item in items)
            {
                if (string.Equals(item.Url, url, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.Title, title, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                if (item.HasChildren && ContainsUrlOrTitle(item.Children, url, title))
                {
                    return true;
                }
            }
            return false;
        }

        private static List<MenuItemModel> LoadChildMenuItems(int parentId, string location, string dbLangKey, string culture, List<SysPageModel> accessiblePages, int level, int portalId = 0)
        {
            var children = new List<MenuItemModel>();
            var rawChildList = _menuHeaderCache.GetMenuViaType(parentId, location, dbLangKey, portalId) ?? new List<MenuHeaderModel>();

            foreach (var childRaw in rawChildList.OrderBy(m => m.Position))
            {
                var childItem = ConvertToMenuItem(childRaw, culture, accessiblePages);
                if (childItem != null)
                {
                    childItem.Level = level;
                    childItem.PortalId = portalId;
                    childItem.Children = LoadChildMenuItems(childRaw.Menu_ID, location, dbLangKey, culture, accessiblePages, level + 1, portalId);
                    children.Add(childItem);
                }
            }

            return children;
        }

        private static MenuItemModel ConvertToMenuItem(MenuHeaderModel raw, string culture, List<SysPageModel> accessiblePages)
        {
            string url = (raw.LinkURL ?? "").Trim();

            // Náº¿u má»¥c menu trá» tá»›i má»™t trang ná»™i bá»™ -> Kiá»ƒm tra tháº©m quyá»n truy cáº­p
            if (!string.IsNullOrEmpty(url) && !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && url != "#")
            {
                string cleanPath = url.TrimStart('/').ToLowerInvariant();
                if (cleanPath.StartsWith(culture + "/")) cleanPath = cleanPath.Substring(culture.Length + 1);

                // TÃ¬m trang tÆ°Æ¡ng á»©ng trong Sys_Pages
                var matchedPage = accessiblePages.FirstOrDefault(p =>
                    string.Equals(p.UrlPath, cleanPath, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(p.PageKey, cleanPath, StringComparison.OrdinalIgnoreCase));

                // Náº¿u URL lÃ  má»™t trang ná»™i bá»™ Ä‘Æ°á»£c khai bÃ¡o trong DB nhÆ°ng khÃ´ng náº±m trong accessiblePages -> Bá»‹ cháº·n quyá»n VIEW
                if (matchedPage == null && accessiblePages.Any(p => string.Equals(p.UrlPath, cleanPath, StringComparison.OrdinalIgnoreCase)))
                {
                    return null; // Bá»‹ tá»« chá»‘i quyá»n xem
                }
            }

            string formattedUrl = NormalizeUrl(url, culture);
            bool isExt = formattedUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || formattedUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

            return new MenuItemModel
            {
                Id = "menu_" + raw.Menu_ID,
                Title = raw.NameMenu,
                Url = formattedUrl,
                Icon = raw.Icon,
                IsShowIcon = raw.IsShowIcon ?? 2,
                Position = raw.Position.GetValueOrDefault(0),
                Level = 0,
                ParentId = raw.ParentID.HasValue ? raw.ParentID.Value.ToString() : null,
                IsExternal = isExt,
                Target = isExt ? "_blank" : "_self"
            };
        }

        private static List<MenuItemModel> BuildMenuFromPages(List<SysPageModel> pages, Guid? parentId, string culture, int level)
        {
            var result = new List<MenuItemModel>();
            var childPages = pages.Where(p => p.ShowInMenu && (parentId.HasValue ? p.ParentId == parentId : (!p.ParentId.HasValue || p.ParentId.Value == Guid.Empty)))
                                  .OrderBy(p => p.MenuOrder)
                                  .ToList();

            foreach (var p in childPages)
            {
                var item = new MenuItemModel
                {
                    Id = "page_" + p.PageId.Value.ToString("N"),
                    PageId = p.PageId,
                    Title = p.PageName,
                    Url = NormalizePageUrl(p.UrlPath, p.PageKey, culture),
                    Icon = p.IconClass,
                    Position = p.MenuOrder,
                    Level = level,
                    ParentId = parentId.HasValue ? parentId.Value.ToString() : null,
                    PageType = p.PageType,
                    ShowInMenu = true,
                    Children = BuildMenuFromPages(pages, p.PageId, culture, level + 1)
                };
                result.Add(item);
            }

            return result;
        }

        private static List<MenuItemModel> BuildMenuFromCategories(string culture, int portalId = 0)
        {
            var result = new List<MenuItemModel>();
            try
            {
                var cats = _catBiz.GetAll();
                if (portalId > 0 && cats != null) { cats = cats.Where(x => x.PortalID == portalId).ToList(); }
                if (cats != null)
                {
                    foreach (var c in cats.Where(x => string.IsNullOrEmpty(x.ParentID) || x.ParentID == "0").OrderBy(x => x.OrderNumber))
                    {
                        string catKey = !string.IsNullOrEmpty(c.CategoryCode) ? c.CategoryCode : c.CatID;
                        string safeCatKey = Uri.EscapeUriString(catKey);
                        var item = new MenuItemModel
                        {
                            Id = "cat_" + c.CatID,
                            Title = c.CatName,
                            Url = $"/{culture}/chuyen-muc/{safeCatKey}",
                            Level = 0,
                            Children = cats.Where(sub => sub.ParentID == c.CatID)
                                           .OrderBy(sub => sub.OrderNumber)
                                           .Select(sub => {
                                               string subKey = !string.IsNullOrEmpty(sub.CategoryCode) ? sub.CategoryCode : sub.CatID;
                                               return new MenuItemModel
                                               {
                                                   Id = "cat_" + sub.CatID,
                                                   Title = sub.CatName,
                                                   Url = $"/{culture}/chuyen-muc/{Uri.EscapeUriString(subKey)}",
                                                   Level = 1
                                               };
                                           }).ToList()
                        };
                        result.Add(item);
                    }
                }
            }
            catch { }
            return result;
        }

        private static List<MenuItemModel> BuildMenuFromQuickLinks()
        {
            var result = new List<MenuItemModel>();
            try
            {
                var links = _linkBiz.GetAll();
                if (links != null)
                {
                    foreach (var l in links)
                    {
                        result.Add(new MenuItemModel
                        {
                            Id = "link_" + l.Menu_ID,
                            Title = l.NameMenu,
                            Url = l.LinkURL,
                            IsExternal = true,
                            Target = "_blank",
                            Level = 0
                        });
                    }
                }
            }
            catch { }
            return result;
        }

        private static List<MenuItemModel> PruneEmptyBranches(List<MenuItemModel> items)
        {
            var clean = new List<MenuItemModel>();
            foreach (var item in items)
            {
                if (item.HasChildren)
                {
                    item.Children = PruneEmptyBranches(item.Children);
                }

                bool isDeadEnd = (item.Url == "#" || string.IsNullOrWhiteSpace(item.Url)) && !item.HasChildren;
                if (!isDeadEnd)
                {
                    clean.Add(item);
                }
            }
            return clean;
        }

        private static string NormalizePageUrl(string urlPath, string pageKey, string culture)
        {
            string slug = !string.IsNullOrEmpty(urlPath) ? urlPath : pageKey;
            if (string.IsNullOrEmpty(slug) || slug == "/" || slug.Equals("trang-chu", StringComparison.OrdinalIgnoreCase))
            {
                return $"/{culture}";
            }
            return $"/{culture}/{slug.TrimStart('/')}";
        }

        private static string NormalizeUrl(string rawUrl, string culture)
        {
            if (string.IsNullOrEmpty(rawUrl) || rawUrl == "#") return "#";
            if (rawUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("tel:", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
            {
                return rawUrl;
            }

            string clean = rawUrl.Trim().TrimStart('/');
            if (string.IsNullOrEmpty(clean)) return $"/{culture}";

            // Tách bỏ culture prefix hiện có nếu đã tồn tại để tránh duplicate /vi-vn/vi-vn/...
            string[] knownCultures = new[] { "vi-vn", "en-us" };
            foreach (var c in knownCultures)
            {
                if (clean.StartsWith(c + "/", StringComparison.OrdinalIgnoreCase))
                {
                    clean = clean.Substring(c.Length + 1);
                    break;
                }
                else if (clean.Equals(c, StringComparison.OrdinalIgnoreCase))
                {
                    clean = string.Empty;
                    break;
                }
            }

            clean = clean.TrimStart('/');
            if (string.IsNullOrEmpty(clean))
            {
                return $"/{culture}";
            }

            return $"/{culture}/{clean}";
        }

        #endregion

        #region HTML Renderers

        /// <summary>
        /// [P4 NAV-01] Sinh HTML thanh Menu ngang Desktop theo chuáº©n giao diá»‡n hiá»‡n hÃ nh vÃ  Bootstrap Ace.
        /// </summary>
        public static string RenderHorizontalMenu(List<MenuItemModel> items, string currentUrl)
        {
            if (items == null || items.Count == 0) return string.Empty;

            var displayItems = new List<MenuItemModel>(items);
            const int maxPrimaryItems = 7;
            if (displayItems.Count > maxPrimaryItems + 1 && !displayItems.Any(x => x.Id == "menu_more"))
            {
                var primary = displayItems.Take(maxPrimaryItems).ToList();
                var extra = displayItems.Skip(maxPrimaryItems).ToList();
                primary.Add(new MenuItemModel
                {
                    Id = "menu_more",
                    Title = "Xem thêm",
                    Url = "#",
                    Icon = "fa fa-th-large",
                    Position = 9999,
                    Level = 0,
                    ShowInMenu = true,
                    Children = extra
                });
                displayItems = primary;
            }

            var sb = new StringBuilder();
            int total = displayItems.Count;
            int midMenu = total >= 6 ? total / 2 + 1 : (total > 3 ? total - 2 : -1);
            int idx = 0;

            foreach (var item in displayItems)
            {
                bool isMoreGroup = string.Equals(item.Id, "menu_more", StringComparison.OrdinalIgnoreCase);
                bool isReverse = isMoreGroup || (midMenu > 0 && idx >= midMenu && item.HasChildren);
                string dirClass = isReverse ? "submenu-reverse" : "";
                string moreGroupClass = isMoreGroup ? "nav-item-more" : "";
                string moreSubmenuClass = isMoreGroup ? "more-submenu" : "";
                bool isActive = IsItemActive(item, currentUrl);
                string activeClass = isActive ? "active" : "";

                bool showIcon = item.IsShowIcon == 1 || item.IsShowIcon == 3;
                bool showText = item.IsShowIcon != 1;
                string iconHtml = (showIcon && !string.IsNullOrEmpty(item.Icon)) ? $"<i class='nav-icon {HttpUtility.HtmlAttributeEncode(item.Icon)} mr-1'></i>" : "";
                string titleHtml = showText ? $"<span class='nav-text'><span>{HttpUtility.HtmlEncode(item.Title)}</span></span>" : "";
                string contentHtml = $"{iconHtml}{titleHtml}";

                if (item.HasChildren)
                {
                    sb.AppendLine($@"
                    <div class='nav-item-group {moreGroupClass} {dirClass} {activeClass}'>
                        <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='nav-link dropdown-toggle' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                            {contentHtml} <i class='fa fa-angle-down ml-1' style='font-size:0.8em'></i>
                        </a>
                        <div class='modern-submenu {moreSubmenuClass}'>
                            {RenderHorizontalSubmenu(item.Children, currentUrl, dirClass, 1)}
                        </div>
                    </div>");
                }
                else
                {
                    sb.AppendLine($"<a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='nav-link {activeClass}' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>{contentHtml}</a>");
                }

                idx++;
            }

            return sb.ToString();
        }

        private static string RenderHorizontalSubmenu(List<MenuItemModel> items, string currentUrl, string parentDir, int level)
        {
            var sb = new StringBuilder();
            foreach (var item in items)
            {
                bool isActive = IsItemActive(item, currentUrl);
                string activeClass = isActive ? "active" : "";
                bool showIcon = item.IsShowIcon == 1 || item.IsShowIcon == 3;
                bool showText = item.IsShowIcon != 1;
                string iconHtml = (showIcon && !string.IsNullOrEmpty(item.Icon)) ? $"<i class='nav-icon {HttpUtility.HtmlAttributeEncode(item.Icon)} mr-1'></i>" : "";
                string titleHtml = showText ? $"<span class='nav-text'><span>{HttpUtility.HtmlEncode(item.Title)}</span></span>" : "";
                string contentHtml = $"{iconHtml}{titleHtml}";

                if (item.HasChildren)
                {
                    sb.AppendLine($@"
                    <div class='submenu-item-wrapper {parentDir} {activeClass}'>
                        <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='submenu-link has-child' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                            {contentHtml} <i class='fa fa-angle-right float-right'></i>
                        </a>
                        <div class='modern-submenu side'>
                            {RenderHorizontalSubmenu(item.Children, currentUrl, parentDir, level + 1)}
                        </div>
                    </div>");
                }
                else
                {
                    sb.AppendLine($@"
                    <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='submenu-link {activeClass}' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                        {contentHtml}
                    </a>");
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// [P4 NAV-01] Sinh HTML thanh Menu dá»c (Sidebar / NavigationControl).
        /// </summary>
        public static string RenderVerticalMenu(List<MenuItemModel> items, string currentUrl, string cssClass = "")
        {
            if (items == null || items.Count == 0) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine($"<div class='gov-vertical-nav {HttpUtility.HtmlAttributeEncode(cssClass)}'>");
            sb.AppendLine("<ul class='nav flex-column gov-nav-tree'>");

            foreach (var item in items)
            {
                bool isActive = IsItemActive(item, currentUrl);
                string activeClass = isActive ? "active font-weight-bold" : "";
                string iconHtml = !string.IsNullOrEmpty(item.Icon) ? $"<i class='{HttpUtility.HtmlAttributeEncode(item.Icon)} mr-2 text-primary'></i>" : "<i class='fa fa-angle-right mr-2 text-muted'></i>";

                if (item.HasChildren)
                {
                    string collapseId = "vsub_" + item.Id.Replace("-", "_");
                    sb.AppendLine($@"
                    <li class='nav-item has-treeview {(isActive ? "menu-open" : "")}'>
                        <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='nav-link {activeClass} d-flex justify-content-between align-items-center' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                            <span>{iconHtml} {HttpUtility.HtmlEncode(item.Title)}</span>
                            <span class='badge badge-light badge-pill ml-auto toggle-icon' data-toggle='collapse' data-target='#{collapseId}'>
                                <i class='fa fa-chevron-down text-70'></i>
                            </span>
                        </a>
                        <ul class='nav flex-column pl-3 collapse {(isActive ? "show" : "")}' id='{collapseId}'>");

                    foreach (var child in item.Children)
                    {
                        bool isChildActive = IsItemActive(child, currentUrl);
                        sb.AppendLine($@"
                            <li class='nav-item'>
                                <a href='{HttpUtility.HtmlAttributeEncode(child.Url)}' class='nav-link py-1 text-85 {(isChildActive ? "active text-primary font-weight-bold" : "text-secondary")}' {(child.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                                    <i class='fa fa-caret-right mr-1 text-muted'></i> {HttpUtility.HtmlEncode(child.Title)}
                                </a>
                            </li>");
                    }

                    sb.AppendLine("</ul></li>");
                }
                else
                {
                    sb.AppendLine($@"
                    <li class='nav-item'>
                        <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='nav-link {activeClass}' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                            {iconHtml} {HttpUtility.HtmlEncode(item.Title)}
                        </a>
                    </li>");
                }
            }

            sb.AppendLine("</ul></div>");
            return sb.ToString();
        }

        /// <summary>
        /// [P4 NAV-02] Sinh HTML Menu Accordion Bootstrap 4.
        /// </summary>
        public static string RenderAccordionMenu(List<MenuItemModel> items, string currentUrl, string accordionId = "accordionNav")
        {
            if (items == null || items.Count == 0) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine($"<div class='accordion gov-accordion-nav' id='{HttpUtility.HtmlAttributeEncode(accordionId)}'>");

            int i = 0;
            foreach (var item in items)
            {
                i++;
                string headingId = $"{accordionId}_head_{i}";
                string collapseId = $"{accordionId}_col_{i}";
                bool isActive = IsItemActive(item, currentUrl);
                string showClass = isActive ? "show" : "";

                sb.AppendLine("<div class='card mb-1 border-0 shadow-none'>");
                sb.AppendLine($"<div class='card-header p-0 bg-transparent border-bottom-1 brc-default-l2' id='{headingId}'>");

                if (item.HasChildren)
                {
                    sb.AppendLine($@"
                    <h2 class='mb-0'>
                        <button class='btn btn-link btn-block text-left text-95 font-bold d-flex justify-content-between align-items-center py-2 px-3 {(isActive ? "text-primary" : "text-dark")}' type='button' data-toggle='collapse' data-target='#{collapseId}' aria-expanded='{(isActive ? "true" : "false")}' aria-controls='{collapseId}'>
                            <span><i class='fa {(string.IsNullOrEmpty(item.Icon) ? "fa-folder-open text-warning" : item.Icon)} mr-2'></i> {HttpUtility.HtmlEncode(item.Title)}</span>
                            <i class='fa fa-angle-down text-80'></i>
                        </button>
                    </h2>");
                    sb.AppendLine("</div>");

                    sb.AppendLine($"<div id='{collapseId}' class='collapse {showClass}' aria-labelledby='{headingId}' data-parent='#{HttpUtility.HtmlAttributeEncode(accordionId)}'>");
                    sb.AppendLine("<div class='card-body py-1 px-3 bgc-grey-l4'>");
                    sb.AppendLine("<ul class='list-unstyled mb-0'>");

                    foreach (var child in item.Children)
                    {
                        bool isSubActive = IsItemActive(child, currentUrl);
                        sb.AppendLine($@"
                        <li class='py-1 border-bottom-1 brc-grey-l3'>
                            <a href='{HttpUtility.HtmlAttributeEncode(child.Url)}' class='text-90 {(isSubActive ? "text-primary font-weight-bold" : "text-secondary")}' {(child.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                                <i class='fa fa-angle-right mr-1 text-muted'></i> {HttpUtility.HtmlEncode(child.Title)}
                            </a>
                        </li>");
                    }

                    sb.AppendLine("</ul></div></div>");
                }
                else
                {
                    sb.AppendLine($@"
                    <h2 class='mb-0'>
                        <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='btn btn-link btn-block text-left text-95 font-bold py-2 px-3 {(isActive ? "text-primary" : "text-dark")}' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                            <i class='fa {(string.IsNullOrEmpty(item.Icon) ? "fa-file-alt text-info" : item.Icon)} mr-2'></i> {HttpUtility.HtmlEncode(item.Title)}
                        </a>
                    </h2>");
                    sb.AppendLine("</div>");
                }

                sb.AppendLine("</div>"); // card
            }

            sb.AppendLine("</div>");
            return sb.ToString();
        }

        /// <summary>
        /// [P4 NAV-02] Sinh Dropdown Quick Links.
        /// </summary>
        public static string RenderQuickLinks(List<MenuItemModel> items, string selectId = "quickLinksSelect")
        {
            if (items == null || items.Count == 0) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine($"<div class='form-group mb-0 gov-quick-links'>");
            sb.AppendLine($"<select id='{HttpUtility.HtmlAttributeEncode(selectId)}' class='form-control select2-quick-links' onchange='if(this.value && this.value!=\"#\") window.open(this.value, \"_blank\");'>");
            sb.AppendLine("<option value=''>-- Chá»n liÃªn káº¿t nhanh --</option>");

            foreach (var item in items)
            {
                sb.AppendLine($"<option value='{HttpUtility.HtmlAttributeEncode(item.Url)}'>{HttpUtility.HtmlEncode(item.Title)}</option>");
                if (item.HasChildren)
                {
                    foreach (var child in item.Children)
                    {
                        sb.AppendLine($"<option value='{HttpUtility.HtmlAttributeEncode(child.Url)}'>&nbsp;&nbsp;&nbsp;â†³ {HttpUtility.HtmlEncode(child.Title)}</option>");
                    }
                }
            }

            sb.AppendLine("</select></div>");
            return sb.ToString();
        }

        /// <summary>
        /// [P4 NAV-02] Sinh danh sÃ¡ch liÃªn káº¿t Footer.
        /// </summary>
        public static string RenderFooterLinks(List<MenuItemModel> items)
        {
            if (items == null || items.Count == 0) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine("<ul class='list-unstyled gov-footer-links mb-0'>");
            foreach (var item in items)
            {
                sb.AppendLine($@"
                <li class='mb-1'>
                    <a href='{HttpUtility.HtmlAttributeEncode(item.Url)}' class='text-muted text-90' {(item.IsExternal ? "target='_blank' rel='noopener noreferrer'" : "")}>
                        <i class='fa fa-angle-right mr-1 text-primary'></i> {HttpUtility.HtmlEncode(item.Title)}
                    </a>
                </li>");
            }
            sb.AppendLine("</ul>");
            return sb.ToString();
        }

        private static bool IsItemActive(MenuItemModel item, string currentUrl)
        {
            if (string.IsNullOrEmpty(currentUrl) || string.IsNullOrEmpty(item.Url) || item.Url == "#") return false;
            string cUrl = currentUrl.Trim().ToLowerInvariant();
            string iUrl = item.Url.Trim().ToLowerInvariant();
            if (cUrl == iUrl) return true;

            // Kiá»ƒm tra con chÃ¡u cÃ³ active khÃ´ng
            if (item.HasChildren && item.Children.Any(c => IsItemActive(c, currentUrl)))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// XÃ³a cache menu toÃ n bá»™ hoáº·c theo portalId.
        /// </summary>
        public static void ClearCache(int portalId = 0)
        {
            var enumerator = HttpRuntime.Cache.GetEnumerator();
            var keysToRemove = new List<string>();

            while (enumerator.MoveNext())
            {
                string key = enumerator.Key?.ToString();
                if (key != null && key.StartsWith("DynamicMenu_"))
                {
                    keysToRemove.Add(key);
                }
            }

            foreach (var k in keysToRemove)
            {
                HttpRuntime.Cache.Remove(k);
            }
        }

        #endregion
    }
}


