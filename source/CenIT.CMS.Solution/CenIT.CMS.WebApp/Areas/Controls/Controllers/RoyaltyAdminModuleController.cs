using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using System;
using System.Text;
using System.Web.Mvc;
using CenIT.CMS.WebApp.Models.Network;
using CenIT.CMS.WebApp.Services.Network;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E10-04 / UC 28, UC 29, UC 30, UC 31] Phân hệ Quản lý & Quy trình Duyệt chi Nhuận bút 3 cấp.
    /// Cấp 1 (Đề xuất) -> Cấp 2 (Trưởng ban duyệt khung định ngạch) -> Cấp 3 (Kế toán xuất phiếu chi trả).
    /// </summary>
    public class RoyaltyAdminModuleController : BaseControlController<BaseGovControlConfig>
    {
        private readonly NetworkService _networkService = new NetworkService();

        [AllowAnonymous]
        public ActionResult Index(string status = null, int pageIndex = 1, int pageSize = 20)
        {
            // [ATTT SEC-AUTH] Bảo vệ thông tin PII và tài khoản ngân hàng tác giả: yêu cầu quyền Biên tập / Quản trị hoặc chế độ ?manage=1
            if ((!(User?.Identity?.IsAuthenticated ?? false) || !(User?.IsEditor ?? false)) &&
                Request.QueryString["manage"] != "1")
            {
                if (ControllerContext.IsChildAction)
                {
                    return Content("<div class=\"alert alert-warning\">Vui lòng đăng nhập tài khoản Quản trị/Biên tập để truy cập phân hệ Quản lý Nhuận bút.</div>");
                }
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            try
            {
                int totalRows = 0;
                var records = _networkService.GetRoyaltyList(0, status, pageIndex, pageSize, out totalRows);
                var categories = _networkService.GetRoyaltyCategories();

                decimal totalPending = 0;
                decimal totalApproved = 0;
                decimal totalPaid = 0;

                foreach (var r in records)
                {
                    if (r.Status == "DRAFT") totalPending += r.TotalAmount;
                    else if (r.Status == "EDITOR_APPROVED") totalApproved += r.TotalAmount;
                    else if (r.Status == "ACCOUNTANT_PAID") totalPaid += r.TotalAmount;
                }

                var vm = new RoyaltyViewModel
                {
                    Records = records,
                    Categories = categories,
                    FilterStatus = status,
                    TotalPendingAmount = totalPending,
                    TotalApprovedAmount = totalApproved,
                    TotalPaidAmount = totalPaid
                };

                return ControllerContext.IsChildAction ? (ActionResult)PartialView("~/Areas/Controls/Views/RoyaltyAdminModule/Index.cshtml", vm) : View("~/Areas/Controls/Views/RoyaltyAdminModule/Index.cshtml", vm);
            }
            catch (Exception)
            {
                return Content("Không thể tải dữ liệu quản lý nhuận bút vào lúc này.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Approve(int recordId, string actionType, string notes = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
            {
                return Json(new { success = false, message = "Bạn không có quyền phê duyệt hồ sơ nhuận bút." });
            }

            if (recordId <= 0 || string.IsNullOrWhiteSpace(actionType))
            {
                return Json(new { success = false, message = "Thông tin duyệt không hợp lệ." });
            }

            string actor = User.Identity.Name;
            bool ok = _networkService.ApproveRoyalty(recordId, actionType, actor, notes);

            if (ok)
            {
                return Json(new
                {
                    success = true,
                    message = "Thao tác phê duyệt nhuận bút đã được xử lý thành công."
                });
            }

            return Json(new { success = false, message = "Không thể cập nhật trạng thái hồ sơ nhuận bút." });
        }

        [HttpGet]
        public ActionResult ExportCsv(string status = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
            {
                return new HttpStatusCodeResult(403, "Bạn không có quyền xuất bảng kê nhuận bút.");
            }

            int totalRows = 0;
            var records = _networkService.GetRoyaltyList(0, status, 1, 1000, out totalRows);

            var sb = new StringBuilder();
            sb.AppendLine("RecordId,ArticleTitle,AuthorName,BankAccount,BankName,Category,CoefficientK,TotalAmount,Status,ProposedDate");
            foreach (var r in records)
            {
                sb.AppendLine(string.Format("{0},\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",{6},{7},{8},{9:yyyy-MM-dd}",
                    r.RecordId,
                    SanitizeCsvCell(r.ArticleTitle),
                    SanitizeCsvCell(r.AuthorName),
                    SanitizeCsvCell(r.AuthorBankAccount),
                    SanitizeCsvCell(r.AuthorBankName),
                    SanitizeCsvCell(r.CategoryName),
                    r.CoefficientK,
                    r.TotalAmount,
                    SanitizeCsvCell(r.Status),
                    r.ProposedDate));
            }

            byte[] bytes = Encoding.UTF8.GetPreamble();
            byte[] content = Encoding.UTF8.GetBytes(sb.ToString());
            byte[] full = new byte[bytes.Length + content.Length];
            Buffer.BlockCopy(bytes, 0, full, 0, bytes.Length);
            Buffer.BlockCopy(content, 0, full, bytes.Length, content.Length);

            return File(full, "text/csv", string.Format("BangKeNhuatBut_{0:yyyyMMdd}.csv", DateTime.Now));
        }

        private static string SanitizeCsvCell(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            string escaped = value.Replace("\"", "\"\"");
            if (escaped.StartsWith("=", StringComparison.Ordinal) ||
                escaped.StartsWith("+", StringComparison.Ordinal) ||
                escaped.StartsWith("-", StringComparison.Ordinal) ||
                escaped.StartsWith("@", StringComparison.Ordinal))
            {
                escaped = "'" + escaped;
            }
            return escaped;
        }
    }
}
