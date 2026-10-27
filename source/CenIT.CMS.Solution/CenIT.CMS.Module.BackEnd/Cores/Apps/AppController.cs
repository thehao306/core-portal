using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerHTML;
using CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.XemLuotTruyCap;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.XemLuotTruyCap;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Web.Routing;
using System.Xml;
using System.Xml.Serialization;
using TSFramework.App.Attributes;
using TSFramework.App.BaseApps;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Cores.Apps
{
    public class AppController : BaseController
    {
        private const string SESSION_KEY_MODULE_WIDGET = "ModuleWidgetForUser{0}";
        private readonly SysMenuCache _sysMenuCache;
        private readonly SysModuleCache _sysModuleCache;
        private Dictionary<string, List<SysPanelModuleModel>> _mappingModuleWidget;
        protected List<ControlSetting> LstControls;

        private readonly MenuHeaderCache _headMenuCache;
        private readonly SysPageCache _pageCl;
        private readonly SysPagePanelCache _panelCl;
        private readonly SysPagePanelControlCache _controlCl;

        private readonly ManagerHTMLBiz _htmlBl;
        private readonly SysConfigCache _sysConfigCache;

        private readonly QTTBQuanLyTagCache _tagCache;
        private readonly LuotTruyCapCache _luotTruyCapCache;

        protected string PageKey;
        protected List<Guid?> DefaultPanels;
        protected List<SlideModel> SlidesOnTop;

        private readonly string _templateConfigPath = ConfigurationManager.AppSettings["TemplateConfigPath"];

        protected string BannerCssFile = ""; // admin sẽ chọn trong ConfigSkin (CSS Banner)
        private readonly string _bannerCssConfigPath = ConfigurationManager.AppSettings["BannerCssConfigPath"]; // xml chứa danh sách [/Configs/Modules/BackEnd/ConfigSkin/BannerCss.xml]
        private readonly string _bannerCssFolderPath = (ConfigurationManager.AppSettings["BannerCssFolderPath"] ?? "/Contents/BannerCss"); // folder chứa file css
        protected string culture;

        public AppController()
        {
            _pageCl = new SysPageCache();
            _panelCl = new SysPagePanelCache();
            _controlCl = new SysPagePanelControlCache();

            _sysModuleCache = new SysModuleCache();
            _sysMenuCache = new SysMenuCache();
            _headMenuCache = new MenuHeaderCache();

            _htmlBl = new ManagerHTMLBiz();
            _sysConfigCache = new SysConfigCache();

             _tagCache = new QTTBQuanLyTagCache();
            _luotTruyCapCache = new LuotTruyCapCache();

            #region Menu Header
            // var culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";

            // var lstHeadMenu = _headMenuCache.GetMenuViaType(null, "HORIZONTAL", culture);
            // ViewBag.HeadMenus = CreateLevelHeadMenu_Modern(lstHeadMenu.Where(m => m.ParentID == 0 || m.ParentID == null).ToList());

            #endregion

            ReadControlConfig();

            #region Init Config Skin

            #region Head Slide

            ReadHeadSlideShowConfig();

            ViewData["SlidesOnTop"] = SlidesOnTop;

            #endregion

            #region CSS Banner

            ReadBannerCssFileFromConfig();

            ViewData["BannerCssFile"] = BannerCssFile;

            #endregion

            #region Config Template

            var templateModel = ReadXmlConfig<TemplateModel>(_templateConfigPath);
            ViewData["TemplateConfig"] = templateModel;

            #endregion

            #region Script và Style do người dùng định nghĩa

            //HTML tự cấu hình
            var styleHTML = _sysConfigCache?.GetViaKey("StyleDungChung")?.ConfigValue ?? "";
            ViewData["StyleDungChung"] = styleHTML;

            //Script tự cấu hình
            var scriptHeader = _sysConfigCache?.GetViaKey("ScriptHeader")?.ConfigValue ?? "";
            ViewData["ScriptHeader"] = scriptHeader;

            #endregion

            #endregion           
        }
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // 1️⃣ Lấy culture (LÚC NÀY ROUTE ĐÃ CÓ)
            culture = filterContext.RouteData.Values["culture"]?.ToString() ?? "vi-vn";

            // 2️⃣ Load menu
            try
            {
                var lstHeadMenu = _headMenuCache?.GetMenuViaType(
                    null,
                    "HORIZONTAL",
                    culture
                ) ?? new List<MenuHeaderModel>();
                var lstTagsFooter = ReadTagsForFooter();
                var lstLuotTruyCap = GetVisitsForFooter();
                ViewBag.HeadMenus = CreateLevelHeadMenu_Modern(
                    lstHeadMenu
                        .Where(m => m.ParentID == 0 || m.ParentID == null)
                        .ToList()
                );
                ViewBag.TagsFooter = lstTagsFooter;
                ViewBag.LuotTruyCapFooter = lstLuotTruyCap;
            }
            catch
            {
                ViewBag.HeadMenus = "";
            }
            // 3️⃣ Các xử lý chung khác (nếu có)
            //ReadControlConfig();

            base.OnActionExecuting(filterContext);
        }

        protected override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
            try
            {
                var area = filterContext.RouteData.DataTokens["area"] as string ?? filterContext.RouteData.Values["area"] as string;
                var action = filterContext.ActionDescriptor.ActionName;
                if (string.Equals(area, "Controls", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(action, "Config", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(filterContext.HttpContext.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
                {
                    var ctrlIdStr = filterContext.HttpContext.Request.Form["ControlId"] ?? filterContext.HttpContext.Request["controlId"];
                    Guid ctrlGuid;
                    if (!string.IsNullOrWhiteSpace(ctrlIdStr) && Guid.TryParse(ctrlIdStr.Trim(), out ctrlGuid) && ctrlGuid != Guid.Empty)
                    {
                        var formDataJson = Session[string.Format("Control-{0}-Config-FormData", ctrlGuid)] as string;
                        if (!string.IsNullOrWhiteSpace(formDataJson))
                        {
                            new SysControlConfigCache().Save(new SysControlConfigModel
                            {
                                ControlId = ctrlGuid,
                                ConfigControl = formDataJson
                            });
                        }
                    }
                }
            }
            catch { }
        }

        protected override IAsyncResult BeginExecute(RequestContext requestContext, AsyncCallback callback, object state)
        {
            #region Init Controls In Page
            if (string.IsNullOrEmpty(PageKey)) return base.BeginExecute(requestContext, callback, state);

            SysPageModel pageModel = _pageCl?.GetByKey(PageKey);
            if (pageModel != null)
            {
                pageModel.ListPanels = _panelCl?.GetViaPage(pageModel.PageId) ?? new List<SysPagePanelModel>();
                pageModel.ListPanels.ForEach(p =>
                {
                    var controls = _controlCl?.GetViaPanel(pageModel.PageId, p.PanelId) ?? new List<SysPagePanelControlModel>();
                    if (controls.Count > 0)
                    {
                        if (pageModel.ControlsViaPanel.ContainsKey(p.PanelId))
                        {
                            pageModel.ControlsViaPanel[p.PanelId] = controls;
                        }
                        else
                        {
                            pageModel.ControlsViaPanel.Add(p.PanelId, controls);
                        }
                    }
                });
            }
            else
            {
                pageModel = new SysPageModel
                {
                    PageId = Guid.Empty,
                    PageKey = PageKey,
                    PageName = "Cổng Thông Tin Điện Tử Trung Tâm",
                    ListPanels = new List<SysPagePanelModel>(),
                    ControlsViaPanel = new Dictionary<Guid?, List<SysPagePanelControlModel>>()
                };
            }

            ViewBag.Controls = LstControls;
            ViewBag.PageModel = pageModel;
            ViewBag.DefaultPanels = DefaultPanels;

            #endregion
            return base.BeginExecute(requestContext, callback, state);
        }

        // [PERF] Cache danh sách control (đọc từ ~37 file XML) vào HttpRuntime.Cache để KHÔNG
        // phải đọc đĩa + deserialize XML trên MỖI request (kể cả mỗi lần lazy-load control).
        private const string CACHE_KEY_CONTROLS = "AppControls_LstControlSettings";
        private static readonly object _controlsLock = new object();

        private void ReadControlConfig()
        {
            if (LstControls != null && LstControls.Count > 0) return;

            // 1) Lấy từ cache nếu có.
            var cached = System.Web.HttpRuntime.Cache[CACHE_KEY_CONTROLS] as List<ControlSetting>;
            if (cached != null) { LstControls = cached; return; }

            // 2) Chưa có -> đọc XML một lần dưới khóa (tránh nhiều request cùng đọc).
            lock (_controlsLock)
            {
                cached = System.Web.HttpRuntime.Cache[CACHE_KEY_CONTROLS] as List<ControlSetting>;
                if (cached != null) { LstControls = cached; return; }

                var list = new List<ControlSetting>();
                var pathControls = HostingEnvironment.MapPath("/Configs/Controls");
                if (pathControls != null && Directory.Exists(pathControls))
                {
                    var xmlFiles = Directory.GetFiles(pathControls, "*.xml", SearchOption.AllDirectories);
                    var serializer = new XmlSerializer(typeof(ControlSettings));
                    foreach (var xmlFile in xmlFiles)
                    {
                        using (var reader = XmlReader.Create(xmlFile))
                        {
                            var controlSettings = (ControlSettings)serializer.Deserialize(reader);
                            list.AddRange(controlSettings.Controls.ToArray());
                        }
                    }
                }

                // Cache với dependency vào thư mục -> tự làm mới khi admin sửa file control.
                System.Web.HttpRuntime.Cache.Insert(
                    CACHE_KEY_CONTROLS, list,
                    pathControls != null && Directory.Exists(pathControls)
                        ? new System.Web.Caching.CacheDependency(pathControls)
                        : null);
                LstControls = list;
            }
        }

        protected Dictionary<string, List<SysPanelModuleModel>> MappingModuleWidget
        {
            get
            {
                _mappingModuleWidget =
                    Session[string.Format(SESSION_KEY_MODULE_WIDGET, User.UserName)] as
                        Dictionary<string, List<SysPanelModuleModel>> ??
                    new Dictionary<string, List<SysPanelModuleModel>>();
                return _mappingModuleWidget;
            }
            set
            {
                Session[string.Format(SESSION_KEY_MODULE_WIDGET, User.UserName)] = value;
                _mappingModuleWidget = value;
            }
        }

        #region Function For Menu

        [ChildActionOnly]
        [ActionType(Type = EnumActionType.View)]
        [AllowAnonymous]
        public ActionResult Menu()
        {
            var appMenus = _sysMenuCache.GetByUserName(User?.UserName);
            var viewMenus = GetViewMenus(appMenus);
            return PartialView("~/Views/Shared/BackEnd/_Menu.cshtml", CreateViewMenu(viewMenus));
            //return PartialView("_Menu", CreateViewMenu(viewMenus));
        }

        [NonAction]
        public List<SysMenuViewModel> GetUserMenuTree()
        {
            var appMenus = _sysMenuCache.GetByUserName(User?.UserName);
            return GetViewMenus(appMenus);
        }

        [NonAction]
        public List<SysMenuViewModel> GetViewMenus(List<SysMenuModel> data, int menuParentId = 0)
        {
            var viewMenus = new List<SysMenuViewModel>();

            if (data == null) return viewMenus;
            var appMenus = menuParentId == 0
                ? data.Where(mn => !mn.ParentId.HasValue || mn.ParentId.Value == 0).ToList()
                : data.Where(mn => mn.ParentId == menuParentId).ToList();

            foreach (var item in appMenus)
                viewMenus.Add(new SysMenuViewModel
                {
                    Depth = item.Depth,
                    ModuleName = item.ModuleName,
                    FunctionActionId = item.FunctionActionId.GetValueOrDefault(),
                    Icon = item.Icon,
                    Id = item.MenuId,
                    LevelMenu = item.LevelMenu.GetValueOrDefault(),
                    Link = item.Link,
                    Name = item.Name,
                    Position = item.Position.GetValueOrDefault(),
                    Childs = GetViewMenus(data, item.MenuId)
                });

            return viewMenus;
        }

        [NonAction]
        public string CreateViewMenu(List<SysMenuViewModel> data)
        {
            var dataHtml = new StringBuilder();
            if (data == null) return dataHtml.ToString();
            foreach (var menu in data)
            {
                var safeTitle = System.Web.HttpUtility.HtmlAttributeEncode(menu.Name ?? string.Empty);
                dataHtml.Append(menu.Childs.Count > 0
                    ? $"<li class=\"nav-item\" id=\"{menu.Id}\"><a href=\"#\" class=\"nav-link dropdown-toggle collapsed\" title=\"{safeTitle}\"><i class=\"nav-icon {menu.Icon}\"></i><span class=\"nav-text fadeable\"><span>{menu.Name}</span></span><b class=\"caret fa fa-angle-left rt-n90\"></b></a><div class=\"hideable submenu collapse\"><ul class=\"submenu-inner\">{CreateViewMenu(menu.Childs)}</ul></div><b class=\"sub-arrow\"></b></li>"
                    : $"<li class=\"nav-item\" id=\"{menu.Id}\"><a href=\"{menu.Link}\" class=\"nav-link\" name=\"{menu.Depth}\" title=\"{safeTitle}\"><i class=\"nav-icon {menu.Icon}\"></i><span class=\"nav-text\"><span>{menu.Name}</span></span></a></li>");
            }

            return dataHtml.ToString();
        }

        #endregion

        [NonAction]
        protected void InitModulePanel()
        {
            var listModuleContentPanels = _sysModuleCache.GetByUser(User.UserName);
            var mappingModuleWidget = new Dictionary<string, List<SysPanelModuleModel>>();
            listModuleContentPanels?.ForEach(m =>
            {
                var listModules = new List<SysPanelModuleModel>
                {
                    new SysPanelModuleModel
                    {
                        ModuleName = m.ModuleName,
                        ModuleView = m.ModuleView,
                        AssemblyName = m.AssemblyName,
                        MainController = m.MainController,
                        ModuleId = m.ModuleId,
                        OrderBy = m.OrderBy
                    }
                };
                if (mappingModuleWidget.ContainsKey(m.ContentPanelName))
                    mappingModuleWidget[m.ContentPanelName].AddRange(listModules);
                else
                    mappingModuleWidget.Add(m.ContentPanelName, listModules);
            });
            MappingModuleWidget = mappingModuleWidget;
        }

        #region Function For Skin

        // [PERF] Đọc + deserialize 1 file XML CÓ CACHE (theo đường dẫn), tự làm mới khi file đổi.
        private static T LoadXmlCached<T>(string absolutePath) where T : class
        {
            if (string.IsNullOrEmpty(absolutePath) || !System.IO.File.Exists(absolutePath)) return null;
            var cacheKey = "AppXmlCfg::" + typeof(T).FullName + "::" + absolutePath.ToLowerInvariant();
            var cached = System.Web.HttpRuntime.Cache[cacheKey] as T;
            if (cached != null) return cached;

            using (var reader = XmlReader.Create(absolutePath))
            {
                var obj = (T)new XmlSerializer(typeof(T)).Deserialize(reader);
                if (obj != null)
                    System.Web.HttpRuntime.Cache.Insert(cacheKey, obj,
                        new System.Web.Caching.CacheDependency(absolutePath));
                return obj;
            }
        }

        private void ReadHeadSlideShowConfig()
        {
            if (SlidesOnTop != null && SlidesOnTop.Count > 0) return;
            SlidesOnTop = SlidesOnTop ?? new List<SlideModel>();

            var xmlConfigPath = HostingEnvironment.MapPath("/Configs/Modules/BackEnd/ConfigSkin/TopSilde.xml");
            var slideConfig = LoadXmlCached<SlideShowModel>(xmlConfigPath);
            if (slideConfig?.ListSlides != null)
                SlidesOnTop.AddRange(slideConfig.ListSlides.ToArray());
        }

        private void ReadBannerCssFileFromConfig()
        {
            if (BannerCssFile != "" && BannerCssFile.Length > 0) return; // nếu đã có giá trị thì dừng
            BannerCssFile = (string.IsNullOrEmpty(BannerCssFile) ? "/Views/Skins/_Default/_Banner.css" : BannerCssFile); // giá trị mặc định
            var xmlConfigPath = HostingEnvironment.MapPath(_bannerCssConfigPath);
            if (string.IsNullOrEmpty(xmlConfigPath) || !System.IO.File.Exists(xmlConfigPath)) return;

            // [PERF] Cache kết quả (tên file CSS banner) theo file cấu hình, tránh load XmlDocument mỗi request.
            var cacheKey = "AppBannerCss::" + xmlConfigPath.ToLowerInvariant();
            var cachedCss = System.Web.HttpRuntime.Cache[cacheKey] as string;
            if (cachedCss != null) { BannerCssFile = cachedCss; return; }

            XmlDocument doc = new XmlDocument();
            doc.Load(xmlConfigPath);
            XmlNode node = doc.SelectSingleNode("/CssBanners/CssFile[@apply='true']"); // tìm dữ liệu đã được chọn
            var attr = node?.Attributes?["filename"];
            if (attr != null)
                BannerCssFile = Path.Combine(_bannerCssFolderPath, attr.Value);

            System.Web.HttpRuntime.Cache.Insert(cacheKey, BannerCssFile,
                new System.Web.Caching.CacheDependency(xmlConfigPath));
        }

        private T ReadXmlConfig<T>(string configPath) where T : class
        {
            // [PERF] Có cache theo file (trước đây đọc + deserialize XML mỗi request).
            var xmlConfigPath = HostingEnvironment.MapPath(configPath);
            return LoadXmlCached<T>(xmlConfigPath) ?? default(T);
        }

        #endregion

        #region Extend Function Process For Head Menu

        private string CreateLevelHeadMenu_BK(List<MenuHeaderModel> lstHeadMenus, int iLevel = 1)
        {
            var htmlHeadMenuBuilder = new StringBuilder();
            foreach (var headMenu in lstHeadMenus.OrderBy(m => m.Position))
            {
                var htmlChildMenu = string.Empty;
                var hasChilds = false;
                var lstChildHeadMenus = _headMenuCache.GetAll(headMenu.Menu_ID, "HORIZONTAL");
                var iconCaret = iLevel > 1 ? "<b class='caret fa fa-angle-right rt-n90'></b>" : "<b class='caret fa fa-angle-left rt-n90'></b>";
                if (lstChildHeadMenus.Count > 0)
                {
                    hasChilds = true;
                    htmlChildMenu = $"<div class='hideable submenu {(iLevel > 1 ? "menu-right" : "")} collapse'><ul class='submenu-inner'>{CreateLevelHeadMenu_BK(lstChildHeadMenus, iLevel + 1)}</ul></div>";
                }
                if (headMenu.IsShowIcon == 1) //Only Icon
                {
                    htmlHeadMenuBuilder.AppendLine($"<li class='nav-item'><a href='{headMenu.LinkURL}' class='nav-link {(hasChilds ? "dropdown-toggle" : "")}'><i class='nav-icon {headMenu.Icon}'></i>{(hasChilds ? iconCaret : "")}</a>{htmlChildMenu}<b class='sub-arrow'></b></li>");
                }
                else if (headMenu.IsShowIcon == 2) //Only Text
                {
                    htmlHeadMenuBuilder.AppendLine($"<li class='nav-item'><a href='{headMenu.LinkURL}' class='nav-link {(hasChilds ? "dropdown-toggle" : "")}'>{(iLevel > 1 ? (hasChilds ? iconCaret : "") : "")}<span class='nav-text fadeable'><span>{headMenu.NameMenu}</span></span>{(iLevel > 1 ? "" : (hasChilds ? iconCaret : ""))}</a>{htmlChildMenu}<b class='sub-arrow'></b></li>");
                }
                else if (headMenu.IsShowIcon == 3) //Both Icon and Text
                {
                    htmlHeadMenuBuilder.AppendLine($"<li class='nav-item'><a href='{headMenu.LinkURL}' class='nav-link {(hasChilds ? "dropdown-toggle" : "")}'><i class='nav-icon {headMenu.Icon}'></i>{(iLevel > 1 ? (hasChilds ? iconCaret : "") : "")}<span class='nav-text fadeable'><span>{headMenu.NameMenu}</span></span>{(iLevel > 1 ? "" : (hasChilds ? iconCaret : ""))}</a>{htmlChildMenu}<b class='sub-arrow'></b></li>");
                }
            }

            return htmlHeadMenuBuilder.ToString();
        }
        private string CreateLevelHeadMenu_Modern(List<MenuHeaderModel> lstHeadMenus, int iLevel = 0, string directMenu = null)
        {
            var midMenu = lstHeadMenus.Count >= 6 ? lstHeadMenus.Count / 2 + 1 : (lstHeadMenus.Count > 3 ? lstHeadMenus.Count - 2 : -1);

            var htmlBuilder = new StringBuilder();
            var idx = 0;
           
            foreach (var headMenu in lstHeadMenus.OrderBy(m => m.Position))
            {
                var lstChilds = _headMenuCache.GetMenuViaType(headMenu.Menu_ID, "HORIZONTAL", culture);
                var hasChilds = lstChilds.Count > 0;

                string currentDirection = iLevel > 0 ? (directMenu ?? "") : (midMenu > 0 && idx >= midMenu && hasChilds ? "submenu-reverse" : "");

                string iconHtml = !string.IsNullOrEmpty(headMenu.Icon) ? $"<i class='nav-icon {headMenu.Icon} mr-1'></i>" : "";
                string textHtml = $"<span class='nav-text'><span>{headMenu.NameMenu}</span></span>";
                string contentHtml = "";

                if (headMenu.IsShowIcon == 1) contentHtml = iconHtml; 
                else if (headMenu.IsShowIcon == 2) contentHtml = textHtml;
                else contentHtml = $"{iconHtml}{textHtml}"; 

                string caretHtml = "";
                if (hasChilds)
                {
                    caretHtml = iLevel == 0 ? " <i class='fa fa-angle-down ml-1' style='font-size:0.8em'></i>"
                                            : " <i class='fa fa-angle-right float-right'></i>";
                }

                if (iLevel == 0)
                {
                    if (hasChilds)
                    {
                        htmlBuilder.AppendLine($@"
                        <div class='nav-item-group {currentDirection}'>
                            <a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='nav-link dropdown-toggle'>
                                {contentHtml} {caretHtml}
                            </a>
                            <div class='modern-submenu'>
                                {CreateLevelHeadMenu_Modern(lstChilds, iLevel + 1, currentDirection)}
                            </div>
                        </div>");
                    }
                    else
                    {
                        htmlBuilder.AppendLine($"<a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='nav-link'>{contentHtml}</a>");
                    }
                }
                else
                {
                    if (hasChilds)
                    {
                        htmlBuilder.AppendLine($@"
                        <div class='submenu-item-wrapper {currentDirection}'>
                            <a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='submenu-link has-child'>
                                {contentHtml} {caretHtml}
                            </a>
                            <div class='modern-submenu side'>
                                {CreateLevelHeadMenu_Modern(lstChilds, iLevel + 1, currentDirection)}
                            </div>
                        </div>");
                    }
                    else
                    {
                        htmlBuilder.AppendLine($@"
                        <a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='submenu-link'>
                            {contentHtml}
                        </a>");
                    }
                }

                idx++;
            }

            return htmlBuilder.ToString();
        }
        
        private string CreateLevelHeadMenu(List<MenuHeaderModel> lstHeadMenus, int iLevel = 0, string directMenu = null)
        {
            var midMenu = lstHeadMenus.Count >= 6 ? lstHeadMenus.Count / 2 + 1 : (lstHeadMenus.Count > 3 ? lstHeadMenus.Count - 2 : -1);
            var htmlHeadMenuBuilder = new StringBuilder();
            var idx = 0;
            foreach (var headMenu in lstHeadMenus.OrderBy(m => m.Position))
            {
                var htmlChildMenu = string.Empty;
                var lstChildHeadMenus = _headMenuCache.GetMenuViaType(headMenu.Menu_ID, "HORIZONTAL", culture);
                var hasChilds = lstChildHeadMenus.Count > 0;

                directMenu = iLevel > 0 ? (directMenu ?? string.Empty) : (midMenu > 0 && idx >= midMenu && hasChilds ? "submenu-right" : "");

                if (lstChildHeadMenus.Count > 0)
                {
                    htmlChildMenu = $"<div class='hideable submenu collapse'><ul class='submenu-inner'>{CreateLevelHeadMenu(lstChildHeadMenus, iLevel + 1, directMenu)}</ul></div>";
                }

                if (headMenu.IsShowIcon == 1) //Only Icon
                {
                    htmlHeadMenuBuilder.AppendLine($"<li class='nav-item {directMenu}'><a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='nav-link {(hasChilds ? "dropdown -toggle" : "")}'><i class='nav-icon {headMenu.Icon}'></i>{(hasChilds ? "<b class='caret fa fa-angle-left rt-n90'></b>" : "")}</a>{htmlChildMenu}<b class='sub-arrow'></b></li>");
                }
                else if (headMenu.IsShowIcon == 2) //Only Text
                {
                    htmlHeadMenuBuilder.AppendLine($"<li class='nav-item {directMenu}'><a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='nav-link {(hasChilds ? "dropdown-toggle" : "")}'><span class='nav-text fadeable'><span>{headMenu.NameMenu}</span></span>{(hasChilds ? "<b class='caret fa fa-angle-left rt-n90'></b>" : "")}</a>{htmlChildMenu}<b class='sub-arrow'></b></li>");
                }
                else if (headMenu.IsShowIcon == 3) //Both Icon and Text
                {
                    htmlHeadMenuBuilder.AppendLine($"<li class='nav-item {directMenu}'><a href='{headMenu.LinkURL}' onclick='location.href=this.href' class='nav-link {(hasChilds ? "dropdown-toggle" : "")}'><i class='nav-icon {headMenu.Icon}'></i><span class='nav-text fadeable'><span>{headMenu.NameMenu}</span></span>{(hasChilds ? "<b class='caret fa fa-angle-left rt-n90'></b>" : "")}</a>{htmlChildMenu}<b class='sub-arrow'></b></li>");
                }

                idx++;
            }

            return htmlHeadMenuBuilder.ToString();
        }

        #endregion

        #region Function Read Information for Footer
        private List<QTTBQuanLyTagModel> ReadTagsForFooter()
        {
            int total;
            var data = _tagCache.Get(out total);
            return data;
        }

        private LuotTruyCapModel GetVisitsForFooter()
        {
            var currentConfigLuotTruyCap = _luotTruyCapCache.Get();
            return currentConfigLuotTruyCap;
        }
        #endregion
        #region Extend Function Sanitized

        [NonAction]
        /// loại bỏ các ký tự nhạy cảm, thay đổi chuỗi lùi thư mục và các ký tự không an toàn URI như: 
        /// [ ",',?,=,&,;,:,@,#,%,|,^,~,{,},\,/,[,],< và >,`(ký tự ngược); ký tự điều khiển: từ 0 đến 31, và 127 ]
        public string TextSanitized(string text)
        {
            text = text.Trim();
            string invalidChars = new string(Path.GetInvalidFileNameChars()); // các ký tự nhạy cảm
            string invalidCharsAdditional = @"[^a-zA-Z0-9\._-]"; // thêm các ký tự cần loại bỏ bổ sung
            string cleanName = Regex.Replace(text, string.Format("[{0}]", Regex.Escape(invalidChars)), "");
            cleanName = Regex.Replace(cleanName, invalidCharsAdditional, "");
            // loại bỏ các ký tự nhạy cảm 
            text = cleanName;
            // loại bỏ các chuỗi lùi thư mục ".."
            text = text.Replace("..", "_");
            /*            
            text = Uri.EscapeUriString(text); // mã hóa URL an toàn
            */

            return text;
        }

        /// <summary>
        /// [ATTT SEC-FILE-01] Kiểm tra an toàn một tệp upload theo WHITELIST:
        ///   1) Phần mở rộng phải nằm trong danh sách cho phép (tách mảng, không dùng Contains chuỗi).
        ///   2) Nội dung thật (magic bytes) phải khớp với phần mở rộng — chống đổi tên webshell thành .jpg.
        ///   3) Tên tệp không chứa ký tự nhạy cảm / path traversal.
        /// Trả về true nếu an toàn; ngược lại error chứa lý do.
        /// </summary>
        /// <param name="file">Tệp upload.</param>
        /// <param name="allowedExtensionsCsv">Danh sách phần mở rộng cho phép, ví dụ ".jpg,.png,.pdf".</param>
        /// <param name="error">Thông báo lỗi khi không hợp lệ.</param>
        /// <summary>
        /// [ATTT SEC-FILE-01] Overload không cần out param (tương thích C# 6): trả về true nếu an toàn.
        /// </summary>
        [NonAction]
        protected bool IsSafeUpload(System.Web.HttpPostedFileBase file, string allowedExtensionsCsv)
        {
            string error;
            return IsSafeUpload(file, allowedExtensionsCsv, out error);
        }

        [NonAction]
        protected bool IsSafeUpload(System.Web.HttpPostedFileBase file, string allowedExtensionsCsv, out string error)
        {
            error = null;
            if (file == null || file.ContentLength <= 0) { error = "Tập tin rỗng."; return false; }

            var fileName = Path.GetFileName(file.FileName ?? string.Empty);
            var ext = (Path.GetExtension(fileName) ?? string.Empty).ToLowerInvariant();

            if (string.IsNullOrEmpty(ext)) { error = "Tập tin không có phần mở rộng hợp lệ."; return false; }

            // (1) Whitelist — tách mảng, so khớp CHÍNH XÁC (không dùng Contains trên chuỗi ghép).
            var allowed = (allowedExtensionsCsv ?? string.Empty)
                .ToLowerInvariant()
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (!allowed.Contains(ext)) { error = $"Định dạng {ext} không được phép."; return false; }

            // (3) Tên tệp không chứa ký tự nhạy cảm / ".."
            if (!ValidSensitiveCharacters(Path.GetFileNameWithoutExtension(fileName)))
            { error = "Tên tập tin chứa ký tự không hợp lệ."; return false; }

            // (2) Magic bytes phải khớp phần mở rộng.
            if (!MagicBytesMatch(file, ext, out error)) return false;

            return true;
        }

        /// <summary>
        /// Đọc vài byte đầu để xác minh loại tệp thật khớp với phần mở rộng.
        /// </summary>
        [NonAction]
        private static bool MagicBytesMatch(System.Web.HttpPostedFileBase file, string ext, out string error)
        {
            error = null;
            try
            {
                var head = new byte[16];
                var pos = file.InputStream.CanSeek ? file.InputStream.Position : 0;
                if (file.InputStream.CanSeek) file.InputStream.Seek(0, SeekOrigin.Begin);
                var read = file.InputStream.Read(head, 0, head.Length);
                if (file.InputStream.CanSeek) file.InputStream.Seek(pos, SeekOrigin.Begin);
                if (read <= 0) { error = "Không đọc được nội dung tập tin."; return false; }

                switch (ext)
                {
                    case ".jpg":
                    case ".jpeg":
                        if (HeadStarts(head, read, new byte[] { 0xFF, 0xD8, 0xFF })) return true; break;
                    case ".png":
                        if (HeadStarts(head, read, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return true; break;
                    case ".gif":
                        if (HeadStarts(head, read, new byte[] { 0x47, 0x49, 0x46, 0x38 })) return true; break;
                    case ".bmp":
                        if (HeadStarts(head, read, new byte[] { 0x42, 0x4D })) return true; break;
                    case ".webp":
                        if (HeadStarts(head, read, new byte[] { 0x52, 0x49, 0x46, 0x46 })) return true; break; // RIFF....WEBP
                    case ".pdf":
                        if (HeadStarts(head, read, new byte[] { 0x25, 0x50, 0x44, 0x46 })) return true; break; // %PDF
                    case ".zip":
                    case ".docx":
                    case ".xlsx":
                    case ".pptx":
                        if (HeadStarts(head, read, new byte[] { 0x50, 0x4B, 0x03, 0x04 })
                            || HeadStarts(head, read, new byte[] { 0x50, 0x4B, 0x05, 0x06 })) return true; break; // PK..
                    case ".doc":
                    case ".xls":
                    case ".ppt":
                        if (HeadStarts(head, read, new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 })) return true; break; // OLE2
                    case ".mp4":
                    case ".m4v":
                        // ftyp box tai offset 4
                        if (read >= 8 && head[4] == 0x66 && head[5] == 0x74 && head[6] == 0x79 && head[7] == 0x70) return true; break;
                    case ".mp3":
                        if (HeadStarts(head, read, new byte[] { 0x49, 0x44, 0x33 })
                            || HeadStarts(head, read, new byte[] { 0xFF, 0xFB })) return true; break; // ID3 / MPEG
                    default:
                        // Loai khong co chu ky kiem tra: chap nhan (da qua whitelist + ten sach).
                        return true;
                }

                error = $"Nội dung tập tin không khớp định dạng {ext} (nghi ngờ giả mạo).";
                return false;
            }
            catch
            {
                error = "Không kiểm tra được nội dung tập tin.";
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra buffer head (đọc được `read` byte) có bắt đầu bằng chữ ký `sig` không.
        /// </summary>
        [NonAction]
        private static bool HeadStarts(byte[] head, int read, byte[] sig)
        {
            if (read < sig.Length) return false;
            for (var i = 0; i < sig.Length; i++)
                if (head[i] != sig[i]) return false;
            return true;
        }

        public bool ValidSensitiveCharacters(string text)
        {
            text = text.Trim();
            string invalidChars = new string(Path.GetInvalidFileNameChars()); // các ký tự nhạy cảm
            string invalidCharsAdditional = @"[^a-zA-Z0-9\._-]"; // thêm các ký tự cần loại bỏ bổ sung
            string cleanName = Regex.Replace(text, string.Format("[{0}]", Regex.Escape(invalidChars)), "");
            cleanName = Regex.Replace(cleanName, invalidCharsAdditional, "");
            // kiểm tra các ký tự nhạy cảm 
            if (text != cleanName) return false;
            // kiểm tra có chuỗi lùi thư mục ".."
            if (text.Contains("..")) return false;

            return true;
        }

        #endregion

    }
}