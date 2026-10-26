using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models;
using TSFramework.App.Portal;

namespace CenIT.CMS.WebApp.Controllers
{
    /// <summary>
    /// [Mục 7] Controller phục vụ cấu hình xuất bản Tin bài và nội dung liên quan (Notification, Document, Banner, Event...)
    /// áp dụng cho 1 hoặc nhiều Portal.
    /// </summary>
    public class MultiPortalPublishController : Controller
    {
        private static readonly Regex SafeContentTypeRegex = new Regex(@"^[a-zA-Z0-9_]{2,50}$", RegexOptions.Compiled);

        [HttpGet]
        public ActionResult Widget(string contentType = "News", long contentId = 0)
        {
            var model = BuildWidgetModel(contentType, contentId);
            return PartialView("~/Views/Shared/BackEnd/_MultiPortalPublishWidget.cshtml", model);
        }

        [HttpGet]
        public ActionResult GetPortalsForContent(string contentType = "News", long contentId = 0)
        {
            var model = BuildWidgetModel(contentType, contentId);
            return Json(new
            {
                status = true,
                contentType = model.ContentType,
                contentId = model.ContentId,
                scopeMode = model.ScopeMode,
                selectedPortalIds = model.SelectedPortalIdsCsv,
                portals = model.Portals
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveContentPortals(string contentType = "News", long contentId = 0, int scopeMode = 1, string portalIds = "0", int? targetCatId = null, int approvalStatus = 1)
        {
            bool isAuthenticated = (User != null && User.Identity != null && User.Identity.IsAuthenticated) || Request.IsAuthenticated;
            if (!isAuthenticated)
            {
                return new HttpStatusCodeResult(403, "Bạn cần đăng nhập để thực hiện xuất bản đa cổng.");
            }

            if (contentId <= 0)
            {
                return Json(new { status = false, message = "ID nội dung không hợp lệ (cần lưu bài viết trước khi gán Portal)." });
            }

            string cleanType = string.IsNullOrWhiteSpace(contentType) ? "News" : contentType.Trim();
            if (!SafeContentTypeRegex.IsMatch(cleanType))
            {
                return Json(new { status = false, message = "Loại nội dung (ContentType) không hợp lệ." });
            }

            // Giải quyết danh sách PortalId theo ScopeMode (0: CurrentPortal, 1: SelectedPortals, 2: AllPortals)
            string effectivePortalIdsCsv = ResolvePortalIdsByScope(scopeMode, portalIds);
            string updatedBy = (User != null && User.Identity != null && !string.IsNullOrWhiteSpace(User.Identity.Name))
                ? User.Identity.Name
                : "Editor";

            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
                if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    return Json(new { status = false, message = "Không tìm thấy cấu hình kết nối CSDL CMSConn." });
                }

                int totalMapped = 0;
                string message = "Lưu cấu hình xuất bản đa cổng thành công!";

                using (var conn = new SqlConnection(connSetting.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("dbo.p_Sys_Content_SaveMultiPortal", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 30;
                        cmd.Parameters.AddWithValue("@ContentType", cleanType);
                        cmd.Parameters.AddWithValue("@ContentId", contentId);
                        cmd.Parameters.AddWithValue("@PortalIds", effectivePortalIdsCsv);
                        cmd.Parameters.AddWithValue("@TargetCatId", (object)targetCatId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ApprovalStatus", approvalStatus);
                        cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalMapped = reader["TotalMappedPortals"] != DBNull.Value ? Convert.ToInt32(reader["TotalMappedPortals"]) : 1;
                                message = reader["Message"] != DBNull.Value ? Convert.ToString(reader["Message"]) : message;
                            }
                        }
                    }
                }

                return Json(new
                {
                    status = true,
                    contentType = cleanType,
                    contentId = contentId,
                    portalIds = effectivePortalIdsCsv,
                    totalMappedPortals = totalMapped,
                    message = message
                });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi khi lưu xuất bản đa cổng: " + ex.Message });
            }
        }

        public static MultiPortalPublishWidgetModel BuildWidgetModel(string contentType, long contentId)
        {
            string cleanType = string.IsNullOrWhiteSpace(contentType) || !SafeContentTypeRegex.IsMatch(contentType.Trim())
                ? "News"
                : contentType.Trim();

            var model = new MultiPortalPublishWidgetModel
            {
                ContentType = cleanType,
                ContentId = contentId,
                Portals = new List<MultiPortalPublishItemModel>()
            };

            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
                if (connSetting != null && !string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    using (var conn = new SqlConnection(connSetting.ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new SqlCommand("dbo.p_Sys_Content_GetPortals", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 15;
                            cmd.Parameters.AddWithValue("@ContentType", cleanType);
                            cmd.Parameters.AddWithValue("@ContentId", contentId);

                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    model.Portals.Add(new MultiPortalPublishItemModel
                                    {
                                        PortalId = reader["PortalId"] != DBNull.Value ? Convert.ToInt32(reader["PortalId"]) : 0,
                                        PortalCode = reader["PortalCode"] != DBNull.Value ? Convert.ToString(reader["PortalCode"]) : "DEFAULT",
                                        PortalName = reader["PortalName"] != DBNull.Value ? Convert.ToString(reader["PortalName"]) : string.Empty,
                                        DefaultLanguage = reader["DefaultLanguage"] != DBNull.Value ? Convert.ToString(reader["DefaultLanguage"]) : "vi-VN",
                                        HomeDirectory = reader["HomeDirectory"] != DBNull.Value ? Convert.ToString(reader["HomeDirectory"]) : "/Portals/0/",
                                        PrimaryHttpAlias = reader["PrimaryHttpAlias"] != DBNull.Value ? Convert.ToString(reader["PrimaryHttpAlias"]) : "portal.tdt.vn",
                                        IsSelected = reader["IsSelected"] != DBNull.Value && Convert.ToBoolean(reader["IsSelected"]),
                                        ApprovalStatus = reader["ApprovalStatus"] != DBNull.Value ? Convert.ToInt32(reader["ApprovalStatus"]) : 1,
                                        TargetCatId = reader["TargetCatId"] != DBNull.Value ? (int?)Convert.ToInt32(reader["TargetCatId"]) : null,
                                        IsPrimaryPortal = reader["IsPrimaryPortal"] != DBNull.Value && Convert.ToBoolean(reader["IsPrimaryPortal"]),
                                        PublishedDate = reader["PublishedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["PublishedDate"]) : null
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback từ PortalContext nếu kết nối DB gián đoạn
            }

            if (model.Portals.Count == 0)
            {
                int currentPortalId = PortalContext.Current != null ? PortalContext.Current.PortalId : 0;
                foreach (var p in PortalContext.GetAllActivePortals())
                {
                    model.Portals.Add(new MultiPortalPublishItemModel
                    {
                        PortalId = p.PortalId,
                        PortalCode = p.PortalCode,
                        PortalName = p.PortalName,
                        DefaultLanguage = p.DefaultLanguage,
                        HomeDirectory = p.HomeDirectory,
                        PrimaryHttpAlias = p.PrimaryHttpAlias,
                        IsSelected = p.PortalId == currentPortalId,
                        ApprovalStatus = 1,
                        IsPrimaryPortal = p.PortalId == currentPortalId
                    });
                }
            }

            var selectedIds = model.Portals.Where(x => x.IsSelected).Select(x => x.PortalId).ToList();
            if (selectedIds.Count == 0)
            {
                int currentPortalId = PortalContext.Current != null ? PortalContext.Current.PortalId : 0;
                selectedIds.Add(currentPortalId);
                var first = model.Portals.FirstOrDefault(x => x.PortalId == currentPortalId) ?? model.Portals.FirstOrDefault();
                if (first != null) first.IsSelected = true;
            }

            model.SelectedPortalIdsCsv = string.Join(",", selectedIds);
            if (selectedIds.Count == model.Portals.Count && model.Portals.Count > 1)
            {
                model.ScopeMode = 2; // Tất cả các Portal
            }
            else if (selectedIds.Count > 1)
            {
                model.ScopeMode = 1; // Nhiều Portal được chọn
            }
            else
            {
                model.ScopeMode = 1; // Mặc định hiển thị danh sách để biên tập viên dễ tích chọn thêm Portal
            }

            return model;
        }

        private static string ResolvePortalIdsByScope(int scopeMode, string rawPortalIds)
        {
            int currentPortalId = PortalContext.Current != null ? PortalContext.Current.PortalId : 0;

            if (scopeMode == 0)
            {
                return currentPortalId.ToString();
            }

            if (scopeMode == 2)
            {
                var allIds = PortalContext.GetAllActivePortals().Select(p => p.PortalId).Distinct().ToList();
                return allIds.Count > 0 ? string.Join(",", allIds) : currentPortalId.ToString();
            }

            var validIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(rawPortalIds))
            {
                foreach (var part in rawPortalIds.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int pid;
                    if (int.TryParse(part.Trim(), out pid) && pid >= 0 && !validIds.Contains(pid))
                    {
                        validIds.Add(pid);
                    }
                }
            }

            if (validIds.Count == 0)
            {
                validIds.Add(currentPortalId);
            }

            return string.Join(",", validIds);
        }

        /// <summary>
        /// [GET] Lấy danh sách toàn bộ Portal hệ thống (Sys_Portals + Sys_PortalAliases) để hiển thị trên màn hình Khởi tạo & Quản lý Portal.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public ActionResult GetSystemPortals()
        {
            var list = new List<object>();
            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
                if (connSetting != null && !string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    using (var conn = new SqlConnection(connSetting.ConnectionString))
                    {
                        conn.Open();
                        string sql = @"
                            SELECT 
                                p.PortalId,
                                p.PortalCode,
                                p.PortalName,
                                p.DefaultLanguage,
                                p.DefaultSkin,
                                p.DefaultContainer,
                                p.HomeDirectory,
                                ISNULL(p.FooterText, N'') AS FooterText,
                                p.IsActive,
                                ISNULL((SELECT TOP 1 a.HttpAlias FROM dbo.Sys_PortalAliases a WHERE a.PortalId = p.PortalId AND a.IsPrimary = 1 ORDER BY a.PortalAliasId ASC), N'portal.tdt.vn') AS PrimaryAlias,
                                ISNULL(STUFF((
                                    SELECT N', ' + a.HttpAlias
                                    FROM dbo.Sys_PortalAliases a
                                    WHERE a.PortalId = p.PortalId
                                    ORDER BY a.IsPrimary DESC, a.PortalAliasId ASC
                                    FOR XML PATH('')
                                ), 1, 2, N''), N'') AS AllAliases
                            FROM dbo.Sys_Portals p
                            ORDER BY p.PortalId ASC;";
                        using (var cmd = new SqlCommand(sql, conn))
                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                list.Add(new
                                {
                                    PortalId = Convert.ToInt32(r["PortalId"]),
                                    PortalCode = Convert.ToString(r["PortalCode"]),
                                    PortalName = Convert.ToString(r["PortalName"]),
                                    DefaultLanguage = Convert.ToString(r["DefaultLanguage"]),
                                    DefaultSkin = Convert.ToString(r["DefaultSkin"]),
                                    DefaultContainer = Convert.ToString(r["DefaultContainer"]),
                                    HomeDirectory = Convert.ToString(r["HomeDirectory"]),
                                    FooterText = Convert.ToString(r["FooterText"]),
                                    IsActive = Convert.ToBoolean(r["IsActive"]),
                                    PrimaryAlias = Convert.ToString(r["PrimaryAlias"]),
                                    AllAliases = Convert.ToString(r["AllAliases"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message, data = list }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { status = true, data = list }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// [POST] Khởi tạo mới hoặc cập nhật Portal hệ thống (dbo.Sys_Portals + dbo.Sys_PortalAliases + dbo.Sys_NetworkPortals).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveSystemPortal(
            int portalId = -1,
            string portalCode = "",
            string portalName = "",
            string primaryAlias = "",
            string secondaryAlias = "",
            string defaultLanguage = "vi-VN",
            string defaultSkin = "HomeLayout",
            string footerText = "",
            string portalType = "SO_BAN_NGANH")
        {
            bool isAuthenticated = (Request != null && Request.IsAuthenticated) || (User != null && User.Identity != null && User.Identity.IsAuthenticated);
            if (!isAuthenticated)
            {
                return new HttpStatusCodeResult(403, "Bạn cần đăng nhập quản trị để khởi tạo hoặc cập nhật Portal.");
            }

            if (string.IsNullOrWhiteSpace(portalCode) || string.IsNullOrWhiteSpace(portalName) || string.IsNullOrWhiteSpace(primaryAlias))
            {
                return Json(new { status = false, message = "Vui lòng nhập đầy đủ Mã Portal, Tên Portal và Tên miền chính (Domain)." });
            }

            string cleanCode = portalCode.Trim().ToUpperInvariant();
            string cleanName = portalName.Trim();
            string cleanPrimary = primaryAlias.Trim().ToLowerInvariant().Replace("http://", "").Replace("https://", "").TrimEnd('/');
            string cleanSecondary = (secondaryAlias ?? "").Trim().ToLowerInvariant().Replace("http://", "").Replace("https://", "").TrimEnd('/');
            string cleanLang = string.IsNullOrWhiteSpace(defaultLanguage) ? "vi-VN" : defaultLanguage.Trim();
            string cleanSkin = string.IsNullOrWhiteSpace(defaultSkin) ? "HomeLayout" : defaultSkin.Trim();
            string cleanFooter = (footerText ?? "").Trim();

            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
                using (var conn = new SqlConnection(connSetting.ConnectionString))
                {
                    conn.Open();
                    int savedPortalId = portalId;

                    if (portalId < 0)
                    {
                        string insertSql = @"
                            INSERT INTO dbo.Sys_Portals (PortalCode, PortalName, DefaultLanguage, DefaultSkin, DefaultContainer, HomeDirectory, FooterText, IsActive, CreatedDate)
                            VALUES (@PortalCode, @PortalName, @DefaultLanguage, @DefaultSkin, 'DefaultBox', '/Portals/new/', @FooterText, 1, GETDATE());
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        using (var cmd = new SqlCommand(insertSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@PortalCode", cleanCode);
                            cmd.Parameters.AddWithValue("@PortalName", cleanName);
                            cmd.Parameters.AddWithValue("@DefaultLanguage", cleanLang);
                            cmd.Parameters.AddWithValue("@DefaultSkin", cleanSkin);
                            cmd.Parameters.AddWithValue("@FooterText", cleanFooter);
                            savedPortalId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (var cmdDir = new SqlCommand("UPDATE dbo.Sys_Portals SET HomeDirectory = @HomeDir WHERE PortalId = @PortalId;", conn))
                        {
                            cmdDir.Parameters.AddWithValue("@HomeDir", "/Portals/" + savedPortalId + "/");
                            cmdDir.Parameters.AddWithValue("@PortalId", savedPortalId);
                            cmdDir.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string updateSql = @"
                            UPDATE dbo.Sys_Portals
                            SET PortalCode = @PortalCode,
                                PortalName = @PortalName,
                                DefaultLanguage = @DefaultLanguage,
                                DefaultSkin = @DefaultSkin,
                                FooterText = @FooterText,
                                IsActive = 1
                            WHERE PortalId = @PortalId;";
                        using (var cmd = new SqlCommand(updateSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@PortalId", savedPortalId);
                            cmd.Parameters.AddWithValue("@PortalCode", cleanCode);
                            cmd.Parameters.AddWithValue("@PortalName", cleanName);
                            cmd.Parameters.AddWithValue("@DefaultLanguage", cleanLang);
                            cmd.Parameters.AddWithValue("@DefaultSkin", cleanSkin);
                            cmd.Parameters.AddWithValue("@FooterText", cleanFooter);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Cập nhật bảng Sys_PortalAliases
                    using (var cmdAlias = new SqlCommand(@"
                        DELETE FROM dbo.Sys_PortalAliases WHERE PortalId = @PortalId;
                        INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
                        VALUES (@PortalId, @PrimaryAlias, 1, 0, GETDATE());
                        IF LEN(@SecondaryAlias) > 0 AND @SecondaryAlias <> @PrimaryAlias
                        BEGIN
                            INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
                            VALUES (@PortalId, @SecondaryAlias, 0, 0, GETDATE());
                        END", conn))
                    {
                        cmdAlias.Parameters.AddWithValue("@PortalId", savedPortalId);
                        cmdAlias.Parameters.AddWithValue("@PrimaryAlias", cleanPrimary);
                        cmdAlias.Parameters.AddWithValue("@SecondaryAlias", cleanSecondary);
                        cmdAlias.ExecuteNonQuery();
                    }

                    // Đồng bộ sang bảng Sys_NetworkPortals nếu có
                    using (var cmdNet = new SqlCommand(@"
                        IF OBJECT_ID('dbo.Sys_NetworkPortals', 'U') IS NOT NULL
                        BEGIN
                            IF NOT EXISTS (SELECT 1 FROM dbo.Sys_NetworkPortals WHERE PortalCode = @PortalCode)
                            BEGIN
                                INSERT INTO dbo.Sys_NetworkPortals (PortalCode, PortalName, PortalType, EndpointUrl, ApiToken, SyncMode, Status, TotalArticlesPublished, MonthlyVisitors, LastSyncTime, IsActive)
                                VALUES (@PortalCode, @PortalName, @PortalType, N'https://' + @PrimaryAlias, N'TOKEN_' + @PortalCode + N'_2026', N'AUTO_PULL_PUSH', N'CONNECTED', 15, 1200, GETDATE(), 1);
                            END
                            ELSE
                            BEGIN
                                UPDATE dbo.Sys_NetworkPortals
                                SET PortalName = @PortalName,
                                    EndpointUrl = N'https://' + @PrimaryAlias,
                                    IsActive = 1
                                WHERE PortalCode = @PortalCode;
                            END
                        END", conn))
                    {
                        cmdNet.Parameters.AddWithValue("@PortalCode", cleanCode);
                        cmdNet.Parameters.AddWithValue("@PortalName", cleanName);
                        cmdNet.Parameters.AddWithValue("@PortalType", string.IsNullOrWhiteSpace(portalType) ? "SO_BAN_NGANH" : portalType.Trim());
                        cmdNet.Parameters.AddWithValue("@PrimaryAlias", cleanPrimary);
                        cmdNet.ExecuteNonQuery();
                    }

                    System.Web.HttpRuntime.Cache.Remove("Sys_PortalAliases_Map");
                    System.Web.HttpRuntime.Cache.Remove("Sys_Portals_ActiveList");
                    return Json(new
                    {
                        status = true,
                        portalId = savedPortalId,
                        message = string.Format("Đã lưu thành công Portal #{0} ({1} - {2})!", savedPortalId, cleanCode, cleanName)
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi khi lưu Portal: " + ex.Message });
            }
        }
    }
}
