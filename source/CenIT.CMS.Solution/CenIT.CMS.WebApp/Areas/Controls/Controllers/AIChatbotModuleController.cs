using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.AI;
using CenIT.CMS.WebApp.Services.AI;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E9-09 / UC 123] Trợ lý ảo AI Chatbot thông minh phục vụ công dân & doanh nghiệp.
    /// Hỗ trợ 3 ViewTemplate: _ChatbotBubble (bong bóng nổi góc phải màn hình), _ChatbotFull (chuyên trang chat), _ChatbotHistory (lịch sử hội thoại).
    /// </summary>
    public class AIChatbotModuleController : BaseControlController<AIChatbotWidgetConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_ChatbotBubble",
            "_ChatbotFull",
            "_ChatbotHistory"
        };

        private readonly AIService _aiService = new AIService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            var vm = new AIChatbotViewModel
            {
                Config = config,
                Session = new AIChatSessionModel
                {
                    SessionGuid = Guid.NewGuid(),
                    PortalId = 0,
                    StartedDate = DateTime.Now
                }
            };

            string viewName = "_ChatbotBubble";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/AIChatbotModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/AIChatbotModule/{viewName}.cshtml", vm);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Ask(AIChatQueryRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserMessage))
            {
                return Json(new AIChatQueryResponse
                {
                    Success = false,
                    ErrorMessage = "Nội dung câu hỏi không được để trống."
                });
            }

            try
            {
                var response = _aiService.ProcessChatQuery(request);
                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new AIChatQueryResponse
                {
                    Success = false,
                    ErrorMessage = "Có lỗi xảy ra trong quá trình xử lý: " + ex.Message
                });
            }
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/AIChatbotModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(AIChatbotWidgetConfigModel model)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này." });

            if (model.ControlId.HasValue && !string.IsNullOrWhiteSpace(model.ViewTemplate))
            {
                if (!AllowedTemplates.Contains(model.ViewTemplate))
                    return Json(new { success = false, message = "Mẫu giao diện không hợp lệ." });

                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
                return Json(new { success = true, message = "Cấu hình Trợ lý ảo AI đã được lưu thành công." });
            }

            return Json(new { success = false, message = "Dữ liệu cấu hình không hợp lệ." });
        }
    }
}
