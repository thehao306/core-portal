using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.WebApp.Services;
using TSFramework.App.Attributes;
using TSFramework.App.Principals;

namespace CenIT.CMS.WebApp.Controllers
{
    /// <summary>
    /// [P2 UI-01 & UI-02] Controller trung tâm hiển thị trang động theo mô hình DNN.
    /// Điều phối Skin Layout, Container, kiểm tra quyền hạn ATTT (fn_Sys_HasPagePermission)
    /// và tích hợp Visual Page Builder (Top Bar & Offcanvas Drawer).
    /// </summary>
    [AllowAnonymous]
    public class PortalPageController : AppController
    {
        private readonly SysPageCache _pageCl;
        private readonly SysPagePanelCache _panelCl;
        private readonly SysPagePanelControlCache _controlCl;
        private readonly SysConfigCache _sysConfigCache;

        private static readonly string[] AllowedSkinLayouts = new[]
        {
            "HomeLayout", "TwoColRight", "TwoColLeft", "ThreeCol", "FullWidth"
        };

        private static readonly string[] AllowedContainers = new[]
        {
            "DefaultBox", "Blank", "GovAccentBox"
        };

        public PortalPageController()
        {
            _pageCl = new SysPageCache();
            _panelCl = new SysPagePanelCache();
            _controlCl = new SysPagePanelControlCache();
            _sysConfigCache = new SysConfigCache();
        }

