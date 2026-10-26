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
    }
}
