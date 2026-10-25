using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.WebApp.Services.GovSpecialized;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E8-05 / UC 55, 56, 57] Module Quản lý Đề tài Khoa học Công nghệ & Ứng dụng thực tế.
    /// Hỗ trợ 3 ViewTemplate: _SciTopicList (danh sách đề tài), _SciTopicDetail (chi tiết nghiên cứu & nghiệm thu), _SciTopicTransfer (ứng dụng & chuyển giao công nghệ).
    /// </summary>
    public class ScienceTopicModuleController : BaseControlController<ScienceTopicConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_SciTopicList",
            "_SciTopicDetail",
            "_SciTopicTransfer"
        };

        private readonly GovSpecializedService _service = new GovSpecializedService();

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? catId = null, int? fieldId = null, string keyword = null, int? topicId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 0;
            int? targetCatId = catId ?? (config.DefaultCategoryId > 0 ? (int?)config.DefaultCategoryId : null);
            int? targetFieldId = fieldId ?? (config.DefaultFieldId > 0 ? (int?)config.DefaultFieldId : null);

            var topics = _service.GetScienceTopics(targetCatId, targetFieldId, keyword, portalId);
            ScienceTopicModel currentTopic = null;
            if (topicId.HasValue && topicId.Value > 0)
            {
                currentTopic = _service.GetScienceTopicDetail(topicId.Value);
            }
            else if (topics.Count > 0)
            {
                currentTopic = _service.GetScienceTopicDetail(topics[0].TopicId);
            }

            var vm = new ScienceTopicViewModel
            {
                Config = config,
                Topics = topics,
                CurrentTopic = currentTopic,
                SelectedCategoryId = targetCatId ?? 0,
                SelectedFieldId = targetFieldId ?? 0,
                SearchKeyword = keyword
            };

            string viewName = "_SciTopicList";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/ScienceTopicModule/{viewName}.cshtml", vm) : View($"~/Areas/Controls/Views/ScienceTopicModule/{viewName}.cshtml", vm);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return PartialView("~/Areas/Controls/Views/ScienceTopicModule/Config.cshtml", config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(ScienceTopicConfigModel model)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này." });

            if (model.ControlId.HasValue && !string.IsNullOrWhiteSpace(model.ViewTemplate))
            {
                if (!AllowedTemplates.Contains(model.ViewTemplate))
                    return Json(new { success = false, message = "Mẫu giao diện không hợp lệ." });

                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
                return Json(new { success = true, message = "Cấu hình module đã được lưu thành công." });
            }

            return Json(new { success = false, message = "Dữ liệu cấu hình không hợp lệ." });
        }
    }
}
