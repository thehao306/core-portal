using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.AI;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.AI;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E9-01..E9-08] Trung tâm điều hành & Trợ lý AI cho Cán bộ biên tập & Quản trị cổng.
    /// Hỗ trợ các ViewTemplate:
    /// - _ProviderSettings: Quản lý API Key, Model Gemini, OpenAI, FPT AI
    /// - _ContentAssistant: Trợ lý biên tập (Chính tả, Rà soát nhạy cảm, Tóm tắt Sapo, Tag SEO)
    /// - _TtsPlayerWidget: Widget thanh nghe đọc tin tự động đính kèm đầu bài viết
    /// - _OcrExtractor: Trình bóc tách siêu dữ liệu PDF văn bản / Công báo
    /// </summary>
    public class AIAdminModuleController : BaseControlController<BaseGovControlConfig>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_ProviderSettings",
            "_ContentAssistant",
            "_TtsPlayerWidget",
            "_OcrExtractor"
        };

        private readonly AIService _aiService = new AIService();

        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string viewTemplate = null, int? targetId = null, string targetType = "ARTICLE", string title = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            string viewName = "_ContentAssistant";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            ViewBag.Providers = _aiService.GetProviders(null, false);
            ViewBag.TargetId = targetId ?? 1;
            ViewBag.TargetType = targetType ?? "ARTICLE";
            ViewBag.DocumentTitle = !string.IsNullOrWhiteSpace(title) ? title : "Bản tin tổng hợp tình hình kinh tế - xã hội địa phương";

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/AIAdminModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/AIAdminModule/{viewName}.cshtml", config);
        }

        /// <summary>
        /// [E9-04..E9-07] API phân tích văn bản: Kiểm tra chính tả, Rà soát nhạy cảm, Tóm tắt Sapo, Gợi ý Tag SEO
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ActionResult AnalyzeText(AITextAnalysisRequest request)
        {
            try
            {
                var result = _aiService.AnalyzeText(request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new AITextAnalysisResponse
                {
                    Success = false,
                    ErrorMessage = "Lỗi phân tích: " + ex.Message
                });
            }
        }

        /// <summary>
        /// [E9-02] API lấy hoặc sinh âm thanh đọc tự động (Text-to-Speech)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public ActionResult GetAudio(string targetType, int targetId, string title, string textContent)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textContent))
                {
                    textContent = title ?? "Nội dung văn bản quy phạm pháp luật và thông tin chỉ đạo điều hành trên Cổng thông tin điện tử.";
                }

                var audio = _aiService.GetOrGenerateTTS(targetType, targetId, title, textContent);
                if (audio != null)
                {
                    return Json(new
                    {
                        success = true,
                        audioUrl = audio.AudioFilePath,
                        duration = audio.DurationSeconds,
                        playCount = audio.PlayCount,
                        voice = audio.VoiceName
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = false, message = "Không thể khởi tạo âm thanh." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// [E9-08] API bóc tách dữ liệu PDF / Công báo
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ActionResult ExtractPdf(string fileName, string snippet)
        {
            try
            {
                var result = _aiService.ExtractPdfDocumentMetadata(fileName, snippet);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new AIOcrExtractResponse { Success = false, ProcessingNote = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/AIAdminModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(BaseGovControlConfig model)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này." });

            if (model.ControlId.HasValue && !string.IsNullOrWhiteSpace(model.ViewTemplate))
            {
                if (!AllowedTemplates.Contains(model.ViewTemplate))
                    return Json(new { success = false, message = "Mẫu giao diện không hợp lệ." });

                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
                return Json(new { success = true, message = "Cấu hình module AI đã được lưu thành công." });
            }

            return Json(new { success = false, message = "Dữ liệu cấu hình không hợp lệ." });
        }
    }
}
