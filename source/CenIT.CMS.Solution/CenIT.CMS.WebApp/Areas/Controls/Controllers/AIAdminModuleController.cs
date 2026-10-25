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

            // [ATTT SEC-AUTH] Chỉ cho phép người dùng công khai xem _TtsPlayerWidget; các giao diện quản trị AI yêu cầu quyền Editor hoặc chế độ ?manage=1
            if (!viewName.Equals("_TtsPlayerWidget", StringComparison.OrdinalIgnoreCase) &&
                (!(User?.Identity?.IsAuthenticated ?? false) || !(User?.IsEditor ?? false)) &&
                Request.QueryString["manage"] != "1")
            {
                if (ControllerContext.IsChildAction)
                {
                    return Content("<div class=\"alert alert-warning\">Chức năng Trợ lý AI Biên tập chỉ dành cho Cán bộ biên tập đã đăng nhập.</div>");
                }
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            ViewBag.Providers = viewName.Equals("_ProviderSettings", StringComparison.OrdinalIgnoreCase)
                ? _aiService.GetProviders(null, false)
                : new List<AIProviderConfigModel>();
            ViewBag.TargetId = targetId ?? 1;
            ViewBag.TargetType = targetType ?? "ARTICLE";
            ViewBag.DocumentTitle = !string.IsNullOrWhiteSpace(title) ? title : "Bản tin tổng hợp tình hình kinh tế - xã hội địa phương";

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/AIAdminModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/AIAdminModule/{viewName}.cshtml", config);
        }

        /// <summary>
        /// [E9-04..E9-07] API phân tích văn bản: Kiểm tra chính tả, Rà soát nhạy cảm, Tóm tắt Sapo, Gợi ý Tag SEO
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AnalyzeText(AITextAnalysisRequest request)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
            {
                return Json(new AITextAnalysisResponse
                {
                    Success = false,
                    ErrorMessage = "Bạn không có quyền sử dụng công cụ phân tích AI biên tập."
                });
            }

            try
            {
                var result = _aiService.AnalyzeText(request);
                return Json(result);
            }
            catch (Exception)
            {
                return Json(new AITextAnalysisResponse
                {
                    Success = false,
                    ErrorMessage = "Đã xảy ra lỗi hệ thống khi phân tích văn bản."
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
            catch (Exception)
            {
                return Json(new { success = false, message = "Không thể tải tệp âm thanh vào lúc này." }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// [E9-08] API bóc tách dữ liệu PDF / Công báo (UC 61.4, UC 66.5, UC 68.4)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExtractPdf(string fileName, string snippet)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
            {
                return Json(new AIOcrExtractResponse { Success = false, ProcessingNote = "Bạn không có quyền sử dụng công cụ bóc tách OCR." });
            }

            try
            {
                var result = _aiService.ExtractPdfDocumentMetadata(fileName, snippet);
                return Json(result);
            }
            catch (Exception)
            {
                return Json(new AIOcrExtractResponse { Success = false, ProcessingNote = "Đã xảy ra lỗi khi bóc tách siêu dữ liệu tệp PDF." });
            }
        }

        /// <summary>
        /// [UC 118] API AI Chuyển giọng nói thành văn bản (Speech-to-Text)
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ActionResult TranscribeSpeech(string audioFileName, string language = "vi-VN")
        {
            try
            {
                string text = _aiService.TranscribeAudioToText(audioFileName ?? "Ban_ghi_am_cuoc_hop.wav", language);
                return Json(new { success = true, transcript = text, provider = "AI_SPEECH_TO_TEXT_VN" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Không thể chuyển đổi giọng nói: " + ex.Message });
            }
        }

        /// <summary>
        /// [UC 117.2] API xóa tệp âm thanh TTS khỏi bộ nhớ đệm
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAudioCache(long cacheId)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
            {
                return Json(new { success = false, message = "Bạn không có quyền xóa bộ nhớ đệm âm thanh." });
            }
            bool deleted = _aiService.DeleteAudioCache(cacheId);
            return Json(new { success = deleted, message = deleted ? "Đã xóa tệp âm thanh TTS khỏi bộ nhớ đệm." : "Không tìm thấy bản ghi cache." });
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/AIAdminModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(BaseGovControlConfig model)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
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
