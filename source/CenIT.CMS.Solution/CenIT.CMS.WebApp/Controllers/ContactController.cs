using CaptchaMvc.HtmlHelpers;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.WebApp.Models;
using Ganss.XSS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class ContactController : AppController
    {
        private readonly SysConfigCache _sysConfigCache;
        // [Config] Gioi han tep dinh kem doc tu Configs/AppSettings.config
        //   ExtensionAttachment  : danh sach duoi cho phep
        //   AttachmentMaxSizeMB  : dung luong toi da moi file (MB)
        //   AttachmentMaxCount   : so file toi da
        // Co gia tri mac dinh de khong vo neu thieu key trong config.
        private static readonly string[] AllowedAttachmentExtensions =
            (ConfigurationManager.AppSettings["ExtensionAttachment"]
                ?? ".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png,.gif,.zip,.rar")
            .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim().ToLowerInvariant())
            .ToArray();

        private static readonly int MaxAttachmentSizeMB = ParseConfigInt("AttachmentMaxSizeMB", 10);
        private static readonly int MaxAttachmentSizeBytes = MaxAttachmentSizeMB * 1024 * 1024;
        private static readonly int MaxAttachmentCount = ParseConfigInt("AttachmentMaxCount", 5);

        /// <summary>Doc so nguyen tu AppSettings, tra ve gia tri mac dinh neu thieu/sai.</summary>
        private static int ParseConfigInt(string key, int defaultValue)
        {
            int v;
            return int.TryParse(ConfigurationManager.AppSettings[key], out v) && v > 0
                ? v
                : defaultValue;
        }

        public ContactController()
        {
            PageKey = "lien-he";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("BC7CC529-97F5-4643-BDD2-525F5888CC77"),
                Guid.Parse("D023D536-DABB-4A8E-A4E4-14C86410B050")
            };
            _sysConfigCache = new SysConfigCache();
        }

        public ActionResult Index()
        {
            ContactModel model = new ContactModel();
            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Contact_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_Contact_PageTitle").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_Contact_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_Contact_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return View(model);
        }
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult SendEmail(ContactModel model)
        {
            try
            {
                if (!this.IsCaptchaValid(Lang.T("captcha_invalid")))
                {
                    ModelState.AddModelError("CaptchaInputText", Lang.T("captcha_invalid"));
                }
                if (string.IsNullOrWhiteSpace(model.ten))
                {
                    ModelState.AddModelError("ten", Lang.T("contact_name_required"));
                }
                if (!string.IsNullOrWhiteSpace(model.email) && !IsValidEmail(model.email))
                {
                    ModelState.AddModelError("email", Lang.T("contact_email_invalid"));
                }
                if (string.IsNullOrWhiteSpace(model.title))
                {
                    ModelState.AddModelError("title", Lang.T("contact_title_required"));
                }
                if (string.IsNullOrWhiteSpace(model.phone))
                {
                    ModelState.AddModelError("phone", Lang.T("contact_phone_required"));
                }
                // giải mã HTML
                string contentDecoded = HttpUtility.HtmlDecode(model.content ?? string.Empty);
                // lọc sạn dữ liệu đầu vào (HTML)
                model.content = SanitizeBasicHtml(contentDecoded);
                // bỏ thẻ HTML rỗng trước khi kiểm tra
                string contentText = Regex.Replace(model.content ?? "", "<.*?>", string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(contentText))
                {
                    ModelState.AddModelError("content", Lang.T("contact_content_required"));
                }

                // tệp đính kèm không bắt buộc, chỉ kiểm tra khi người dùng có chọn file
                var validAttachments = model.TepDinhKem?.Where(f => f != null && f.ContentLength > 0).ToList()
                    ?? new List<HttpPostedFileBase>();
                if (validAttachments.Count > MaxAttachmentCount)
                {
                    ModelState.AddModelError("TepDinhKem", $"Chỉ được đính kèm tối đa {MaxAttachmentCount} file");
                }
                foreach (var file in validAttachments)
                {
                    var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                    if (string.IsNullOrEmpty(ext) || !AllowedAttachmentExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("TepDinhKem", $"Định dạng file \"{file.FileName}\" không được hỗ trợ");
                    }
                    else if (file.ContentLength > MaxAttachmentSizeBytes)
                    {
                        ModelState.AddModelError("TepDinhKem", $"File \"{file.FileName}\" vượt quá dung lượng cho phép ({MaxAttachmentSizeMB}MB)");
                    }
                }

                if (!ModelState.IsValid)
                {
                    return PartialView("_ContactBody", model);
                }

                model.title = "Liên hệ";
                model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");

                var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(HostingEnvironment.MapPath(@"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateContact.cshtml"), model);

                var mailCredential = ConfigurationManager.AppSettings["Email_UserCredential"];
                // lấy mail quản trị viên và các mail khác
                var mailSupport = _sysConfigCache.GetViaKey("Email_Support");
                var mailSupportCC = _sysConfigCache.GetViaKey("Email_Support_CC");
                var mailSupportBCC = _sysConfigCache.GetViaKey("Email_Support_BCC");
                string mailBCC = (mailSupportBCC != null ? mailSupportBCC.ConfigValue : "");
                string mailCC = (mailSupportCC != null ? mailSupportCC.ConfigValue : mailCredential);
                string mailTo = (mailSupport != null ? mailSupport.ConfigValue : mailCC);

                var mail = new MailModel
                {
                    Subject = model.title,
                    To = new List<string> { mailTo },
                    Cc = new List<string> { mailCC },
                    Body = mailBodyHtml,
                    IsBodyHtml = true,
                    DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                    //DicImgs = new Dictionary<string, byte[]>
                    //{
                    //    {
                    //        "LogoApp", System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                    //    }
                    //}
                };

                if (mailBCC != "")
                {
                    mail.Bcc = new List<string> { mailBCC };
                }

                // đính kèm file gửi kèm mail (nếu có)
                if (validAttachments.Count > 0)
                {
                    mail.Attachments = new Dictionary<string, byte[]>();
                    foreach (var file in validAttachments)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.InputStream.CopyTo(ms);
                            mail.Attachments[Path.GetFileName(file.FileName)] = ms.ToArray();
                        }
                    }
                }

                AppProcessor.Mailer.PushEmail(new List<MailModel> { mail });
            }
            catch (Exception ex)
            {
                // [FIX] Truoc day chi "var loi = ex.Message;" roi BO DI -> khong the
                // biet nguyen nhan that khi gui mail that bai. Ghi log day du
                // (ke ca InnerException) de chan doan.
                AppProcessor.Logger.Message("CONTACT SendEmail ERROR: " + ex.ToString());
                AppProcessor.Logger.Error(ex);

                return Json(new
                {
                    status = false,
                    message = CreateMessage($"Yêu cầu đã gửi thất bại !", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }
            // gửi thành công - hiển thị toast và reset form
            return Json(new
            {
                status = true,
                message = CreateMessage($"Yêu cầu đã được gửi đến quản trị viên.", EnumProcessType.NonFormat, EnumMsgIcon.Success)
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Validate email format
        /// </summary>
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sinh captcha
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult RefreshCaptcha(string culture)
        {
            var cultureInfo = new CultureInfo(culture);
            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            return PartialView("_CaptchaPartial");
        }

        private static string SanitizeBasicHtml(string rawHtml)
        {
            if (string.IsNullOrWhiteSpace(rawHtml))
                return string.Empty;

            var sanitizer = new HtmlSanitizer();

            // Xóa danh sách mặc định và chỉ cho phép các thẻ cơ bản
            sanitizer.AllowedTags.Clear();
            sanitizer.AllowedTags.Add("b");
            sanitizer.AllowedTags.Add("strong");
            sanitizer.AllowedTags.Add("i");
            sanitizer.AllowedTags.Add("em");
            sanitizer.AllowedTags.Add("u");
            sanitizer.AllowedTags.Add("p");
            sanitizer.AllowedTags.Add("br");
            sanitizer.AllowedTags.Add("ul");
            sanitizer.AllowedTags.Add("ol");
            sanitizer.AllowedTags.Add("li");

            // Xóa sạch thuộc tính (attributes) và CSS inline
            sanitizer.AllowedAttributes.Clear();
            sanitizer.AllowedCssProperties.Clear();

            return sanitizer.Sanitize(rawHtml);
        }
    }
}