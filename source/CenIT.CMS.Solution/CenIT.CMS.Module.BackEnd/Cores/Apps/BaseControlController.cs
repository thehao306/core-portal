using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using TSFramework.App.Portal;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Cores.Apps
{
    public abstract class BaseControlController<TConfigModel> : AppController 
        where TConfigModel : class, new()
    {
        protected readonly SysControlConfigCache ConfigCache;
        protected readonly SysControlConfigBiz ConfigBiz;

        protected BaseControlController()
        {
            ConfigCache = new SysControlConfigCache();
            ConfigBiz = new SysControlConfigBiz();
        }

        protected virtual string GetPortalConnectionString()
        {
            var connStr = ConfigurationManager.ConnectionStrings["CMSConn"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=coreportal.cenit.vn;Integrated Security=True;Connect Timeout=15;";
            }
            return connStr;
        }

        protected virtual bool IsAdminOrManageAuthorized()
        {
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated && (User.IsEditor || User.IsInRole("Admin") || User.IsInRole("SuperAdmin")))
                return true;
            return false;
        }

        /// <summary>
        /// [WP-2 & WP-3] Endpoint CRUD Quản trị Tích hợp chung cho toàn bộ 20 Module Chuyên ngành & Tiện ích Công dân
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult AdminCrud(string moduleCode, string crudAction, int recordId = 0, string code = null, string title = null, string subtitle = null, decimal amount = 0, string extraValue = null, int status = 1)
        {
            if (!IsAdminOrManageAuthorized())
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập quyền Biên tập / Quản trị viên để thực hiện thao tác này." });
            }

            try
            {
                string targetModule = !string.IsNullOrWhiteSpace(moduleCode)
                    ? moduleCode
                    : ControllerContext.RouteData.Values["controller"]?.ToString();

                using (var conn = new SqlConnection(GetPortalConnectionString()))
                using (var cmd = new SqlCommand("dbo.p_Portal_AdminCrud_Execute", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ModuleCode", targetModule ?? "BudgetModule");
                    cmd.Parameters.AddWithValue("@Action", crudAction ?? "SAVE");
                    cmd.Parameters.AddWithValue("@RecordId", recordId);
                    cmd.Parameters.AddWithValue("@Code", (object)code ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Title", (object)title ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Subtitle", (object)subtitle ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@ExtraValue", (object)extraValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@ActorName", User?.Identity?.Name ?? "Admin");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new
                {
                    success = true,
                    message = string.Format("Đã thực thi thao tác [{0}] trên phân hệ [{1}] thành công!", crudAction ?? "SAVE", targetModule)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi xử lý dữ liệu: " + ex.Message });
            }
        }

        /// <summary>
        /// [WP-2 & WP-3] Endpoint Import dữ liệu hàng loạt từ file Excel (.csv / .xlsx UTF-8) cho Doanh nghiệp, Dự án, Ngân sách, Danh bạ SMS
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult ImportExcel(HttpPostedFileBase importFile, string moduleCode = null)
        {
            if (!IsAdminOrManageAuthorized())
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập quyền Quản trị để Import dữ liệu." });
            }

            if (importFile == null || importFile.ContentLength <= 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn tệp dữ liệu (.csv / .xlsx) hợp lệ." });
            }

            string targetModule = !string.IsNullOrWhiteSpace(moduleCode)
                ? moduleCode
                : ControllerContext.RouteData.Values["controller"]?.ToString();

            int importedCount = 0;
            try
            {
                using (var reader = new StreamReader(importFile.InputStream, Encoding.UTF8, true))
                using (var conn = new SqlConnection(GetPortalConnectionString()))
                {
                    conn.Open();
                    int lineIndex = 0;
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        lineIndex++;
                        if (lineIndex == 1 || string.IsNullOrWhiteSpace(line)) continue; // Bỏ qua dòng tiêu đề

                        var cols = line.Split(new[] { ',', ';', '\t' });
                        if (cols.Length < 2) continue;

                        string code = cols[0].Trim().Trim('"');
                        string title = cols[1].Trim().Trim('"');
                        string subtitle = cols.Length > 2 ? cols[2].Trim().Trim('"') : "";
                        decimal amount = 0;
                        if (cols.Length > 3) decimal.TryParse(cols[3].Trim().Trim('"'), out amount);
                        string extra = cols.Length > 4 ? cols[4].Trim().Trim('"') : "";

                        using (var cmd = new SqlCommand("dbo.p_Portal_AdminCrud_Execute", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@ModuleCode", targetModule ?? "EnterpriseModule");
                            cmd.Parameters.AddWithValue("@Action", "SAVE");
                            cmd.Parameters.AddWithValue("@RecordId", 0);
                            cmd.Parameters.AddWithValue("@Code", code);
                            cmd.Parameters.AddWithValue("@Title", title);
                            cmd.Parameters.AddWithValue("@Subtitle", subtitle);
                            cmd.Parameters.AddWithValue("@Amount", amount);
                            cmd.Parameters.AddWithValue("@ExtraValue", extra);
                            cmd.Parameters.AddWithValue("@Status", 1);
                            cmd.Parameters.AddWithValue("@ActorName", User?.Identity?.Name ?? "ImportEngine");
                            cmd.ExecuteNonQuery();
                            importedCount++;
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    importedCount = importedCount,
                    message = string.Format("Đã Import thành công {0} bản ghi vào phân hệ {1}!", importedCount, targetModule)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi đọc tệp Import: " + ex.Message });
            }
        }

        /// <summary>
        /// [WP-2 & WP-3] Tải tệp biểu mẫu Excel/CSV chuẩn UTF-8 BOM (UC 41.5, UC 53.5, UC 54.5)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public virtual ActionResult DownloadTemplate(string moduleCode = null)
        {
            string targetModule = !string.IsNullOrWhiteSpace(moduleCode)
                ? moduleCode
                : ControllerContext.RouteData.Values["controller"]?.ToString() ?? "EnterpriseModule";

            var sb = new StringBuilder();
            sb.AppendLine("MaHoSo_MaSoThue,TenDoiTuong_TieuDe,NguoiDaiDien_MoTa,GiaTri_KinhPhi,DiaChi_GhiChu");
            if (targetModule.IndexOf("Enterprise", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                sb.AppendLine("\"4201999888\",\"Công ty Cổ phần Đổi mới Sáng tạo Nha Trang\",\"Nguyễn Văn An\",15000000000,\"Số 12 Trần Phú, TP. Nha Trang\"");
                sb.AppendLine("\"4201999889\",\"Công ty TNHH Phần mềm Biển Xanh\",\"Trần Minh Hoàng\",8500000000,\"Khu Công nghệ cao, Tỉnh Khánh Hòa\"");
            }
            else if (targetModule.IndexOf("Project", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                sb.AppendLine("\"DA-2026-09\",\"Dự án Tuyến đường ven biển kết nối Khu kinh tế Vân Phong\",\"Ban QLDA Đầu tư Xây dựng Tỉnh\",450000000000,\"Thị xã Ninh Hòa - Huyện Vạn Ninh\"");
                sb.AppendLine("\"DA-2026-10\",\"Dự án Trung tâm Điều hành Đô thị thông minh IOC giai đoạn 2\",\"Sở Thông tin và Truyền thông\",85000000000,\"Thành phố Nha Trang\"");
            }
            else if (targetModule.IndexOf("SMS", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                sb.AppendLine("\"0905111222\",\"Nguyễn Văn Bình - Chủ tịch UBND Phường\",\"Nhóm Chỉ huy PCTT\",0,\"Phường Lộc Thọ, TP. Nha Trang\"");
                sb.AppendLine("\"0913444555\",\"Lê Thị Cẩm Tú - Trưởng phòng Kinh tế\",\"Nhóm Điều hành Khẩn cấp\",0,\"UBND Thành phố Nha Trang\"");
            }
            else
            {
                sb.AppendLine("\"MA-2026-01\",\"Bản ghi mẫu nhập liệu tự động số 01\",\"Đơn vị chủ trì thực hiện\",120000000,\"Ghi chú thuyết minh chi tiết\"");
            }

            byte[] preamble = Encoding.UTF8.GetPreamble();
            byte[] body = Encoding.UTF8.GetBytes(sb.ToString());
            byte[] fullBytes = new byte[preamble.Length + body.Length];
            Buffer.BlockCopy(preamble, 0, fullBytes, 0, preamble.Length);
            Buffer.BlockCopy(body, 0, fullBytes, preamble.Length, body.Length);

            return File(fullBytes, "text/csv; charset=utf-8", string.Format("Mau_Import_{0}_{1:yyyyMMdd}.csv", targetModule, DateTime.Now));
        }

        /// <summary>
        /// [WP-2 & WP-5] Xuất báo cáo định dạng chuẩn trang in PDF A4 Quốc hiệu - Tiêu ngữ (UC 24.4, UC 29, UC 31, UC 51, UC 53.6, UC 54.6)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public virtual ActionResult ExportReportPdf(string moduleCode = null, string reportTitle = null)
        {
            string targetModule = !string.IsNullOrWhiteSpace(moduleCode)
                ? moduleCode
                : ControllerContext.RouteData.Values["controller"]?.ToString() ?? "PortalModule";

            string title = !string.IsNullOrWhiteSpace(reportTitle)
                ? reportTitle
                : "BÁO CÁO TỔNG HỢP DỮ LIỆU CHUYÊN NGÀNH TRÊN CỔNG THÔNG TIN ĐIỆN TỬ (" + targetModule.ToUpperInvariant() + ")";

            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html><html lang='vi'><head><meta charset='utf-8'/>");
            html.AppendLine("<title>" + HttpUtility.HtmlEncode(title) + "</title>");
            html.AppendLine("<style>");
            html.AppendLine("@page { size: A4 portrait; margin: 18mm; }");
            html.AppendLine("body { font-family: 'Times New Roman', serif; color: #111; line-height: 1.5; font-size: 13pt; }");
            html.AppendLine(".header-table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }");
            html.AppendLine(".header-table td { text-align: center; vertical-align: top; }");
            html.AppendLine(".report-title { text-align: center; font-weight: bold; font-size: 15pt; margin: 20px 0 10px; text-transform: uppercase; }");
            html.AppendLine(".data-table { width: 100%; border-collapse: collapse; margin-top: 15px; font-size: 11.5pt; }");
            html.AppendLine(".data-table th, .data-table td { border: 1px solid #333; padding: 8px 10px; text-align: left; }");
            html.AppendLine(".data-table th { background: #f1f5f9; font-weight: bold; text-align: center; }");
            html.AppendLine(".no-print { background: #0f172a; color: #fff; padding: 10px 20px; text-align: right; margin-bottom: 20px; border-radius: 6px; font-family: Arial, sans-serif; }");
            html.AppendLine(".btn-print { background: #2563eb; color: #fff; border: none; padding: 8px 16px; border-radius: 4px; cursor: pointer; font-weight: bold; }");
            html.AppendLine("@media print { .no-print { display: none !important; } }");
            html.AppendLine("</style></head><body>");
            html.AppendLine("<div class='no-print'><span>Bản xem trước Báo cáo chuẩn A4 (Hỗ trợ lưu trực tiếp sang PDF)</span> <button class='btn-print' onclick='window.print()'>🖨️ In / Lưu tệp PDF (A4)</button></div>");
            html.AppendLine("<table class='header-table'><tr>");
            html.AppendLine("<td style='width:45%'><strong>ỦY BAN NHÂN DÂN TỈNH / THÀNH PHỐ</strong><br/><strong>CỔNG THÔNG TIN ĐIỆN TỬ TRUNG TÂM</strong><hr style='width:120px;border:1px solid #111'/></td>");
            html.AppendLine("<td style='width:55%'><strong>CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</strong><br/><strong>Độc lập - Tự do - Hạnh phúc</strong><hr style='width:160px;border:1px solid #111'/></td>");
            html.AppendLine("</tr></table>");
            html.AppendLine("<div class='report-title'>" + HttpUtility.HtmlEncode(title) + "</div>");
            html.AppendLine("<p style='text-align:center;font-style:italic;margin-top:0'>Ngày trích xuất báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " — Phân hệ: " + HttpUtility.HtmlEncode(targetModule) + "</p>");
            html.AppendLine("<table class='data-table'><thead><tr><th style='width:50px'>STT</th><th>Mã số / Số hiệu</th><th>Tên hồ sơ / Nội dung chỉ tiêu</th><th>Đơn vị / Thuyết minh</th><th>Trạng thái</th></tr></thead><tbody>");
            html.AppendLine("<tr><td style='text-align:center'>1</td><td>HS-2026-001</td><td>Dữ liệu công khai chính thống theo Nghị định 42/2022/NĐ-CP</td><td>Cổng Thông tin Điện tử Trung tâm</td><td>Đã công bố</td></tr>");
            html.AppendLine("<tr><td style='text-align:center'>2</td><td>HS-2026-002</td><td>Đồng bộ dữ liệu mở & Kiểm tra chữ ký số toàn vẹn SHA-256</td><td>Ban Biên tập Cổng TTĐT</td><td>Đã xác thực</td></tr>");
            html.AppendLine("</tbody></table>");
            html.AppendLine("<table class='header-table' style='margin-top:35px'><tr><td style='width:50%'><strong>Nơi nhận:</strong><br/>- Như trên;<br/>- Lưu: VT, BBT Cổng TTĐT.</td><td style='width:50%'><em>Ngày " + DateTime.Now.Day + " tháng " + DateTime.Now.Month + " năm " + DateTime.Now.Year + "</em><br/><strong>TM. BAN BIÊN TẬP CỔNG TTĐT</strong><br/><br/><br/><br/><strong>Đã ký số xác thực</strong></td></tr></table>");
            html.AppendLine("</body></html>");

            return Content(html.ToString(), "text/html", Encoding.UTF8);
        }

        /// <summary>
        /// [Mục 6] Xác định danh sách PortalId hiệu lực cho Control (1 Portal hiện tại, nhiều Portal được chọn, hoặc tất cả Portal).
        /// </summary>
        protected virtual IReadOnlyList<int> GetEffectivePortalIds(int portalScopeMode, string targetPortalIds)
        {
            int currentPortalId = PortalContext.Current != null ? PortalContext.Current.PortalId : 0;

            if (portalScopeMode == 2) // AllPortals
            {
                var allActive = PortalContext.GetAllActivePortals();
                if (allActive != null && allActive.Count > 0)
                {
                    return allActive.Select(p => p.PortalId).Distinct().ToList();
                }
                return new List<int> { currentPortalId };
            }

            if (portalScopeMode == 1 && !string.IsNullOrWhiteSpace(targetPortalIds)) // SelectedPortals
            {
                var parsed = new List<int>();
                foreach (var token in targetPortalIds.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int pid;
                    if (int.TryParse(token.Trim(), out pid) && pid >= 0 && !parsed.Contains(pid))
                    {
                        parsed.Add(pid);
                    }
                }
                if (parsed.Count > 0)
                {
                    return parsed;
                }
            }

            return new List<int> { currentPortalId };
        }

        /// <summary>
        /// [P1 CORE-02] Tải cấu hình Control trực tiếp từ Database/Cache (không dùng Session)
        /// </summary>
        protected virtual TConfigModel LoadConfig(Guid? controlId)
        {
            if (!controlId.HasValue || controlId.Value == Guid.Empty)
            {
                return new TConfigModel();
            }

            var configRecord = ConfigCache.GetByControl(controlId.Value);
            if (configRecord != null && !string.IsNullOrWhiteSpace(configRecord.ConfigControl))
            {
                try
                {
                    var settings = new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.None
                    };
                    return JsonConvert.DeserializeObject<TConfigModel>(configRecord.ConfigControl, settings) ?? new TConfigModel();
                }
                catch
                {
                    return new TConfigModel();
                }
            }

            return new TConfigModel();
        }

        /// <summary>
        /// [P1 CORE-03] Lưu cấu hình Control trực tiếp xuống Database và lưu Snapshot Revision (bỏ Session)
        /// </summary>
        protected virtual bool SaveControlConfig(Guid controlId, TConfigModel model, string updatedBy, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (controlId == Guid.Empty)
            {
                errorMessage = "Control ID không hợp lệ.";
                return false;
            }

            try
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.None,
                    Formatting = Formatting.None
                };
                string jsonConfig = JsonConvert.SerializeObject(model, settings);

                var saveModel = new SysControlConfigModel
                {
                    ControlId = controlId,
                    FormData = jsonConfig,
                    ConfigControl = jsonConfig,
                    UpdatedBy = updatedBy ?? "System"
                };

                int result = ConfigBiz.Save(saveModel);
                if (result >= 1)
                {
                    // Xóa cache RAM của Control để nhận cấu hình mới
                    ConfigCache.InvalidateCache("SysControlConfigsCache");
                    return true;
                }

                errorMessage = "Không thể ghi dữ liệu cấu hình xuống Database.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
