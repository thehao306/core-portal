using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using CenIT.CMS.Module.BackEnd.Cores.Models.InNo;
using System.IO;
using System.Linq;
using CenIT.CMS.Core.Helper;
using System.Web.Hosting;
using System.Configuration;
using TSFramework.App.Processors;
using CaptchaMvc.HtmlHelpers;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Caches.InNo;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class DangKyDuAnController : AppController
    {
        private readonly INNO_DangKyDuAnCache _dkdaCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly string _DangKyDuAnTitle = AppProcessor.Messagor.GetMessage("DangKyDuAn_Title");


        public DangKyDuAnController()
        {
            PageKey = "dang-ky-du-an";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("CB64D58A-49E1-4267-866A-C283214143E9"),
                Guid.Parse("6DCA1718-4691-4ED8-8FCA-14D452C459F0")
            };
            _dkdaCache = new INNO_DangKyDuAnCache();
            _sysConfigCache = new SysConfigCache();
        }

        #region Load tin tài chính
        public ActionResult Index(string cate = null)
        {          
            var model = new INNO_DangKyDuAnModel();
            // Lay DS dia diem tham quan tu SysConfig
            return View("Index", model);
        }

        //[AjaxOnly]
        [HttpPost]
        //[ActionType(Type = EnumActionType.Add)]
        //[ValidateInput(false)]
        public ActionResult Add(INNO_DangKyDuAnModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TenDuAn))
            {
                ModelState.AddModelError("TenDuAn", Lang.T("DangKyDuAn_TenDuAn_required"));
            }
            if (string.IsNullOrWhiteSpace(model.TenNguoiDangKy))
            {
                ModelState.AddModelError("TenNguoiDangKy", Lang.T("DangKyDuAn_TenNguoiDangKy_required"));
            }
            if (string.IsNullOrWhiteSpace(model.SdtNguoiDangKy))
            {
                ModelState.AddModelError("SdtNguoiDangKy", Lang.T("DangKyDuAn_SdtNguoiDangKy_required"));
            }
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError("Email", Lang.T("DangKyDuAn_Email_required"));
            }      

            if (!ModelState.IsValid)
            {
                return PartialView("_DangKyDuAnBody", model);
            }
            if (!this.IsCaptchaValid(Lang.T("captcha_invalid")))
            {
                ModelState.AddModelError(
                    "CaptchaInputText",
                    Lang.T("captcha_invalid")
                );
                return PartialView("_DangKyDuAnBody", model);
            }      
    
                string response;
            bool isSuccess = false;

            var result = _dkdaCache.Save(model, model.TenNguoiDangKy);

            if (result == 0)
                response = CreateMessage($"{_DangKyDuAnTitle} [{model.TenDuAn}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_DangKyDuAnTitle} [{model.TenDuAn}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
            {
               
                model.title = "Đăng ký dự án";
                            model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                            // lấy mail quản trị viên
                            var mailSupport = _sysConfigCache.GetViaKey("Email_Support");
                            var mailCredential = ConfigurationManager.AppSettings["Email_UserCredential"];
                            string mailTo = (mailSupport != null ? mailSupport.ConfigValue : mailCredential?.ToString());
                            var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                                HostingEnvironment.MapPath(@"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateDangKyDuAn.cshtml"), model);

                            AppProcessor.Mailer.PushEmail(new List<MailModel> {
                                new MailModel
                                {
                                    Subject = "Đăng ký dự án",
                                    To = new List<string> { mailTo },
                                    Body = mailBodyHtml,
                                    IsBodyHtml = true,
                                    DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                                    DicImgs = new Dictionary<string, byte[]>
                                    {                                       
                                        {
                                            "LogoApp", System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                                        }
                                    }
                                }
            });
                response = CreateMessage($"{_DangKyDuAnTitle} [{model.TenDuAn}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
                isSuccess = true;
            }    
                
            return Json(new { status = isSuccess, message = response }, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// Sinh captcha
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult RefreshCaptcha()
        {
            //this.GenerateCaptchaValue(2);
            return PartialView("_CaptchaPartial");
        }
        #endregion
    }
}
