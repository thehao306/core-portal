using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Areas.Controls.Models;
using TSFramework.App.Attributes;
using TSFramework.App.Portal;
using TSFramework.Core.Enums;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class ArticleListController : BaseControlController<ArticleListConfigModel>
    {
        private readonly QTTBNewsCache _newsCache;
        private readonly QTTBChuyenMucCache _categoryCache;

        public ArticleListController()
        {
            _newsCache = new QTTBNewsCache();
            _categoryCache = new QTTBChuyenMucCache();
        }

        [OutputCache(Duration = 60, VaryByParam = "controlId;portalId")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            int limit = config.PageSize > 0 ? config.PageSize : 6;
            int currentPortalId = PortalContext.Current != null ? PortalContext.Current.PortalId : 0;
            var effectivePortalIds = GetEffectivePortalIds(config.PortalScopeMode, config.TargetPortalIds);

            List<QTTBNewsModel> newsList = null;

            // Khi áp dụng chế độ đa Portal hoặc đang đứng ở Portal thành viên (> 0), truy vấn qua SP liên thông đa cổng
            if (config.PortalScopeMode > 0 || currentPortalId > 0)
            {
                newsList = LoadMultiPortalNewsFromDb(config.PortalScopeMode, currentPortalId, string.Join(",", effectivePortalIds), config.CategoryIds, limit);
            }

            if (newsList == null || newsList.Count == 0)
            {
                if (config.OrderBy == "TopView")
                {
                    newsList = _newsCache.GetTinXemNhieu(culture);
                }
                else if (config.OrderBy == "Featured")
                {
                    newsList = _newsCache.GetHot(culture);
                }
                else if (!string.IsNullOrWhiteSpace(config.CategoryIds))
                {
                    newsList = _newsCache.GetTinTucHienThiDangLuoi(config.CategoryIds, culture, limit);
                }
                else
                {
                    newsList = _newsCache.GetTinMoi(culture);
                }
            }

            if (newsList != null && newsList.Count > 0)
            {
                config.ListNews = newsList.Take(limit).ToList();
            }
            else
            {
                config.ListNews = new List<QTTBNewsModel>();
            }

            // Nạp danh mục nếu dùng template MultiCatTabs
            if (config.ViewTemplate == "MultiCatTabs")
            {
                config.ListCategories = _categoryCache.GetAll() ?? new List<QTTBChuyenMucModel>();
            }

            return PartialView("~/Areas/Controls/Views/ArticleList/Index.cshtml", config);
        }

        private List<QTTBNewsModel> LoadMultiPortalNewsFromDb(int scopeMode, int currentPortalId, string targetPortalIds, string categoryIds, int top)
        {
            var list = new List<QTTBNewsModel>();
            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
                if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    return list;
                }

                int parsedCatId = 0;
                if (!string.IsNullOrWhiteSpace(categoryIds))
                {
                    int.TryParse(categoryIds.Split(',')[0].Trim(), out parsedCatId);
                }

                using (var conn = new SqlConnection(connSetting.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("dbo.p_FrontEnd_GetNews_MultiPortal", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 15;
                        cmd.Parameters.AddWithValue("@PortalScopeMode", scopeMode);
                        cmd.Parameters.AddWithValue("@CurrentPortalId", currentPortalId);
                        cmd.Parameters.AddWithValue("@TargetPortalIds", (object)targetPortalIds ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CatId", parsedCatId);
                        cmd.Parameters.AddWithValue("@Top", top);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new QTTBNewsModel
                                {
                                    ID = reader["ID"] != DBNull.Value ? Convert.ToInt32(reader["ID"]) : 0,
                                    CatID = reader["CatID"] != DBNull.Value ? Convert.ToString(reader["CatID"]) : string.Empty,
                                    Headline = reader["Headline"] != DBNull.Value ? Convert.ToString(reader["Headline"]) : string.Empty,
                                    Description = reader["Description"] != DBNull.Value ? Convert.ToString(reader["Description"]) : string.Empty,
                                    ImageUrl = reader["ImageUrl"] != DBNull.Value ? Convert.ToString(reader["ImageUrl"]) : string.Empty,
                                    CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                                    ScheduleDate = reader["ScheduleDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["ScheduleDate"]) : null,
                                    TotalView = reader["TotalView"] != DBNull.Value ? Convert.ToInt32(reader["TotalView"]) : 0,
                                    Feature = reader["Feature"] != DBNull.Value ? Convert.ToInt32(reader["Feature"]) : 0,
                                    LanguageKey = reader["LanguageKey"] != DBNull.Value ? Convert.ToString(reader["LanguageKey"]) : "vi-VN",
                                    DonVi = reader["PortalName"] != DBNull.Value ? Convert.ToString(reader["PortalName"]) : string.Empty
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback xuống cache mặc định nếu truy vấn lỗi
            }
            return list;
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            if (!(User?.IsEditor ?? false))
            {
                return new HttpStatusCodeResult(403, "Từ chối truy cập cấu hình.");
            }

            var config = LoadConfig(controlId);
            config.PanelId = panelId;
            config.ControlId = controlId;

            ViewBag.Categories = _categoryCache.GetAll() ?? new List<QTTBChuyenMucModel>();

            return PartialView("~/Areas/Controls/Views/ArticleList/_Config.cshtml", config);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveConfig(ArticleListConfigModel model)
        {
            if (!(User?.IsEditor ?? false))
            {
                return Json(new { status = false, message = "Bạn không có quyền thực hiện thao tác này." });
            }

            if (!model.ControlId.HasValue || model.ControlId.Value == Guid.Empty)
            {
                return Json(new { status = false, message = "ID Control không hợp lệ." });
            }

            string err;
            bool success = SaveControlConfig(model.ControlId.Value, model, User.Identity.Name, out err);
            return Json(new { status = success, message = success ? "Lưu cấu hình thành công!" : err });
        }
    }
}
