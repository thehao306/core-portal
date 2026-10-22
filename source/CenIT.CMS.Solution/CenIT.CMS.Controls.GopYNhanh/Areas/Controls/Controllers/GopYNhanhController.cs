using CaptchaMvc.HtmlHelpers;
using CenIT.CMS.Controls.GopYNhanh.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading;
using System.Web.Mvc;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Members.Mail;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class GopYNhanhController : AppController
    {
        private readonly SysConfigCache _sysConfigCache;

        public GopYNhanhController()
        {
            _sysConfigCache = new SysConfigCache();
        }

        // GET: Controls/GopYNhanh
        public ActionResult Index(Guid? controlId = null)
        {
            return PartialView("Index", new GopYNhanhInputModel
            {
                ControlId = controlId,
                Culture = Thread.CurrentThread.CurrentUICulture.Name
            });
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SendFeedback(GopYNhanhInputModel model)
        {
            SetCurrentCulture(model.Culture);
            try
            {
                if (string.IsNullOrWhiteSpace(model.FullName))
                {
                    ModelState.AddModelError("FullName", Lang.T("contact_name_required"));
                }

                if (string.IsNullOrWhiteSpace(model.Content))
                {
                    ModelState.AddModelError("Content", Lang.T("contact_content_required"));
                }

                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    ModelState.AddModelError("Email", Lang.T("DangKyDuAn_Email_required"));
                }
                else
                {
                    var emailRegex = new Regex(@"^\S+@\S+\.\S+$");
                    if (!emailRegex.IsMatch(model.Email))
                    {
                        ModelState.AddModelError("Email", Lang.T("contact_email_invalid"));
                    }
                }

                //if (!string.IsNullOrWhiteSpace(model.Phone))
                //{
                //    var phoneRegex = new Regex(@"^(0|\+84)[0-9]{9,10}$");
                //    if (!phoneRegex.IsMatch(model.Phone))
                //    {
                //        ModelState.AddModelError("Phone", Localize("Số điện thoại không đúng định dạng.", "Invalid phone number format."));
                //    }
                //}

                if (!this.IsCaptchaValid(Lang.T("captcha_invalid")))
                {
                    ModelState.AddModelError("CaptchaInputText", Lang.T("captcha_invalid"));
                }

                if (!ModelState.IsValid)
                {
                    return PartialView("_FeedbackForm", model);
                }

                var subject = "Góp ý nhanh";
                var mailBodyHtml = BuildFeedbackMailBody(model);

                var mailCredential = ConfigurationManager.AppSettings["Email_UserCredential"];
                var mailSupport = _sysConfigCache.GetViaKey("Email_Support");
                var mailSupportCC = _sysConfigCache.GetViaKey("Email_Support_CC");
                var mailSupportBCC = _sysConfigCache.GetViaKey("Email_Support_BCC");

                var mailCC = mailSupportCC != null ? mailSupportCC.ConfigValue : mailCredential;
                var mailTo = mailSupport != null ? mailSupport.ConfigValue : mailCC;
                var mailBCC = mailSupportBCC != null ? mailSupportBCC.ConfigValue : "";

                var mail = new MailModel
                {
                    Subject = subject,
                    To = new List<string> { mailTo },
                    Cc = new List<string> { mailCC },
                    Body = mailBodyHtml,
                    IsBodyHtml = true,
                    DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                    DicImgs = new Dictionary<string, byte[]>()
                };

                if (!string.IsNullOrWhiteSpace(mailBCC))
                {
                    mail.Bcc = new List<string> { mailBCC };
                }

                var logoPath = ConfigurationManager.AppSettings["Logo_App_Path"];
                if (!string.IsNullOrWhiteSpace(logoPath))
                {
                    var physicalLogoPath = Server.MapPath(logoPath);
                    if (!string.IsNullOrWhiteSpace(physicalLogoPath) && System.IO.File.Exists(physicalLogoPath))
                    {
                        mail.DicImgs.Add("LogoApp", System.IO.File.ReadAllBytes(physicalLogoPath));
                    }
                }

                AppProcessor.Mailer.PushEmail(new List<MailModel> { mail });
            }
            catch (Exception)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage(Localize("Yêu cầu đã gửi thất bại !", "Sending request failed!"), EnumProcessType.NonFormat, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                status = true,
                message = CreateMessage(Localize("Yêu cầu đã được gửi đến quản trị viên.", "Your request has been sent to the administrator."), EnumProcessType.NonFormat, EnumMsgIcon.Success),
                thanksText = Localize("Cảm ơn bạn đã gửi góp ý đến quản trị viên.", "Thank you for sending your feedback to the administrator.")
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult RefreshCaptcha(string culture = null)
        {
            SetCurrentCulture(culture);
            return PartialView("_CaptchaPartial", new GopYNhanhInputModel { Culture = culture });
        }

        private static string BuildFeedbackMailBody(GopYNhanhInputModel model)
        {
            var html = new StringBuilder();
            html.Append("<div style='font-family:Arial,Helvetica,sans-serif;font-size:14px;color:#333'>");
            html.Append("<h3 style='margin:0 0 12px'>Góp ý nhanh từ website</h3>");
            html.AppendFormat("<p><strong>Họ tên:</strong> {0}</p>", model.FullName);

            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                html.AppendFormat("<p><strong>Email:</strong> {0}</p>", model.Email);
            }

            //if (!string.IsNullOrWhiteSpace(model.Phone))
            //{
            //    html.AppendFormat("<p><strong>Số điện thoại:</strong> {0}</p>", model.Phone);
            //}

            html.AppendFormat("<p><strong>Nội dung góp ý:</strong></p><div style='white-space:pre-line'>{0}</div>", model.Content);
            html.Append("</div>");
            return html.ToString();
        }

        private static string Localize(string viText, string enText)
        {
            var isVi = System.Threading.Thread.CurrentThread.CurrentUICulture.Name.ToLower().StartsWith("vi");
            return isVi ? viText : enText;
        }

        private static void SetCurrentCulture(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture))
            {
                return;
            }

            try
            {
                var cultureInfo = new CultureInfo(culture);
                Thread.CurrentThread.CurrentCulture = cultureInfo;
                Thread.CurrentThread.CurrentUICulture = cultureInfo;
            }
            catch
            {
                // Keep current culture when incoming value is invalid.
            }
        }
    }
}