        [HttpGet]
        public ActionResult Render(string pageId = null, string pageKey = null, string culture = "vi-vn",
                                   string cate = null, string slug = null, string article = null,
                                   string id = null, string detail = null, string skinLayout = null)
        {
            try
            {
                // 1. Phục hồi SysPageModel từ PageId hoặc PageKey
            SysPageModel pageModel = null;
            Guid gPageId;
            if (!string.IsNullOrEmpty(pageId) && Guid.TryParse(pageId, out gPageId))
            {
                pageModel = _pageCl.GetById(gPageId);
            }

            if (pageModel == null && !string.IsNullOrEmpty(pageKey))
            {
                pageModel = _pageCl.GetByKey(pageKey);
            }

            if (pageModel == null)
            {
                pageModel = _pageCl.GetHomePage();
            }

            if (pageModel == null || !pageModel.PageId.HasValue)
            {
                return HttpNotFound("Không tìm thấy trang yêu cầu.");
            }

            // 2. Kiểm tra tính kích hoạt của trang
            if (!pageModel.IsActive && !(User?.IsEditor ?? false))
            {
                return HttpNotFound("Trang hiện đang tạm khóa hoặc không hoạt động.");
            }

            // 3. Kiểm tra quyền hạn ATTT: Deny Wins, phân cấp qua fn_Sys_HasPagePermission (SEC-06 & UI-01)
            int userId = (User as AppPrincipal)?.UserId ?? 0;
            bool canView = PagePermissionService.HasPermission(pageModel.PageId.Value, userId, "VIEW");
            if (!canView)
            {
                if (userId <= 0)
                {
                    return Redirect("/account/login?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                }
                return new HttpStatusCodeResult(403, "Bạn không có quyền truy cập trang này.");
            }

            // 4. Nạp cấu trúc Panel & Control
            pageModel.ListPanels = _panelCl.GetViaPage(pageModel.PageId);
            if (pageModel.ListPanels != null)
            {
                pageModel.ListPanels.ForEach(p =>
                {
                    var controls = _controlCl.GetViaPanel(pageModel.PageId, p.PanelId);
                    if (controls != null && controls.Count > 0)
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

            // 5. Chuyển tiếp tham số URL xuống PageModel & ViewBag (UI-02)
            pageModel.Cate = cate;
            pageModel.Article = slug ?? article ?? id ?? detail;

            ViewBag.Cate = cate;
            ViewBag.Slug = slug ?? article;
            ViewBag.Article = slug ?? article;
            ViewBag.Id = id;
            ViewBag.Detail = detail;
            ViewBag.Culture = culture ?? "vi-vn";
            ViewBag.Controls = LstControls;

            // 6. Thiết lập Tiêu đề & Thẻ Meta SEO
            ViewBag.Title = !string.IsNullOrWhiteSpace(pageModel.MetaTitle)
                ? pageModel.MetaTitle
                : $"{pageModel.PageName} - Portal Trung tâm";

            #region Meta Tags
            try
            {
                var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default")?.ConfigValue ?? "/Contents/Base/imgs/favicon.png";
                TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Home_PageType")?.ConfigValue ?? "website";
                TempData["PageTitle"] = ViewBag.Title;
                TempData["Description"] = !string.IsNullOrWhiteSpace(pageModel.MetaDescription) ? pageModel.MetaDescription : pageModel.PageName;
                TempData["Keywords"] = !string.IsNullOrWhiteSpace(pageModel.MetaKeywords) ? pageModel.MetaKeywords : pageModel.PageKey;
                TempData["Url"] = Request.Url.AbsoluteUri;
                TempData["SiteName"] = Request.Url.Host;
                TempData["Image"] = $"{Request.Url.GetLeftPart(UriPartial.Authority)}{anhDaiDien}";
                TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(UriPartial.Authority)}{anhDaiDien}";
            }
            catch
            {
                // Bỏ qua lỗi meta nếu cache rỗng
            }
            #endregion

            // 7. Xác định Skin Layout hiển thị (UI-05)
            string layoutName = !string.IsNullOrWhiteSpace(skinLayout)
                ? skinLayout
                : (!string.IsNullOrWhiteSpace(pageModel.SkinSrc) ? pageModel.SkinSrc : (pageModel.IsHomePage ? "HomeLayout" : "TwoColRight"));

            // Whitelist kiểm tra bảo mật layout name
            if (!AllowedSkinLayouts.Contains(layoutName))
            {
                layoutName = pageModel.IsHomePage ? "HomeLayout" : "TwoColRight";
            }

            string layoutPath = $"~/Views/Skins/_Default/Layouts/{layoutName}.cshtml";
            if (!System.IO.File.Exists(Server.MapPath(layoutPath)))
            {
                layoutName = "HomeLayout";
                layoutPath = "~/Views/Skins/_Default/Layouts/HomeLayout.cshtml";
            }

            ViewBag.CurrentLayout = layoutName;
            ViewBag.LayoutPath = layoutPath;

            return View("~/Views/PortalPage/Render.cshtml", pageModel);
        }
        catch (Exception ex)
        {
            try
            {
                System.IO.File.WriteAllText(Server.MapPath("~/App_Data/portal_render_error.log"), ex.ToString());
            }
            catch { }
            throw;
        }
    }

        #region Visual Page Builder AJAX APIs (UI-07 & UI-08)

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AjaxOnly]
        public ActionResult ChangeSkinLayout(Guid pageId, string skinLayout)
        {
            int userId = (User as AppPrincipal)?.UserId ?? 0;
            if (!(User?.IsEditor ?? false) || !PagePermissionService.HasPermission(pageId, userId, "EDIT"))
            {
                return Json(new { status = false, message = "Bạn không có quyền thay đổi bố cục của trang này." });
            }

            if (!AllowedSkinLayouts.Contains(skinLayout))
            {
                return Json(new { status = false, message = "Tên bố cục Skin không hợp lệ trong danh mục cho phép." });
            }

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["CMSConn"]?.ConnectionString;
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("UPDATE Sys_Pages SET SkinSrc = @SkinSrc, LastModifiedOn = GETDATE() WHERE PageId = @PageId", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@SkinSrc", SqlDbType.VarChar, 250) { Value = skinLayout });
                    cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.UniqueIdentifier) { Value = pageId });
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // Xóa cache trang
                HttpRuntime.Cache.Remove("SysPagesCache");

                return Json(new { status = true, message = $"Đã chuyển đổi bố cục sang '{skinLayout}' thành công!" });
            }
            catch (Exception)
            {
                return Json(new { status = false, message = "Đã xảy ra lỗi hệ thống khi lưu bố cục trang." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AjaxOnly]
        public ActionResult ChangeContainer(Guid pageId, Guid controlId, string containerSrc)
        {
            int userId = (User as AppPrincipal)?.UserId ?? 0;
            if (!(User?.IsEditor ?? false) || !PagePermissionService.HasPermission(pageId, userId, "EDIT"))
            {
                return Json(new { status = false, message = "Bạn không có quyền sửa khung Container trên trang này." });
            }

            if (!AllowedContainers.Contains(containerSrc))
            {
                return Json(new { status = false, message = "Mẫu Container không nằm trong danh mục cho phép." });
            }

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["CMSConn"]?.ConnectionString;
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("UPDATE Sys_PagePanelControls SET ContainerSrc = @ContainerSrc, LastModifiedOn = GETDATE() WHERE PageId = @PageId AND ControlId = @ControlId", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ContainerSrc", SqlDbType.VarChar, 250) { Value = containerSrc });
                    cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.UniqueIdentifier) { Value = pageId });
                    cmd.Parameters.Add(new SqlParameter("@ControlId", SqlDbType.UniqueIdentifier) { Value = controlId });
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { status = true, message = $"Đã áp dụng Container '{containerSrc}' cho module." });
            }
            catch (Exception)
            {
                return Json(new { status = false, message = "Đã xảy ra lỗi hệ thống khi đổi khung Container." });
            }
        }

        #endregion
    }
}
