using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-08 / UC 7, 103] Module Dynamic Form Builder tạo biểu mẫu khảo sát tùy biến.
    /// Nạp động trường dữ liệu (Text, Dropdown, Radio, Checkbox, Textarea), kiểm tra Validation và lưu trữ kết quả.
    /// </summary>
    public class DynamicFormModuleController : BaseControlController<DynamicFormConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_DynamicForm",
            "_SurveyCards"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, string formCode = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            string targetFormCode = !string.IsNullOrWhiteSpace(formCode) ? formCode : config.FormCode ?? "KHAO_SAT_HAI_LONG";

            var form = CitizenService.GetFormByCode(targetFormCode, portalId);
            ViewBag.Form = form;

            string viewName = "_DynamicForm";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/DynamicFormModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/DynamicFormModule/{viewName}.cshtml", config);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Submit(int formId, string formCode, string captchaCode, FormCollection formCollection, Guid? controlId = null)
        {
            var form = CitizenService.GetFormByCode(formCode, 1);
            if (form == null)
            {
                TempData["ErrorMessage"] = "Biểu mẫu không tồn tại hoặc đã ngừng tiếp nhận phản hồi.";
                return RedirectToAction("Index", new { controlId = controlId, formCode = formCode });
            }

            // [ATTT SEC-CAPTCHA] Kiểm tra Captcha chặt chẽ (Fail-Closed & One-Time Use) nếu biểu mẫu yêu cầu
            if (form.RequiresCaptcha)
            {
                string sessionCaptcha = Session["CaptchaCode"] as string;
                Session.Remove("CaptchaCode");
                if (string.IsNullOrWhiteSpace(sessionCaptcha) || string.IsNullOrWhiteSpace(captchaCode) || !string.Equals(sessionCaptcha, captchaCode, StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] = "Mã xác nhận bảo mật (CAPTCHA) không chính xác hoặc đã hết hạn.";
                    return RedirectToAction("Index", new { controlId = controlId, formCode = formCode });
                }
            }

            // Xác thực các trường bắt buộc và định dạng Regex (với timeout chống ReDoS)
            var values = new Dictionary<string, string>();
            foreach (var field in form.Fields)
            {
                string rawVal = formCollection[field.FieldKey];
                if (field.IsRequired && string.IsNullOrWhiteSpace(rawVal))
                {
                    TempData["ErrorMessage"] = $"Vui lòng nhập đầy đủ thông tin: {field.FieldLabel}";
                    return RedirectToAction("Index", new { controlId = controlId, formCode = formCode });
                }

                if (!string.IsNullOrWhiteSpace(rawVal) && !string.IsNullOrWhiteSpace(field.ValidationRegex))
                {
                    bool isValidFormat = false;
                    try
                    {
                        isValidFormat = Regex.IsMatch(rawVal, field.ValidationRegex, RegexOptions.None, TimeSpan.FromMilliseconds(250));
                    }
                    catch (RegexMatchTimeoutException)
                    {
                        isValidFormat = false;
                    }

                    if (!isValidFormat)
                    {
                        TempData["ErrorMessage"] = !string.IsNullOrWhiteSpace(field.ErrorMessage)
                            ? field.ErrorMessage
                            : $"Định dạng trường '{field.FieldLabel}' không hợp lệ.";
                        return RedirectToAction("Index", new { controlId = controlId, formCode = formCode });
                    }
                }

                values[field.FieldKey] = rawVal ?? "";
            }

            string ip = Request.UserHostAddress;
            string ua = Request.UserAgent;
            int submissionId = CitizenService.SubmitFormValues(form.FormId, values, ip, ua);

            TempData["SuccessMessage"] = !string.IsNullOrWhiteSpace(form.SuccessMessage)
                ? form.SuccessMessage
                : "Gửi thông tin thành công! Cảm ơn Quý vị đã hoàn thành biểu mẫu.";

            return RedirectToAction("Index", new { controlId = controlId, formCode = formCode });
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Config(DynamicFormConfigModel model)
        {
            if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))
                return RedirectToAction("Login", "Account", new { area = "" });

            if (model.ControlId.HasValue)
            {
                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
            }
            return RedirectToAction("Index", new { controlId = model.ControlId });
        }
    }
}
