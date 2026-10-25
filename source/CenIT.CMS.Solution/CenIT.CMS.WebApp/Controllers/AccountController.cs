using CenIT.CMS.WebApp.Services;
﻿using CaptchaMvc.HtmlHelpers;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.WebApp.Models;
using Google.Authenticator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.SessionState;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    public class AccountController : AppController
    {
        private const string SESSION_VARIABLE_NAME = "SessionNumber";
        private readonly SysUserCache _userCache;
        private readonly SysConfigCache _configsCache;
        private readonly SysRoleCache _roleCache;
        private readonly SysUserBiz _userBiz;
        private readonly string _avatarFolderPath = ConfigurationManager.AppSettings["AppAvatarFolder_Path"];
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");
        private readonly string _extensionAnh = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg").ToLower();
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "");

        public AccountController()
        {
            _userBiz = new SysUserBiz();
            _userCache = new SysUserCache();
            _roleCache = new SysRoleCache();
            _configsCache = new SysConfigCache();
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl = "")
        {
            if (User?.Identity?.IsAuthenticated ?? false)
                return RedirectToAction("Index", "Home", new { area = "BackEnd" });


            if (Session[SESSION_VARIABLE_NAME] == null) Session[SESSION_VARIABLE_NAME] = 0;

            Session.Clear();
            Session.Abandon();
            var ssidManager = new SessionIDManager();
            ssidManager.RemoveSessionID(System.Web.HttpContext.Current);
            var newId = ssidManager.CreateSessionID(System.Web.HttpContext.Current);
            bool isRedirected;
            bool isAdded;
            ssidManager.SaveSessionID(System.Web.HttpContext.Current, newId, out isRedirected, out isAdded);
            ViewBag.ReturnUrl = returnUrl;
            FormsAuthentication.SignOut();
            if (Request.IsAjaxRequest()) Response.StatusCode = 401;
            return View();
        }

        /// <summary>
        /// Sinh captcha
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ActionResult RefreshCaptcha()
        {
            //this.GenerateCaptchaValue(2);
            return PartialView("_CaptchaPartial");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF: form Login đã phát hành @Html.AntiForgeryToken(), ajaxForm gửi kèm token.
        public ActionResult Login(LoginModel model, string returnUrl = "")
        {
            var clientIp = Request.UserHostAddress ?? "";
            // [ATTT SEC-10] Chống Brute-Force: Kiểm tra IP / Tài khoản có bị khóa tạm thời 15 phút không
            if (LoginAttemptManager.IsLocked(clientIp, model?.UserName))
            {
                SendResponseNotify("MsgLoginFail", "Địa chỉ IP hoặc tài khoản đã bị khóa tạm thời 15 phút do nhập sai quá 5 lần liên tiếp.", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return PartialView("_LoginBody", model);
            }
            // [WP-1.5 / UC 3.1.1] Kiểm tra Captcha khi bật cấu hình EnableLoginCaptcha=true
            bool enableLoginCaptcha = string.Equals(ConfigurationManager.AppSettings["EnableLoginCaptcha"], "true", StringComparison.OrdinalIgnoreCase);
            if (enableLoginCaptcha && !this.IsCaptchaValid("Captcha không chính xác"))
            {
                ModelState.AddModelError("CaptchaInputText", "Mã xác thực Captcha không chính xác");
                return PartialView("_LoginBody", model);
            }

            var iRequestCount = 0;
            if (Session[SESSION_VARIABLE_NAME] == null) // should not happen!
            {
                Session[SESSION_VARIABLE_NAME] = 0;
            }
            else
            {
                var n = (int)Session[SESSION_VARIABLE_NAME];
                n++;
                Session[SESSION_VARIABLE_NAME] = n;
                iRequestCount = n;
            }

            //if (iRequestCount >= 3) model.NeedCaptcha = true;

            if ((!ModelState.IsValidField("UserName") && !ModelState.IsValidField("Email")) ||
                !ModelState.IsValidField("Password")) return PartialView("_LoginBody", model);

            model.SenderIP = Request.UserHostAddress;
            model.SenderHeader = string.Join(",", Request.Headers);
            var md5UserName = EString.StringToMd5(model.UserName);
            var checkOTPAuth = ConfigurationManager.AppSettings["AppCheckOTPAuth"] == "true";
            if (!checkOTPAuth)
            {
                //var isAuthen = Membership.ValidateUser(model.UserName, model.Password);
                var userApi = new SysUserCache();
                var reusult = userApi.Login(model.UserName, model.Password);
                //if (!isAuthen)
                if (reusult == null)
                {
                    var msgAuthIncorrect = AppProcessor.Messagor.GetMessage("Authorize_LoginIncorrect");
                    SendResponseNotify("MsgLoginFail", msgAuthIncorrect, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    _userCache.SaveLogin(model.UserName, false, model.SenderIP, model.SenderHeader);
                    LoginAttemptManager.RecordFailedAttempt(clientIp, model.UserName);
                    //model.NeedCaptcha = iRequestCount >= 3;

                    return PartialView("_LoginBody", model);
                }

                var Model = _userCache.GetByUserName(model.UserName);

                if (!Model.IsCheckOTP)
                {
                    Membership.ValidateUser(model.UserName, model.Password);
                    returnUrl = Url.Action("Index", "Home", new { area = "BackEnd" });
                    return Json(new
                    {
                        status = true,
                        returnUrl,
                        message = CreateMessage("Đăng nhập thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success, EnumMsgPlacement.TopCenter)
                    }, JsonRequestBehavior.AllowGet);
                }

                _userCache.SaveLogin(model.UserName, true, model.SenderIP, model.SenderHeader);
                LoginAttemptManager.ResetAttempts(clientIp, model.UserName);
                // [ATTT SEC-AUTH-04] KHONG luu mat khau tho vao Session. Chi danh dau da xac thuc buoc 1.
                Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] = "1";

                var sKey = EString.RandomStringNumber(20);
                var user = _userCache.GetByUserName(model.UserName);

                _userCache.SaveUsernameRegister(model.UserName, sKey);

                if (user.IsFirstLogin)
                {
                    returnUrl = Url.Action("VerifyAuth", "Account", new { area = "", key = sKey });
                }
                else
                {
                    returnUrl = Url.Action("OTP", "Account", new { area = "", key = sKey });
                }

                if (!Url.IsLocalUrl(returnUrl))
                    returnUrl = Url.Action("OTP", "Account", new { area = "", returnUrl = returnUrl, key = sKey });
                return Json(new { status = true, returnUrl, }, JsonRequestBehavior.AllowGet);
            }

            var userModel = _userCache.Login(model.UserName, model.Password);
            var isValid = userModel != null;
            if (!isValid)
            {
                var msgAuthIncorrect = AppProcessor.Messagor.GetMessage("Authorize_LoginIncorrect");
                SendResponseNotify("MsgLoginFail", msgAuthIncorrect, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                _userCache.SaveLogin(model.UserName, false, model.SenderIP, model.SenderHeader);
                    LoginAttemptManager.RecordFailedAttempt(clientIp, model.UserName);
                // model.NeedCaptcha = iRequestCount >= 3;

                return PartialView("_LoginBody", model);
            }

            // [ATTT SEC-AUTH-04] KHONG luu mat khau tho vao Session. Chi danh dau da xac thuc buoc 1.
                Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] = "1";

            returnUrl = Url.Action("OTP", "Account", new { area = "", returnUrl = returnUrl, userName = model.UserName });
            return Json(new { status = true, returnUrl, }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult VerifyAuth(string key, string returnUrl = "")
        {
            var Username = _userCache.GetUsernameRegister(key);

            if (Username == null || key == "") return RedirectToAction("Login", "Account", new { area = "" });
            _userCache.SaveUsernameRegister(Username, "");
            //var userModel = _userCache.GetByEmail(email);
            var userModel = _userCache.GetByUserName(Username);
            if (string.IsNullOrEmpty(userModel.UserName) || userModel == null) return RedirectToAction("Login", new { returnUrl = returnUrl });
            var user = _userCache.GetByUserName(userModel.UserName);

            ConfirmOTPModel model = new ConfirmOTPModel();
            model.UserName = userModel.UserName;
            return View("VerifyAuth", model);

        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF (form có token + submit serialize).
        public ActionResult VerifyAuth(ConfirmOTPModel model)
        {
            var returnUrl = "";
            var token = model.UserOTP;
            if (model.UserOTP == null)
            {
                return PartialView("_VerifyAuthBody", model);
            }
            var user = _userCache.GetByUserName(model.UserName);
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            bool isValid = tfa.ValidateTwoFactorPIN(user.KeyQRcode, token);
            if (isValid)
            {
                Session["id"] = Convert.ToString(model.UserName);
                var md5UserName = EString.StringToMd5(model.UserName);
                // [ATTT SEC-AUTH-04] Da xac thuc buoc 1 (co "1") + OTP dung -> phat hanh cookie
                // truc tiep, khong doc lai mat khau tho.
                var stage1 = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] as string;
                if (string.IsNullOrEmpty(stage1)) return RedirectToAction("Login", "Account", new { area = "" });
                (Membership.Provider as CenIT.Providers.AppMembership.AppMemberShipProvider)?.SignInByUserName(model.UserName);
                ////Lưu lần đầu đăng nhập
                //_userCache.SaveFirstLogin(model.UserName.ToString());

                returnUrl = Url.Action("Index", "Home", new { area = "BackEnd" });
                return Json(new
                {
                    status = true,
                    returnUrl,
                    message = CreateMessage("Đăng nhập thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success, EnumMsgPlacement.TopCenter)
                }, JsonRequestBehavior.AllowGet);

            }

            SendResponseNotify("MsgLoginFail", "Mã xác thực không đúng", EnumProcessType.NonFormat, EnumMsgIcon.Error);
            return PartialView("_VerifyAuthBody", model);
        }

        //Gửi mã xác thực qua email
        #region OTP

        [HttpGet]
        [AllowAnonymous]
        public ActionResult OTP(string id, string key, string returnUrl = "")
        {
            var userModelTemp = _userCache.GetByUserName(id);
            var Username = _userCache.GetUsernameRegister(key);
            var user = _userCache.GetByUserName(Username);

            var userModel = userModelTemp != null ? userModelTemp : user;

            var check = id != null ? id : key;

            if (string.IsNullOrEmpty(check) || userModel == null) return RedirectToAction("Login", new { returnUrl = returnUrl });

            var md5UserName = EString.StringToMd5(userModel.UserName);
            var userOTP = GenerateOTP(6);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP"] = userOTP;
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP-{userOTP}-Expire"] = DateTime.Now.AddSeconds(240);

            #region Send OTP via Email to User

            var mailOTPUser = new SysOTPUserModel
            {
                FullName = userModel.FullName,
                UserName = userModel.UserName,
                Email = userModel.Email,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                UserOTP = userOTP
            };

            var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateOTPUser"]),
                mailOTPUser);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
            {
                new MailModel
                {
                    From = null,
                    DisplayNameFrom = null,
                    Subject =
                        $"[{AppProcessor.Messagor.GetMessage("App_Title")}] OTP tài khoản {userModel.FullName}",
                    To = new List<string> { userModel.Email },
                    IsBodyHtml = true,
                    Body = dataHtml,
                    DicImgs = new Dictionary<string, byte[]>
                    {
                        {
                            "LogoApp",
                            System.IO.File.ReadAllBytes(
                                $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                        }
                    }
                }
            });

            #endregion

            var otpModel = new ConfirmOTPModel
            {
                UserName = userModel.UserName,
                Email = userModel.Email
            };
            ViewBag.ReturnUrl = returnUrl;
            return View(otpModel);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF (form có token + submit serialize).
        public ActionResult ConfirmOTP(ConfirmOTPModel model, string returnUrl = "")
        {
            var md5UserName = EString.StringToMd5(model.UserName);
            // [ATTT SEC-AUTH-04] Kiem tra co da-xac-thuc buoc 1 thay vi mat khau tho.
            var stage1 = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] as string;
            var userOTP = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP"] as string;
            var expireOTP = (DateTime?)Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP-{userOTP}-Expire"];

            if (string.IsNullOrEmpty(stage1) || string.IsNullOrEmpty(userOTP) || expireOTP == null)
            {
                var msgTimeoutOTP = AppProcessor.Messagor.GetMessage("Authorize_TimeoutOTP");
                SendResponseNotify("MsgLoginFail", msgTimeoutOTP, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                model.ReturnUrl = Url.Action("Login", "Account", new { returnUrl = returnUrl });
                model.RedirectToLogin = true;
                return PartialView("_ConfirmOTP", model);
            }

            if (string.IsNullOrEmpty(userOTP) || model.UserOTP != userOTP)
            {
                var msgAuthIncorrect = AppProcessor.Messagor.GetMessage("Authorize_IncorrectOTP");
                SendResponseNotify("MsgLoginFail", msgAuthIncorrect, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                _userCache.SaveLogin(model.UserName, false, Request.UserHostAddress, string.Join(",", Request.Headers));
                model.UserOTP = string.Empty;

                return PartialView("_ConfirmOTP", model);
            }

            if ((expireOTP - DateTime.Now).Value.TotalSeconds <= 0)
            {
                var msgTimeoutOTP = AppProcessor.Messagor.GetMessage("Authorize_TimeoutOTP");
                SendResponseNotify("MsgLoginFail", msgTimeoutOTP, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                model.ReturnUrl = Url.Action("Login", "Account", new { returnUrl = returnUrl });
                model.RedirectToLogin = true;
                return PartialView("_ConfirmOTP", model);
            }

            (Membership.Provider as CenIT.Providers.AppMembership.AppMemberShipProvider)?.SignInByUserName(model.UserName);

            _userCache.SaveLogin(model.UserName, true, Request.UserHostAddress, string.Join(",", Request.Headers));
            if (!Url.IsLocalUrl(returnUrl))
                returnUrl = Url.Action("Index", "Home", new { area = "BackEnd" });

            return Json(new
            {
                status = true,
                returnUrl,
                message = CreateMessage("Đăng nhập thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success,
                    EnumMsgPlacement.TopCenter)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [AllowAnonymous]
        [AjaxOnly]
        public ActionResult ReSendOTP(string id, string returnUrl = "")
        {
            var userModel = _userCache.GetByUserName(id);
            if (string.IsNullOrEmpty(id) || userModel == null) return RedirectToAction("Login", new { returnUrl = returnUrl });

            var md5UserName = EString.StringToMd5(id);
            // [ATTT SEC-AUTH-04] Kiem tra co da-xac-thuc buoc 1 thay vi mat khau tho.
            var stage1 = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{id}"] as string;
            if (string.IsNullOrEmpty(stage1)) return RedirectToAction("Login", new { returnUrl = returnUrl });

            var userOTP = GenerateOTP(6);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP"] = userOTP;
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP-{userOTP}-Expire"] = DateTime.Now.AddSeconds(240);
            #region Send OTP via Email to User

            var mailOTPUser = new SysOTPUserModel
            {
                FullName = userModel.FullName,
                UserName = userModel.UserName,
                Email = userModel.Email,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                UserOTP = userOTP
            };

            var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateOTPUser"]),
                mailOTPUser);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
            {
                new MailModel
                {
                    From = null,
                    DisplayNameFrom = null,
                    Subject =
                        $"[{AppProcessor.Messagor.GetMessage("App_Title")}] OTP tài khoản {userModel.FullName}",
                    To = new List<string> { userModel.Email },
                    IsBodyHtml = true,
                    Body = dataHtml,
                    DicImgs = new Dictionary<string, byte[]>
                    {
                        {
                            "LogoVNPT",
                            System.IO.File.ReadAllBytes(
                                $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_VNPT_Path"])}")
                        },
                        {
                            "LogoApp",
                            System.IO.File.ReadAllBytes(
                                $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                        }
                    }
                }
            });

            #endregion

            return Json(new
            {
                status = true,
                message = CreateMessage($"Hệ thống đã gửi lại mã xác thực OTP tới email: {userModel.Email}", EnumProcessType.NonFormat, EnumMsgIcon.Success,
                    EnumMsgPlacement.TopCenter)
            }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Profile

        [AjaxOnly]
        [HttpGet]
        [AllowAnyPermission]
        public ActionResult ChangeProfile(string userName)
        {
            // [ATTT SEC-ACL-01] IDOR: bo qua userName tu client, chi cho xem ho so CHINH CHU.
            userName = User.UserName;
            var currentUser = _userCache.GetByUserName(userName);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            currentUser.RoleIDs = string.Join(",", _userCache.GetRoles(currentUser.UserId).Select(g => g.RoleId));
            currentUser.ListRoles = _roleCache.GetAll();
            string fileName = "qrcode.png?r=" + currentUser.KeyQRcode;
            if (string.IsNullOrEmpty(currentUser.KeyQRcode))
            {
                currentUser.KeyQRcode = EString.RandomStringNumber(16);
                TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
                var host = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                var setupInfo = tfa.GenerateSetupCode(host + " Auth", currentUser.UserName, currentUser.KeyQRcode, false, 2);
                ViewBag.BarcodeImageUrl = setupInfo.QrCodeSetupImageUrl;
                ViewBag.SetupCode = setupInfo.ManualEntryKey;
            }
            else
            {
                ViewBag.BarcodeImageUrl = $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{fileName}";
            }
            var md5UserName = EString.StringToMd5(userName);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] = null;

            currentUser.AvatarPath = string.IsNullOrEmpty(currentUser.Avatar)
            ? null
            : $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{currentUser.Avatar}";
            return PartialView("_Profile", currentUser);
        }

        [HttpPost]
        [AllowAnyPermission]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF (form có token + submit serialize).
        public ActionResult ChangeProfile(SysUserModel model)
        {
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");
            ModelState.Remove("Reason");

            // [ATTT SEC-ACL-01] Chặn mass-assignment: trước đây UserId/RoleIDs/IsCheckOTP
            // bind thẳng từ request -> user thường tự nâng quyền hoặc sửa hồ sơ người khác.
            // Nay mọi trường nhạy cảm đều lấy lại từ bản ghi của chính người đang đăng nhập.
            var selfUser = _userCache.GetByUserName(User.UserName);
            if (selfUser == null)
                return Json(new
                {
                    status = false,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            // [ATTT SEC-ACL-01] Khóa các trường NGUY HIỂM (định danh + phân quyền) — lấy lại từ DB,
            // KHÔNG cho client đổi. Đây mới là thứ mass-assignment có thể lợi dụng để nâng quyền.
            model.UserId = selfUser.UserId;
            model.UserName = selfUser.UserName;
            model.RoleIDs = string.Join(",", _userCache.GetRoles(selfUser.UserId).Select(g => g.RoleId));
            // [FIX] IsCheckOTP là cài đặt bảo mật CÁ NHÂN của chính user (tự bật/tắt 2FA của mình)
            // -> GIỮ giá trị từ form. Trước đây ghi đè bằng giá trị cũ khiến không bật được 2FA.
            // model.IsCheckOTP giữ nguyên như client gửi.
            model.IsFirstLogin = selfUser.IsFirstLogin;

            if (ModelState.IsValid)
            {
                string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
                Regex regex = new Regex(strRegex);
                if (!regex.IsMatch(model.Email))
                {
                    ModelState.AddModelError("Email", "Email không hợp lệ");
                    model.AvatarPath = string.IsNullOrEmpty(model.Avatar)
                        ? null
                        : $"{_avatarFolderPath}/{model.UserId.ToString()}/{model.Avatar}";
                    return PartialView("_ProfileView", model);
                }
                int? userId;
                model.RoleIDs = string.IsNullOrEmpty(model.RoleIDs) ? null : model.RoleIDs.Trim(',');
                var md5UserName = EString.StringToMd5(model.UserName);
                string keyQR = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] as string;
                if (!string.IsNullOrEmpty(model.Password))
                {
                    userId = _userCache.Save(new SysUserModel
                    {
                        UserId = model.UserId,
                        FullName = model.FullName,
                        UserName = model.UserName,
                        Email = model.Email,
                        RoleIDs = model.RoleIDs,
                        IsActive = true,
                        IsFirstLogin = model.IsFirstLogin,
                        IsCheckOTP = model.IsCheckOTP,
                        KeyQRcode = keyQR == null ? model.KeyQRcode : keyQR,
                        Reason = "Thay đổi thông tin cá nhân"
                    }, User.UserName);
                }
                else
                {
                    userId = _userCache.Save(new SysUserModel
                    {
                        UserId = model.UserId,
                        FullName = model.FullName,
                        UserName = model.UserName,
                        Email = model.Email,
                        Password = null,
                        Salt = null,
                        Avatar = model.AvatarFileBase == null ? null : $"Avatar{Path.GetExtension(model.AvatarFileBase?.FileName)}",//string.IsNullOrEmpty(model.Avatar) ? model.AvatarFileBase?.FileName : model.Avatar,
                        RoleIDs = model.RoleIDs,
                        IsActive = true,
                        IsFirstLogin = model.IsFirstLogin,
                        IsCheckOTP = model.IsCheckOTP,
                        KeyQRcode = keyQR == null ? model.KeyQRcode : keyQR,
                        Reason = "Thay đổi thông tin cá nhân"
                    }, User.UserName);
                }

                if (userId == -9)
                {
                    return Json(new { status = true, message = CreateMessage($"{_userTitle} <b>[{model.UserName}]</b>", EnumProcessType.DataExisted, EnumMsgIcon.Error) });
                }

                if (model.AvatarFileBase != null && model.AvatarFileBase.ContentLength > 0)
                {
                    // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                    var fileExtension = (Path.GetExtension(model.AvatarFileBase.FileName) ?? "").ToLower();
                    if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                        && _extensionAnh.Contains(fileExtension) == true)
                    {
                        // lưu tập tin với tên cứng [avatar.fileExtension]
                        SaveAvatar(model.AvatarFileBase, _avatarFolderPath, userId);
                    }
                    else
                    {
                        // lỗi tập tin không hợp lệ !
                        return Json(new { status = true, message = CreateMessage($"Tập tin không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                    }
                }

                /*
                // code cũ
                if (model.AvatarFileBase != null)
                {
                    SaveAvatar(model.AvatarFileBase, _avatarFolderPath, userId);
                }
                */

                Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] = null;

                var response = CreateMessage($"{_userTitle} [{model.FullName}]", EnumProcessType.Edit,
                    userId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }
            model.ListRoles = _roleCache.GetAll();
            model.AvatarPath = string.IsNullOrEmpty(model.Avatar) ? null : $"{_avatarFolderPath}/{model.UserId.ToString()}/{model.Avatar}";
            return PartialView("_ProfileView", model);
        }

        [HttpGet]
        [AllowAnyPermission]
        [AjaxOnly]
        public ActionResult GeneratorQRCode(string id, string returnUrl = "")
        {
            // [ATTT SEC-AUTH-07] Trước đây endpoint này ẩn danh và ghi đè secret TOTP của
            // bất kỳ username nào -> vô hiệu hoá 2FA của nạn nhân. Nay chỉ cho phép chính chủ.
            if (string.IsNullOrEmpty(id) ||
                !string.Equals(id, User.UserName, StringComparison.OrdinalIgnoreCase))
                return Json(new
                {
                    status = false,
                    message = CreateMessage("Không có quyền thực hiện thao tác này",
                        EnumProcessType.NonFormat, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            var currentUser = _userCache.GetByUserName(id);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            currentUser.RoleIDs = string.Join(",", _userCache.GetRoles(currentUser.UserId).Select(g => g.RoleId));
            currentUser.ListRoles = _roleCache.GetAll();
            currentUser.KeyQRcode = EString.RandomStringNumber(16);

            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            var host = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
            var setupInfo = tfa.GenerateSetupCode(host + " Auth", currentUser.UserName, currentUser.KeyQRcode, false, 2);

            ViewBag.BarcodeImageUrl = setupInfo.QrCodeSetupImageUrl;
            ViewBag.SetupCode = setupInfo.ManualEntryKey;
            currentUser.AvatarPath = string.IsNullOrEmpty(currentUser.Avatar)
                ? null
                : $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{currentUser.Avatar}";
            //return PartialView("_Profile", currentUser);
            Guid fileGuid = Guid.NewGuid();
            string GuidString = Convert.ToBase64String(fileGuid.ToByteArray());
            GuidString = GuidString.Replace("=", "");
            GuidString = GuidString.Replace("+", "");
            var base64 = ViewBag.BarcodeImageUrl.Replace("data:image/png;base64,", "");
            string fileName = "qrcode.png";
            string fileImage = "qrcode.png?r=" + currentUser.KeyQRcode;
            byte[] imageBytes = Convert.FromBase64String(base64);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            System.Drawing.Image image = System.Drawing.Image.FromStream(ms, true);
            // [FIX] Tạo thư mục avatar của user nếu chưa có -> tránh Image.Save ném lỗi 500
            // khi user chưa từng có avatar (thư mục /avatars/{UserId} chưa tồn tại).
            var qrSavePath = Server.MapPath($"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{fileName}");
            var qrSaveDir = Path.GetDirectoryName(qrSavePath);
            if (!string.IsNullOrEmpty(qrSaveDir) && !Directory.Exists(qrSaveDir))
                Directory.CreateDirectory(qrSaveDir);
            image.Save(qrSavePath, System.Drawing.Imaging.ImageFormat.Png);

            _userCache.Save(new SysUserModel
            {
                UserId = currentUser.UserId,
                FullName = currentUser.FullName,
                UserName = currentUser.UserName,
                Email = currentUser.Email,
                Password = null,
                Salt = null,
                Avatar = currentUser.AvatarFileBase == null ? null : $"Avatar{Path.GetExtension(currentUser.AvatarFileBase?.FileName)}",//string.IsNullOrEmpty(model.Avatar) ? model.AvatarFileBase?.FileName : model.Avatar,
                RoleIDs = currentUser.RoleIDs,
                IsActive = true,
                IsFirstLogin = currentUser.IsFirstLogin,
                IsCheckOTP = currentUser.IsCheckOTP,
                KeyQRcode = currentUser.KeyQRcode,
                Reason = "Thay đổi thông tin cá nhân" + "_" + currentUser.KeyQRcode
            }, User.UserName);
            var md5UserName = EString.StringToMd5(id);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] = currentUser.KeyQRcode;
            return Json(new
            {
                status = true,
                data = $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{fileImage}",
                message = CreateMessage($"Tạo mã QR thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success,
                    EnumMsgPlacement.TopCenter)
            }, JsonRequestBehavior.AllowGet);

        }

        #endregion

        #region Extend Functions

        private void SaveAvatar(HttpPostedFileBase avatarFileBase, string virtualAvatarFolderPath, int? employeeId)
        {
            if (avatarFileBase == null || employeeId <= 0 || string.IsNullOrEmpty(virtualAvatarFolderPath)) return;
            var absoluteAvatarFolderPath = HostingEnvironment.MapPath(virtualAvatarFolderPath);
            if (string.IsNullOrEmpty(absoluteAvatarFolderPath)) return;

            absoluteAvatarFolderPath = Path.Combine(absoluteAvatarFolderPath, employeeId.ToString());

            if (!Directory.Exists(absoluteAvatarFolderPath)) Directory.CreateDirectory(absoluteAvatarFolderPath);

            avatarFileBase.SaveAs(Path.Combine(absoluteAvatarFolderPath, $"avatar{Path.GetExtension(avatarFileBase.FileName)}"));
        }

        #endregion

        [HttpGet]
        [AllowAnyPermission]
        public ActionResult ChangePassword(string userName)
        {
            // [ATTT SEC-ACL-01] IDOR: bo qua userName tu client, chi doi mat khau CHINH CHU.
            userName = User.UserName;
            var currentUser = _userCache.GetByUserName(userName);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            return PartialView("_ChangePassword", new ChangePasswordModel
            {
                UserName = currentUser.UserName,
            });
        }

        [HttpPost]
        [AllowAnyPermission]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF (form có token + submit serialize).
        public ActionResult ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid) return PartialView("_PasswordModel", model);

            // [ATTT SEC-ACL-01] Chi cho doi mat khau CHINH CHU (bo qua UserName tu client).
            model.UserName = User.UserName;

            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_PasswordModel", model);
            }

            if (PasswordInBlacklist(model.NewPassword))
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu yếu");
                return PartialView("_PasswordModel", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var changePasswordResult = _userCache.ChangePassword(model.UserName, model.CurrentPassword, passwordHash, salt, "Đổi mật khẩu", model.UserName);

            switch (changePasswordResult)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case -2:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Mật khẩu hiện tại không đúng", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case 0:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                default:
                    AppProcessor.Notifider.ForceLogout(model.UserName);
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AllowAnyPermission]
        public ActionResult ResetPassword(string userName, string token)
        {
            var currentUser = _userCache.GetByUserName(userName);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"Tài khoản {userName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            if (!currentUser.IsActive)
                return Json(new
                {
                    status = true,
                    message = CreateMessage(
                        $"Tài khoản <b>[{currentUser.FullName} - {currentUser.UserName}]</b> đã ngưng hoạt động.",
                        EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });

            var resetPasswordModel = new ResetPasswordModel { UserName = currentUser.UserName };

            bool isCorrect;
            var decryptToken = EStringCipher.Decrypt(token, currentUser.Password, out isCorrect);
            if (isCorrect && !string.IsNullOrEmpty(decryptToken))
            {
                var arrTokens = decryptToken.Split('-');
                var dataTicks = long.Parse(arrTokens.Length > 0 ? arrTokens[1] : "0");
                var timeExpier = new DateTime(dataTicks);
                if (timeExpier >= DateTime.Now) return PartialView("ResetPassword", resetPasswordModel);
                resetPasswordModel.ErrMessage = AppProcessor.Messagor.GetMessage("ResetPassword_Token_Expired_Message");
                resetPasswordModel.IsPermit = false;
                return PartialView("ResetPassword", resetPasswordModel);
            }

            resetPasswordModel.ErrMessage = AppProcessor.Messagor.GetMessage("ResetPassword_Token_Incorrect_Message");
            resetPasswordModel.IsPermit = false;

            return PartialView("ResetPassword", resetPasswordModel);
        }

        [HttpPost]
        [AllowAnyPermission]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF (form có token + submit serialize).
        public ActionResult ResetPassword(ResetPasswordModel model)
        {
            ModelState.Remove("UserName");
            if (!ModelState.IsValid) return PartialView("_ResetPassword", model);

            // [ATTT SEC-ACL-01 / SEC-AUTH-08] Trước đây action nhận thẳng UserName từ request
            // body mà không kiểm tra gì -> bất kỳ ai đăng nhập cũng đổi được mật khẩu của
            // người khác (kể cả admin). Nay bắt buộc: hoặc có token hợp lệ, hoặc chính chủ.
            var targetUserName = ResolveResetTarget(model);
            if (targetUserName == null)
            {
                model.IsPermit = false;
                model.ErrMessage = "Yêu cầu đặt lại mật khẩu không hợp lệ hoặc đã hết hạn";
                ModelState.AddModelError("", model.ErrMessage);
                return PartialView("_ResetPassword", model);
            }
            model.UserName = targetUserName;

            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_ResetPassword", model);
            }

            if (PasswordInBlacklist(model.NewPassword))
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu yếu");
                return PartialView("_PasswordModel", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var idUser = _userCache.ResetPassword(
                model.UserName,
                passwordHash,
                salt,
                "Đặt lại mật khẩu",
                model.UserName
            );
            switch (idUser)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case 0:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                default:
                    AppProcessor.Notifider.ForceLogout(model.UserName);
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AllowAnyPermission] // [ATTT] Đăng xuất cho mọi user đã đăng nhập (không gắn [ActionType] sẽ bị fail-closed chặn).
        public ActionResult Logout()
        {
            var typeMembershipProvider = ConfigurationManager.AppSettings["AppMembershipType"];
            var typeMembershipProviderNotRedirect = ConfigurationManager.AppSettings["MembershipProviderNotRedirect"];

            var isSuccess = Membership.DeleteUser(User.Identity.Name, true);
            if (!isSuccess) return RedirectToAction("Index", "Home");
            if (!string.IsNullOrEmpty(typeMembershipProviderNotRedirect) &&
                typeMembershipProviderNotRedirect.Split(',').Contains(typeMembershipProvider))
                return RedirectToAction("Login", "Account");
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            //return PartialView("_ForgotPassword", new LoginModel());
            ViewBag.NoiDungTieuDe = AppProcessor.Messagor.GetMessage("Message_ForgotPassword");
            ViewBag.NoiDungHienThi = AppProcessor.Messagor.GetMessage("Message_Confirm_ForgotPassword");
            return PartialView("ActiveMail", new ResetPasswordModel());
        }

        //[HttpPost]
        //[AllowAnonymous]
        //public ActionResult ForgotPassword(LoginModel model)
        //{
        //    if (string.IsNullOrEmpty(model.Email))
        //        return Json(new
        //        {
        //            status = false,
        //            message = CreateMessage("Bạn chưa nhập Email.", EnumProcessType.NonFormat, EnumMsgIcon.Error)
        //        }, JsonRequestBehavior.AllowGet);
        //    if (!EString.IsValidEmail(model.Email))
        //        return Json(new
        //        {
        //            status = false,
        //            message = CreateMessage("Email không đúng định dạng.", EnumProcessType.NonFormat, EnumMsgIcon.Error)
        //        }, JsonRequestBehavior.AllowGet);
        //    var userModel = _userCache.GetByEmail(model.Email);
        //    if (userModel == null)
        //        return Json(new
        //        {
        //            status = false,
        //            message = CreateMessage("Thông tin tài khoản không tồn tại", EnumProcessType.NonFormat,
        //                EnumMsgIcon.Error)
        //        }, JsonRequestBehavior.AllowGet);
        //    userModel.Password = EString.GenerateStrongPassword(8);
        //    userModel.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
        //    var baseToken = $"{userModel.Password}-{DateTime.Now.AddHours(24).Ticks}";
        //    var passPharse = userModel.Password;
        //    var tokenResetPassword = EStringCipher.Encrypt(baseToken, passPharse);
        //    userModel.DetailUrl = Url.Action("ResetPassword", "Account",
        //        new { area = "", userName = userModel.UserName, token = tokenResetPassword });
        //    var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
        //        HostingEnvironment.MapPath(
        //            @"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateResetPassword.cshtml"), userModel);
        //    AppProcessor.Mailer.PushEmail(new List<MailModel>
        //    {
        //        new MailModel
        //        {
        //            Subject =
        //                $"[{AppProcessor.Messagor.GetMessage("App_Title")}] {AppProcessor.Messagor.GetMessage("MailSubject_ResetPassword_Message")}",
        //            To = new List<string> { model.Email },
        //            Body = mailBodyHtml,
        //            IsBodyHtml = true,
        //            DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
        //            DicImgs = new Dictionary<string, byte[]>
        //            {
        //                {
        //                    "LogoVNPT",
        //                    System.IO.File.ReadAllBytes(
        //                        $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_VNPT_Path"])}")
        //                },
        //                {
        //                    "LogoApp",
        //                    System.IO.File.ReadAllBytes(
        //                        $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
        //                    //new WebClient().DownloadData(ConfigurationManager.AppSettings["Logo_App_Path"])
        //                }
        //            }
        //        }
        //    });
        //    return Json(new
        //    {
        //        status = true,
        //        message = CreateMessage($"Đã gửi yêu cầu đặt lại mật khẩu đến địa chỉ Email: <b>[{model.Email}]</b> ",
        //            EnumProcessType.NonFormat, EnumMsgIcon.Success)
        //    }, JsonRequestBehavior.AllowGet);
        //}

        #region Extend Functions

        public string GenerateOTP(int otpDigit = 6)
        {
            string nums = "0123456789";
            int len = nums.Length;
            string otp = string.Empty;
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                byte[] buf = new byte[4];
                for (int i = 0; i < otpDigit; i++)
                {
                    string finalDigit;
                    do
                    {
                        rng.GetBytes(buf);
                        int getIndex = (int)(BitConverter.ToUInt32(buf, 0) % (uint)len);
                        finalDigit = nums[getIndex].ToString();
                    } while (otp.IndexOf(finalDigit, StringComparison.Ordinal) != -1);
                    otp += finalDigit;
                }
            }
            return otp;
        }

        #endregion

        // Set Password cho người dùng vừa tạo
        [HttpGet]
        [AllowAnonymous]
        public ActionResult SetPassword(string id)
        {
            // Kiểm tra đối chiếu xem cache còn giữ email của người đăng ký không
            var validEmail = _userCache.GetEmailRegister(id);
            // Nếu quá hạn = null => chọn reset mật khẩu
            if (validEmail == null)
            {
                ViewBag.NoiDungTieuDe = AppProcessor.Messagor.GetMessage("Message_ActiveEmail_Title");
                ViewBag.NoiDungHienThi = AppProcessor.Messagor.GetMessage("Message_ActiveEmail");
                return PartialView("ActiveMail");
            }
            // Nếu đối chiếu giống nhau kết quả sẽ trả về email cần set mật khẩu
            // Sử dụng email trả về để lấy dữ liệu
            var currentUser = _userCache.GetByEmail(validEmail);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            // [ATTT SEC-PWD-08] Mang token dùng-một-lần sang form để bước POST kiểm tra lại.
            var setPasswordModel = new ResetPasswordModel { UserName = currentUser.UserName, Token = id };

            //bool isCorrect;
            //var decryptToken = EStringCipher.Decrypt(token, currentUser.Password, out isCorrect);
            //if (isCorrect && !string.IsNullOrEmpty(decryptToken))
            //{
            //    var arrTokens = decryptToken.Split('-');
            //    var dataTicks = long.Parse(arrTokens.Length > 0 ? arrTokens[1] : "0");
            //    var timeExpier = new DateTime(dataTicks);
            //    if (timeExpier >= DateTime.Now) return PartialView("ResetPassword", resetPasswordModel);
            //    resetPasswordModel.ErrMessage = AppProcessor.Messagor.GetMessage("ResetPassword_Token_Expired_Message");
            //    resetPasswordModel.IsPermit = false;
            //    return PartialView("ResetPassword", resetPasswordModel);
            //}

            return PartialView("SetPassword", setPasswordModel);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken] // [ATTT SEC-17] Chống CSRF (form có token + submit serialize).
        public ActionResult SetPassword(ResetPasswordModel model, string returnUrl = "")
        {
            ModelState.Remove("EmailConfirmPassword");
            ModelState.Remove("UserName");
            if (!ModelState.IsValid) return PartialView("_SetPassword", model);

            // [ATTT SEC-AUTH-08] KHÔNG tin UserName từ client. Bắt buộc phải có token
            // dùng-một-lần còn hiệu lực; danh tính được suy ra từ token, không từ form.
            var registeredEmail = string.IsNullOrEmpty(model.Token)
                ? null
                : _userCache.GetEmailRegister(model.Token);
            if (registeredEmail == null)
            {
                model.IsPermit = false;
                model.ErrMessage = "Liên kết thiết lập mật khẩu không hợp lệ hoặc đã hết hạn";
                ModelState.AddModelError("", model.ErrMessage);
                return PartialView("_SetPassword", model);
            }

            var tokenUser = _userCache.GetByEmail(registeredEmail);
            if (tokenUser == null || !tokenUser.IsActive)
            {
                model.IsPermit = false;
                model.ErrMessage = "Tài khoản không tồn tại hoặc đã ngưng hoạt động";
                ModelState.AddModelError("", model.ErrMessage);
                return PartialView("_SetPassword", model);
            }

            // Danh tính lấy từ token, bỏ qua hoàn toàn giá trị client gửi lên.
            model.UserName = tokenUser.UserName;

            // [ATTT SEC-PWD-05] Áp dụng blacklist mật khẩu yếu như các luồng khác.
            if (PasswordInBlacklist(model.NewPassword))
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu yếu");
                return PartialView("_SetPassword", model);
            }

            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_SetPassword", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var userId = _userCache.ResetPassword(
                model.UserName,
                passwordHash,
                salt,
                "Thiết lập mật khẩu mới",
                model.UserName
            );

            // [ATTT SEC-PWD-08] Token dùng-một-lần: vô hiệu ngay sau khi dùng.
            if (userId > 0) _userCache.RemoveEmailRegister(model.Token);
            switch (userId)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case 0:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                default:
                    AppProcessor.Notifider.ForceLogout(model.UserName);
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ActiveMail()
        {
            ViewBag.NoiDungTieuDe = AppProcessor.Messagor.GetMessage("Message_ActiveEmail_Title");
            ViewBag.NoiDungHienThi = AppProcessor.Messagor.GetMessage("Message_ActiveEmail");
            return PartialView("ActiveMail", new ResetPasswordModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ActiveMail(ResetPasswordModel model, string returnUrl = "")
        {
            ModelState.Remove("NewPassword");
            ModelState.Remove("ConfirmPassword");
            if (!ModelState.IsValid) return PartialView("_ActiveMail", model);
            var currentUser = _userCache.GetByEmail(model.EmailConfirmPassword);
            if (currentUser == null)
            {
                ModelState.AddModelError("EmailConfirmPassword", "Email không tồn tại, vui lòng kiểm tra lại!");
                return PartialView("_ActiveMail", model);
            }
            // Gửi email
            var mailNewUser = new SysMailUserModel
            {
                FullName = currentUser.FullName,
                UserName = currentUser.UserName,
                Email = currentUser.Email,
                Password = currentUser.Password,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                Key = EString.RandomStringNumber(150)
            };

            var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                    HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateNewUser"]),
                    mailNewUser);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
                {
                    new MailModel
                    {
                        From = null,
                        DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                        Subject =
                            $"[{AppProcessor.Messagor.GetMessage("App_Title")}] Thông tin tài khoản {currentUser.FullName}",
                        To = new List<string> { currentUser.Email },
                        IsBodyHtml = true,
                        Body = dataHtml,
                        DicImgs = new Dictionary<string, byte[]>
                        {
                            {
                                "LogoApp",
                                System.IO.File.ReadAllBytes(
                                    $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                            }
                        }
                    }
                });
            _userCache.SaveEmailRegister(model.EmailConfirmPassword, mailNewUser.Key);
            var response = CreateMessage($"Kích hoạt Email [{model.EmailConfirmPassword}], Vui lòng kiểm tra lại mail", EnumProcessType.NonFormat, EnumMsgIcon.Success);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// [ATTT SEC-AUTH-08] Xác định tài khoản được phép đặt lại mật khẩu.
        /// Ưu tiên token dùng-một-lần; nếu không có thì chỉ chấp nhận chính chủ đang đăng nhập.
        /// Trả về null nếu yêu cầu không hợp lệ.
        /// </summary>
        [NonAction]
        private string ResolveResetTarget(ResetPasswordModel model)
        {
            // (1) Có token -> danh tính suy ra từ token, không tin form.
            if (!string.IsNullOrEmpty(model.Token))
            {
                var email = _userCache.GetEmailRegister(model.Token);
                if (email == null) return null;

                var tokenUser = _userCache.GetByEmail(email);
                if (tokenUser == null || !tokenUser.IsActive) return null;

                _userCache.RemoveEmailRegister(model.Token); // vô hiệu token sau khi dùng
                return tokenUser.UserName;
            }

            // (2) Không token -> bắt buộc đã đăng nhập và chỉ được đổi của chính mình.
            if (!(User?.Identity?.IsAuthenticated ?? false)) return null;

            var self = _userCache.GetByUserName(User.UserName);
            if (self == null || !self.IsActive) return null;

            return self.UserName;
        }

        private bool PasswordInBlacklist(string password)
        {
            // đọc file blacklist
            string filePath = @"/Configs/BlacklistPassword/Blacklist.txt";
            string fullPath = HostingEnvironment.MapPath(filePath);
            var blacklist = new List<string>(System.IO.File.ReadAllLines(fullPath));
            return blacklist.Contains(password);
        }
    }

    /*
    //[AllowAnonymous]
    public class AccountController : AppController
    {
        private const string SESSION_VARIABLE_NAME = "SessionNumber";
        private readonly SysUserCache _userCache;
        private readonly SysConfigCache _configsCache;
        private readonly SysRoleCache _roleCache;
        private readonly SysUserBiz _userBiz;
        private readonly string _avatarFolderPath = ConfigurationManager.AppSettings["AppAvatarFolder_Path"];
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");
        public AccountController()
        {
            _userBiz = new SysUserBiz();
            _userCache = new SysUserCache();
            _roleCache = new SysRoleCache();
            _configsCache = new SysConfigCache();
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl = "")
        {
            if (User?.Identity?.IsAuthenticated ?? false)
                return RedirectToAction("Index", "Home", new { area = "BackEnd" });


            if (Session[SESSION_VARIABLE_NAME] == null) Session[SESSION_VARIABLE_NAME] = 0;

            Session.Clear();
            Session.Abandon();
            var ssidManager = new SessionIDManager();
            ssidManager.RemoveSessionID(System.Web.HttpContext.Current);
            var newId = ssidManager.CreateSessionID(System.Web.HttpContext.Current);
            bool isRedirected;
            bool isAdded;
            ssidManager.SaveSessionID(System.Web.HttpContext.Current, newId, out isRedirected, out isAdded);
            ViewBag.ReturnUrl = returnUrl;
            FormsAuthentication.SignOut();
            if (Request.IsAjaxRequest()) Response.StatusCode = 401;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl = "")
        {
            var clientIp = Request.UserHostAddress ?? "";
            // [ATTT SEC-10] Chống Brute-Force: Kiểm tra IP / Tài khoản có bị khóa tạm thời 15 phút không
            if (LoginAttemptManager.IsLocked(clientIp, model?.UserName))
            {
                SendResponseNotify("MsgLoginFail", "Địa chỉ IP hoặc tài khoản đã bị khóa tạm thời 15 phút do nhập sai quá 5 lần liên tiếp.", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return PartialView("_LoginBody", model);
            }
            if (model.NeedCaptcha)
                if (!this.IsCaptchaValid("Captcha không chính xác"))
                    return PartialView("_LoginBody", model);

            var iRequestCount = 0;
            if (Session[SESSION_VARIABLE_NAME] == null) // should not happen!
            {
                Session[SESSION_VARIABLE_NAME] = 0;
            }
            else
            {
                var n = (int)Session[SESSION_VARIABLE_NAME];
                n++;
                Session[SESSION_VARIABLE_NAME] = n;
                iRequestCount = n;
            }

            if (iRequestCount >= 3) model.NeedCaptcha = true;

            if ((!ModelState.IsValidField("UserName") && !ModelState.IsValidField("Email")) ||
                !ModelState.IsValidField("Password")) return PartialView("_LoginBody", model);

            model.SenderIP = Request.UserHostAddress;
            model.SenderHeader = string.Join(",", Request.Headers);
            var md5UserName = EString.StringToMd5(model.UserName);
            var checkOTPAuth = ConfigurationManager.AppSettings["AppCheckOTPAuth"] == "true";
            if (!checkOTPAuth)
            {
                //var isAuthen = Membership.ValidateUser(model.UserName, model.Password);
                var userApi = new SysUserCache();
                var reusult = userApi.Login(model.UserName, model.Password);
                //if (!isAuthen)
                if (reusult == null)
                {
                    var msgAuthIncorrect = AppProcessor.Messagor.GetMessage("Authorize_LoginIncorrect");
                    SendResponseNotify("MsgLoginFail", msgAuthIncorrect, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    _userCache.SaveLogin(model.UserName, false, model.SenderIP, model.SenderHeader);
                    LoginAttemptManager.RecordFailedAttempt(clientIp, model.UserName);
                    model.NeedCaptcha = iRequestCount >= 3;

                    return PartialView("_LoginBody", model);
                }

                var Model = _userCache.GetByUserName(model.UserName);

                if (!Model.IsCheckOTP)
                {
                    Membership.ValidateUser(model.UserName, model.Password);
                    returnUrl = Url.Action("Index", "Home", new { area = "BackEnd" });
                    return Json(new
                    {
                        status = true,
                        returnUrl,
                        message = CreateMessage("Đăng nhập thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success, EnumMsgPlacement.TopCenter)
                    }, JsonRequestBehavior.AllowGet);
                }

                _userCache.SaveLogin(model.UserName, true, model.SenderIP, model.SenderHeader);
                LoginAttemptManager.ResetAttempts(clientIp, model.UserName);
                Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] = model.Password;

                var sKey = EString.RandomStringNumber(20);
                var user = _userCache.GetByUserName(model.UserName);

                _userCache.SaveUsernameRegister(model.UserName, sKey);

                if (user.IsFirstLogin)
                {
                    returnUrl = Url.Action("VerifyAuth", "Account", new { area = "", key = sKey });
                }
                else
                {
                    returnUrl = Url.Action("OTP", "Account", new { area = "", key = sKey });
                }

                if (!Url.IsLocalUrl(returnUrl))
                    returnUrl = Url.Action("OTP", "Account", new { area = "", returnUrl = returnUrl, key = sKey });
                return Json(new { status = true, returnUrl, }, JsonRequestBehavior.AllowGet);
            }

            var userModel = _userCache.Login(model.UserName, model.Password);
            var isValid = userModel != null;
            if (!isValid)
            {
                var msgAuthIncorrect = AppProcessor.Messagor.GetMessage("Authorize_LoginIncorrect");
                SendResponseNotify("MsgLoginFail", msgAuthIncorrect, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                _userCache.SaveLogin(model.UserName, false, model.SenderIP, model.SenderHeader);
                    LoginAttemptManager.RecordFailedAttempt(clientIp, model.UserName);
                model.NeedCaptcha = iRequestCount >= 3;

                return PartialView("_LoginBody", model);
            }

            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] = model.Password;

            returnUrl = Url.Action("OTP", "Account", new { area = "", returnUrl = returnUrl, userName = model.UserName });
            return Json(new { status = true, returnUrl, }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult VerifyAuth(string key, string returnUrl = "")
        {
            var Username = _userCache.GetUsernameRegister(key);

            if (Username == null || key == "") return RedirectToAction("Login", "Account", new { area = "" });
            _userCache.SaveUsernameRegister(Username, "");
            //var userModel = _userCache.GetByEmail(email);
            var userModel = _userCache.GetByUserName(Username);
            if (string.IsNullOrEmpty(userModel.UserName) || userModel == null) return RedirectToAction("Login", new { returnUrl = returnUrl });
            var user = _userCache.GetByUserName(userModel.UserName);

            ConfirmOTPModel model = new ConfirmOTPModel();
            model.UserName = userModel.UserName;
            return View("VerifyAuth", model);

        }


        [HttpPost]
        [AllowAnonymous]
        public ActionResult VerifyAuth(ConfirmOTPModel model)
        {
            var returnUrl = "";
            var token = model.UserOTP;
            if (model.UserOTP == null)
            {
                return PartialView("_VerifyAuthBody", model);
            }
            var user = _userCache.GetByUserName(model.UserName);
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            bool isValid = tfa.ValidateTwoFactorPIN(user.KeyQRcode, token);
            if (isValid)
            {
                Session["id"] = Convert.ToString(model.UserName);
                var md5UserName = EString.StringToMd5(model.UserName);
                var password = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] as string;
                Membership.ValidateUser(model.UserName, password);
                ////Lưu lần đầu đăng nhập
                //_userCache.SaveFirstLogin(model.UserName.ToString());

                returnUrl = Url.Action("Index", "Home", new { area = "BackEnd" });
                return Json(new
                {
                    status = true,
                    returnUrl,
                    message = CreateMessage("Đăng nhập thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success, EnumMsgPlacement.TopCenter)
                }, JsonRequestBehavior.AllowGet);

            }

            SendResponseNotify("MsgLoginFail", "Mã xác thực không đúng", EnumProcessType.NonFormat, EnumMsgIcon.Error);
            return PartialView("_VerifyAuthBody", model);
        }

        //Gửi mã xác thực qua email
        #region OTP

        [HttpGet]
        [AllowAnonymous]
        public ActionResult OTP(string id, string key, string returnUrl = "")
        {
            var userModelTemp = _userCache.GetByUserName(id);
            var Username = _userCache.GetUsernameRegister(key);
            var user = _userCache.GetByUserName(Username);

            var userModel = userModelTemp != null ? userModelTemp : user;

            var check = id != null ? id : key;

            if (string.IsNullOrEmpty(check) || userModel == null) return RedirectToAction("Login", new { returnUrl = returnUrl });

            var md5UserName = EString.StringToMd5(userModel.UserName);
            var userOTP = GenerateOTP(6);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP"] = userOTP;
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP-{userOTP}-Expire"] = DateTime.Now.AddSeconds(240);

            #region Send OTP via Email to User

            var mailOTPUser = new SysOTPUserModel
            {
                FullName = userModel.FullName,
                UserName = userModel.UserName,
                Email = userModel.Email,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                UserOTP = userOTP
            };

            var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateOTPUser"]),
                mailOTPUser);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
            {
                new MailModel
                {
                    From = null,
                    DisplayNameFrom = null,
                    Subject =
                        $"[{AppProcessor.Messagor.GetMessage("App_Title")}] OTP tài khoản {userModel.FullName}",
                    To = new List<string> { userModel.Email },
                    IsBodyHtml = true,
                    Body = dataHtml,
                    DicImgs = new Dictionary<string, byte[]>
                    {
                        {
                            "LogoApp",
                            System.IO.File.ReadAllBytes(
                                $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                        }
                    }
                }
            });

            #endregion

            var otpModel = new ConfirmOTPModel
            {
                UserName = userModel.UserName,
                Email = userModel.Email
            };
            ViewBag.ReturnUrl = returnUrl;
            return View(otpModel);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult ConfirmOTP(ConfirmOTPModel model, string returnUrl = "")
        {
            var md5UserName = EString.StringToMd5(model.UserName);
            var password = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] as string;
            var userOTP = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP"] as string;
            var expireOTP = (DateTime?)Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP-{userOTP}-Expire"];

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(userOTP) || expireOTP == null)
            {
                var msgTimeoutOTP = AppProcessor.Messagor.GetMessage("Authorize_TimeoutOTP");
                SendResponseNotify("MsgLoginFail", msgTimeoutOTP, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                model.ReturnUrl = Url.Action("Login", "Account", new { returnUrl = returnUrl });
                model.RedirectToLogin = true;
                return PartialView("_ConfirmOTP", model);
            }

            if (string.IsNullOrEmpty(userOTP) || model.UserOTP != userOTP)
            {
                var msgAuthIncorrect = AppProcessor.Messagor.GetMessage("Authorize_IncorrectOTP");
                SendResponseNotify("MsgLoginFail", msgAuthIncorrect, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                _userCache.SaveLogin(model.UserName, false, Request.UserHostAddress, string.Join(",", Request.Headers));
                model.UserOTP = string.Empty;

                return PartialView("_ConfirmOTP", model);
            }

            if ((expireOTP - DateTime.Now).Value.TotalSeconds <= 0)
            {
                var msgTimeoutOTP = AppProcessor.Messagor.GetMessage("Authorize_TimeoutOTP");
                SendResponseNotify("MsgLoginFail", msgTimeoutOTP, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                model.ReturnUrl = Url.Action("Login", "Account", new { returnUrl = returnUrl });
                model.RedirectToLogin = true;
                return PartialView("_ConfirmOTP", model);
            }

            Membership.ValidateUser(model.UserName, password);

            _userCache.SaveLogin(model.UserName, true, Request.UserHostAddress, string.Join(",", Request.Headers));
            if (!Url.IsLocalUrl(returnUrl))
                returnUrl = Url.Action("Index", "Home", new { area = "BackEnd" });

            return Json(new
            {
                status = true,
                returnUrl,
                message = CreateMessage("Đăng nhập thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success,
                    EnumMsgPlacement.TopCenter)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [AllowAnonymous]
        [AjaxOnly]
        public ActionResult ReSendOTP(string id, string returnUrl = "")
        {
            var userModel = _userCache.GetByUserName(id);
            if (string.IsNullOrEmpty(id) || userModel == null) return RedirectToAction("Login", new { returnUrl = returnUrl });

            var md5UserName = EString.StringToMd5(id);
            var password = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{id}"] as string;
            if (string.IsNullOrEmpty(password)) return RedirectToAction("Login", new { returnUrl = returnUrl });

            var userOTP = GenerateOTP(6);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP"] = userOTP;
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-OTP-{userOTP}-Expire"] = DateTime.Now.AddSeconds(240);
            #region Send OTP via Email to User

            var mailOTPUser = new SysOTPUserModel
            {
                FullName = userModel.FullName,
                UserName = userModel.UserName,
                Email = userModel.Email,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                UserOTP = userOTP
            };

            var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateOTPUser"]),
                mailOTPUser);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
            {
                new MailModel
                {
                    From = null,
                    DisplayNameFrom = null,
                    Subject =
                        $"[{AppProcessor.Messagor.GetMessage("App_Title")}] OTP tài khoản {userModel.FullName}",
                    To = new List<string> { userModel.Email },
                    IsBodyHtml = true,
                    Body = dataHtml,
                    DicImgs = new Dictionary<string, byte[]>
                    {
                        {
                            "LogoVNPT",
                            System.IO.File.ReadAllBytes(
                                $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_VNPT_Path"])}")
                        },
                        {
                            "LogoApp",
                            System.IO.File.ReadAllBytes(
                                $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                        }
                    }
                }
            });

            #endregion

            return Json(new
            {
                status = true,
                message = CreateMessage($"Hệ thống đã gửi lại mã xác thực OTP tới email: {userModel.Email}", EnumProcessType.NonFormat, EnumMsgIcon.Success,
                    EnumMsgPlacement.TopCenter)
            }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Profile

        [AjaxOnly]
        [HttpGet]
        [AllowAnyPermission]
        public ActionResult ChangeProfile(string userName)
        {
            var currentUser = _userCache.GetByUserName(userName);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            currentUser.RoleIDs = string.Join(",", _userCache.GetRoles(currentUser.UserId).Select(g => g.RoleId));
            currentUser.ListRoles = _roleCache.GetAll();
            string fileName = "qrcode.png?r=" + currentUser.KeyQRcode;
            if (string.IsNullOrEmpty(currentUser.KeyQRcode))
            {
                currentUser.KeyQRcode = EString.RandomStringNumber(16);
                TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
                var host = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                var setupInfo = tfa.GenerateSetupCode(host + " Auth", currentUser.UserName, currentUser.KeyQRcode, false, 2);
                ViewBag.BarcodeImageUrl = setupInfo.QrCodeSetupImageUrl;
                ViewBag.SetupCode = setupInfo.ManualEntryKey;
            }
            else
            {
                ViewBag.BarcodeImageUrl = $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{fileName}";
            }
            var md5UserName = EString.StringToMd5(userName);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] = null;

            currentUser.AvatarPath = string.IsNullOrEmpty(currentUser.Avatar)
            ? null
            : $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{currentUser.Avatar}";
            return PartialView("_Profile", currentUser);
        }

        [HttpGet]
        [AllowAnonymous]
        [AjaxOnly]
        public ActionResult GeneratorQRCode(string id, string returnUrl = "")
        {
            var currentUser = _userCache.GetByUserName(id);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            currentUser.RoleIDs = string.Join(",", _userCache.GetRoles(currentUser.UserId).Select(g => g.RoleId));
            currentUser.ListRoles = _roleCache.GetAll();
            currentUser.KeyQRcode = EString.RandomStringNumber(16);

            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            var host = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
            var setupInfo = tfa.GenerateSetupCode(host + " Auth", currentUser.UserName, currentUser.KeyQRcode, false, 2);

            ViewBag.BarcodeImageUrl = setupInfo.QrCodeSetupImageUrl;
            ViewBag.SetupCode = setupInfo.ManualEntryKey;
            currentUser.AvatarPath = string.IsNullOrEmpty(currentUser.Avatar)
                ? null
                : $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{currentUser.Avatar}";
            //return PartialView("_Profile", currentUser);
            Guid fileGuid = Guid.NewGuid();
            string GuidString = Convert.ToBase64String(fileGuid.ToByteArray());
            GuidString = GuidString.Replace("=", "");
            GuidString = GuidString.Replace("+", "");
            var base64 = ViewBag.BarcodeImageUrl.Replace("data:image/png;base64,", "");
            string fileName = "qrcode.png";
            string fileImage = "qrcode.png?r=" + currentUser.KeyQRcode;
            byte[] imageBytes = Convert.FromBase64String(base64);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            System.Drawing.Image image = System.Drawing.Image.FromStream(ms, true);
            image.Save(Server.MapPath($"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{fileName}"), System.Drawing.Imaging.ImageFormat.Png);

            _userCache.Save(new SysUserModel
            {
                UserId = currentUser.UserId,
                FullName = currentUser.FullName,
                UserName = currentUser.UserName,
                Email = currentUser.Email,
                Password = null,
                Salt = null,
                Avatar = currentUser.AvatarFileBase == null ? null : $"Avatar{Path.GetExtension(currentUser.AvatarFileBase?.FileName)}",//string.IsNullOrEmpty(model.Avatar) ? model.AvatarFileBase?.FileName : model.Avatar,
                RoleIDs = currentUser.RoleIDs,
                IsActive = true,
                IsFirstLogin = currentUser.IsFirstLogin,
                IsCheckOTP = currentUser.IsCheckOTP,
                KeyQRcode = currentUser.KeyQRcode,
                Reason = "Thay đổi thông tin cá nhân" + "_" + currentUser.KeyQRcode
            }, User.UserName);
            var md5UserName = EString.StringToMd5(id);
            Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] = currentUser.KeyQRcode;
            return Json(new
            {
                status = true,
                data = $"{_avatarFolderPath}/{currentUser.UserId.ToString()}/{fileImage}",
                message = CreateMessage($"Tạo mã QR thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success,
                    EnumMsgPlacement.TopCenter)
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        [AllowAnyPermission]
        public ActionResult ChangeProfile(SysUserModel model)
        {
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");
            ModelState.Remove("Reason");
            if (ModelState.IsValid)
            {
                string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
                Regex regex = new Regex(strRegex);
                if (!regex.IsMatch(model.Email))
                {
                    ModelState.AddModelError("Email", "Email không hợp lệ");
                    model.AvatarPath = string.IsNullOrEmpty(model.Avatar)
                        ? null
                        : $"{_avatarFolderPath}/{model.UserId.ToString()}/{model.Avatar}";
                    return PartialView("_ProfileView", model);
                }
                int? userId;
                model.RoleIDs = string.IsNullOrEmpty(model.RoleIDs) ? null : model.RoleIDs.Trim(',');
                var md5UserName = EString.StringToMd5(model.UserName);
                string keyQR = Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] as string;
                if (!string.IsNullOrEmpty(model.Password))
                    userId = _userCache.Save(new SysUserModel
                    {
                        UserId = model.UserId,
                        FullName = model.FullName,
                        UserName = model.UserName,
                        Email = model.Email,
                        RoleIDs = model.RoleIDs,
                        IsActive = true,
                        IsFirstLogin = model.IsFirstLogin,
                        IsCheckOTP = model.IsCheckOTP,
                        KeyQRcode = keyQR == null ? model.KeyQRcode : keyQR,
                        Reason = "Thay đổi thông tin cá nhân"
                    }, User.UserName);
                else
                    userId = _userCache.Save(new SysUserModel
                    {
                        UserId = model.UserId,
                        FullName = model.FullName,
                        UserName = model.UserName,
                        Email = model.Email,
                        Password = null,
                        Salt = null,
                        Avatar = model.AvatarFileBase == null ? null : $"Avatar{Path.GetExtension(model.AvatarFileBase?.FileName)}",//string.IsNullOrEmpty(model.Avatar) ? model.AvatarFileBase?.FileName : model.Avatar,
                        RoleIDs = model.RoleIDs,
                        IsActive = true,
                        IsFirstLogin = model.IsFirstLogin,
                        IsCheckOTP = model.IsCheckOTP,
                        KeyQRcode = keyQR == null ? model.KeyQRcode : keyQR,
                        Reason = "Thay đổi thông tin cá nhân"
                    }, User.UserName);
                if (userId == -9)
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"{_userTitle} <b>[{model.UserName}]</b>", EnumProcessType.DataExisted,
                            EnumMsgIcon.Error)
                    });
                if (model.AvatarFileBase != null)
                {
                    SaveAvatar(model.AvatarFileBase, _avatarFolderPath, userId);
                }

                Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-QRcode"] = null;

                var response = CreateMessage($"{_userTitle} [{model.FullName}]", EnumProcessType.Edit,
                    userId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }
            model.ListRoles = _roleCache.GetAll();
            model.AvatarPath = string.IsNullOrEmpty(model.Avatar)
                ? null
                : $"{_avatarFolderPath}/{model.UserId.ToString()}/{model.Avatar}";
            return PartialView("_ProfileView", model);
        }

        #endregion

        #region Extend Functions

        private void SaveAvatar(HttpPostedFileBase avatarFileBase, string virtualAvatarFolderPath, int? employeeId)
        {
            if (avatarFileBase == null || employeeId <= 0 || string.IsNullOrEmpty(virtualAvatarFolderPath)) return;
            var absoluteAvatarFolderPath = HostingEnvironment.MapPath(virtualAvatarFolderPath);
            if (string.IsNullOrEmpty(absoluteAvatarFolderPath)) return;

            absoluteAvatarFolderPath = Path.Combine(absoluteAvatarFolderPath, employeeId.ToString());

            if (!Directory.Exists(absoluteAvatarFolderPath)) Directory.CreateDirectory(absoluteAvatarFolderPath);

            avatarFileBase.SaveAs(Path.Combine(absoluteAvatarFolderPath, $"avatar{Path.GetExtension(avatarFileBase.FileName)}"));
        }

        #endregion

        [HttpGet]
        [AllowAnyPermission]
        public ActionResult ChangePassword(string userName)
        {
            var currentUser = _userCache.GetByUserName(userName);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            return PartialView("_ChangePassword", new ChangePasswordModel
            {
                UserName = currentUser.UserName
            });
        }

        [HttpPost]
        [AllowAnyPermission]
        public ActionResult ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid) return PartialView("_PasswordModel", model);

            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_PasswordModel", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var idUser = _userCache.ResetPassword(
                model.UserName,
                passwordHash,
                salt,
                "Đổi mật khẩu",
                User.UserName
            );
            switch (idUser)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case 0:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                default:
                    AppProcessor.Notifider.ForceLogout(model.UserName);
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AllowAnyPermission]
        public ActionResult ResetPassword(string userName, string token)
        {
            var currentUser = _userCache.GetByUserName(userName);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"Tài khoản {userName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);

            if (!currentUser.IsActive)
                return Json(new
                {
                    status = true,
                    message = CreateMessage(
                        $"Tài khoản <b>[{currentUser.FullName} - {currentUser.UserName}]</b> đã ngưng hoạt động.",
                        EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });

            var resetPasswordModel = new ResetPasswordModel { UserName = currentUser.UserName };

            bool isCorrect;
            var decryptToken = EStringCipher.Decrypt(token, currentUser.Password, out isCorrect);
            if (isCorrect && !string.IsNullOrEmpty(decryptToken))
            {
                var arrTokens = decryptToken.Split('-');
                var dataTicks = long.Parse(arrTokens.Length > 0 ? arrTokens[1] : "0");
                var timeExpier = new DateTime(dataTicks);
                if (timeExpier >= DateTime.Now) return PartialView("ResetPassword", resetPasswordModel);
                resetPasswordModel.ErrMessage = AppProcessor.Messagor.GetMessage("ResetPassword_Token_Expired_Message");
                resetPasswordModel.IsPermit = false;
                return PartialView("ResetPassword", resetPasswordModel);
            }

            resetPasswordModel.ErrMessage = AppProcessor.Messagor.GetMessage("ResetPassword_Token_Incorrect_Message");
            resetPasswordModel.IsPermit = false;

            return PartialView("ResetPassword", resetPasswordModel);
        }

        [HttpPost]
        [AllowAnyPermission]
        public ActionResult ResetPassword(ResetPasswordModel model)
        {
            if (!ModelState.IsValid) return PartialView("_ResetPassword", model);

            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_ResetPassword", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var idUser = _userCache.ResetPassword(
                model.UserName,
                passwordHash,
                salt,
                "Đặt lại mật khẩu",
                model.UserName
            );
            switch (idUser)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case 0:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                default:
                    AppProcessor.Notifider.ForceLogout(model.UserName);
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Logout()
        {
            var typeMembershipProvider = ConfigurationManager.AppSettings["AppMembershipType"];
            var typeMembershipProviderNotRedirect = ConfigurationManager.AppSettings["MembershipProviderNotRedirect"];

            var isSuccess = Membership.DeleteUser(User.Identity.Name, true);
            if (!isSuccess) return RedirectToAction("Index", "Home");
            if (!string.IsNullOrEmpty(typeMembershipProviderNotRedirect) &&
                typeMembershipProviderNotRedirect.Split(',').Contains(typeMembershipProvider))
                return RedirectToAction("Login", "Account");
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            //return PartialView("_ForgotPassword", new LoginModel());
            ViewBag.NoiDungTieuDe = AppProcessor.Messagor.GetMessage("Message_ForgotPassword");
            ViewBag.NoiDungHienThi = AppProcessor.Messagor.GetMessage("Message_Confirm_ForgotPassword");
            return PartialView("ActiveMail", new ResetPasswordModel());
        }

        //[HttpPost]
        //[AllowAnonymous]
        //public ActionResult ForgotPassword(LoginModel model)
        //{
        //    if (string.IsNullOrEmpty(model.Email))
        //        return Json(new
        //        {
        //            status = false,
        //            message = CreateMessage("Bạn chưa nhập Email.", EnumProcessType.NonFormat, EnumMsgIcon.Error)
        //        }, JsonRequestBehavior.AllowGet);
        //    if (!EString.IsValidEmail(model.Email))
        //        return Json(new
        //        {
        //            status = false,
        //            message = CreateMessage("Email không đúng định dạng.", EnumProcessType.NonFormat, EnumMsgIcon.Error)
        //        }, JsonRequestBehavior.AllowGet);
        //    var userModel = _userCache.GetByEmail(model.Email);
        //    if (userModel == null)
        //        return Json(new
        //        {
        //            status = false,
        //            message = CreateMessage("Thông tin tài khoản không tồn tại", EnumProcessType.NonFormat,
        //                EnumMsgIcon.Error)
        //        }, JsonRequestBehavior.AllowGet);
        //    userModel.Password = EString.GenerateStrongPassword(8);
        //    userModel.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
        //    var baseToken = $"{userModel.Password}-{DateTime.Now.AddHours(24).Ticks}";
        //    var passPharse = userModel.Password;
        //    var tokenResetPassword = EStringCipher.Encrypt(baseToken, passPharse);
        //    userModel.DetailUrl = Url.Action("ResetPassword", "Account",
        //        new { area = "", userName = userModel.UserName, token = tokenResetPassword });
        //    var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
        //        HostingEnvironment.MapPath(
        //            @"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateResetPassword.cshtml"), userModel);
        //    AppProcessor.Mailer.PushEmail(new List<MailModel>
        //    {
        //        new MailModel
        //        {
        //            Subject =
        //                $"[{AppProcessor.Messagor.GetMessage("App_Title")}] {AppProcessor.Messagor.GetMessage("MailSubject_ResetPassword_Message")}",
        //            To = new List<string> { model.Email },
        //            Body = mailBodyHtml,
        //            IsBodyHtml = true,
        //            DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
        //            DicImgs = new Dictionary<string, byte[]>
        //            {
        //                {
        //                    "LogoVNPT",
        //                    System.IO.File.ReadAllBytes(
        //                        $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_VNPT_Path"])}")
        //                },
        //                {
        //                    "LogoApp",
        //                    System.IO.File.ReadAllBytes(
        //                        $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
        //                    //new WebClient().DownloadData(ConfigurationManager.AppSettings["Logo_App_Path"])
        //                }
        //            }
        //        }
        //    });
        //    return Json(new
        //    {
        //        status = true,
        //        message = CreateMessage($"Đã gửi yêu cầu đặt lại mật khẩu đến địa chỉ Email: <b>[{model.Email}]</b> ",
        //            EnumProcessType.NonFormat, EnumMsgIcon.Success)
        //    }, JsonRequestBehavior.AllowGet);
        //}

        #region Extend Functions

        public string GenerateOTP(int otpDigit = 6)
        {
            string nums = "0123456789";
            int len = nums.Length;
            string otp = string.Empty;

            for (int i = 0; i < otpDigit; i++)
            {
                string finalDigit;
                do
                {
                    var getIndex = new Random().Next(0, len);
                    finalDigit = nums.ToCharArray()[getIndex].ToString();
                } while (otp.IndexOf(finalDigit, StringComparison.Ordinal) != -1);
                otp += finalDigit;
            }
            return otp;
        }

        #endregion

        // Set Password cho người dùng vừa tạo
        [HttpGet]
        [AllowAnonymous]
        public ActionResult SetPassword(string id)
        {
            // Kiểm tra đối chiếu xem cache còn giữ email của người đăng ký không
            var validEmail = _userCache.GetEmailRegister(id);
            // Nếu quá hạn = null => chọn reset mật khẩu
            if (validEmail == null)
            {
                ViewBag.NoiDungTieuDe = AppProcessor.Messagor.GetMessage("Message_ActiveEmail_Title");
                ViewBag.NoiDungHienThi = AppProcessor.Messagor.GetMessage("Message_ActiveEmail");
                return PartialView("ActiveMail");
            }
            // Nếu đối chiếu giống nhau kết quả sẽ trả về email cần set mật khẩu
            // Sử dụng email trả về để lấy dữ liệu
            var currentUser = _userCache.GetByEmail(validEmail);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"Tài khoản {currentUser.UserName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            var setPasswordModel = new ResetPasswordModel { UserName = currentUser.UserName };

            //bool isCorrect;
            //var decryptToken = EStringCipher.Decrypt(token, currentUser.Password, out isCorrect);
            //if (isCorrect && !string.IsNullOrEmpty(decryptToken))
            //{
            //    var arrTokens = decryptToken.Split('-');
            //    var dataTicks = long.Parse(arrTokens.Length > 0 ? arrTokens[1] : "0");
            //    var timeExpier = new DateTime(dataTicks);
            //    if (timeExpier >= DateTime.Now) return PartialView("ResetPassword", resetPasswordModel);
            //    resetPasswordModel.ErrMessage = AppProcessor.Messagor.GetMessage("ResetPassword_Token_Expired_Message");
            //    resetPasswordModel.IsPermit = false;
            //    return PartialView("ResetPassword", resetPasswordModel);
            //}

            return PartialView("SetPassword", setPasswordModel);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult SetPassword(ResetPasswordModel model, string returnUrl = "")
        {
            ModelState.Remove("EmailConfirmPassword");
            if (!ModelState.IsValid) return PartialView("_SetPassword", model);

            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_SetPassword", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var userId = _userCache.ResetPassword(
                model.UserName,
                passwordHash,
                salt,
                "Thiết lập mật khẩu mới",
                model.UserName
            );
            switch (userId)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                case 0:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                default:
                    AppProcessor.Notifider.ForceLogout(model.UserName);
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ActiveMail()
        {
            ViewBag.NoiDungTieuDe = AppProcessor.Messagor.GetMessage("Message_ActiveEmail_Title");
            ViewBag.NoiDungHienThi = AppProcessor.Messagor.GetMessage("Message_ActiveEmail");
            return PartialView("ActiveMail", new ResetPasswordModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult ActiveMail(ResetPasswordModel model, string returnUrl = "")
        {
            ModelState.Remove("NewPassword");
            ModelState.Remove("ConfirmPassword");
            if (!ModelState.IsValid) return PartialView("_ActiveMail", model);
            var currentUser = _userCache.GetByEmail(model.EmailConfirmPassword);
            if (currentUser == null)
            {
                ModelState.AddModelError("EmailConfirmPassword", "Email không tồn tại, vui lòng kiểm tra lại!");
                return PartialView("_ActiveMail", model);
            }
            // Gửi email
            var mailNewUser = new SysMailUserModel
            {
                FullName = currentUser.FullName,
                UserName = currentUser.UserName,
                Email = currentUser.Email,
                Password = currentUser.Password,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                Key = EString.RandomStringNumber(150)
            };

            var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                    HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateNewUser"]),
                    mailNewUser);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
                {
                    new MailModel
                    {
                        From = null,
                        DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                        Subject =
                            $"[{AppProcessor.Messagor.GetMessage("App_Title")}] Thông tin tài khoản {currentUser.FullName}",
                        To = new List<string> { currentUser.Email },
                        IsBodyHtml = true,
                        Body = dataHtml,
                        DicImgs = new Dictionary<string, byte[]>
                        {
                            {
                                "LogoApp",
                                System.IO.File.ReadAllBytes(
                                    $"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                            }
                        }
                    }
                });
            _userCache.SaveEmailRegister(model.EmailConfirmPassword, mailNewUser.Key);
            var response = CreateMessage($"Kích hoạt Email [{model.EmailConfirmPassword}], Vui lòng kiểm tra lại mail", EnumProcessType.NonFormat, EnumMsgIcon.Success);
            return Json(new { status = true, message = response });
        }
    }
    */




}