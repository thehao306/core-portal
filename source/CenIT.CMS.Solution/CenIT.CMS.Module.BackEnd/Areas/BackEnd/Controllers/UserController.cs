using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using Google.Authenticator;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class UserController : AppController
    {
        private readonly string _roleTitle = AppProcessor.Messagor.GetMessage("Role_Title");
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");
        private readonly string _avatarFolderPath = (ConfigurationManager.AppSettings["AppAvatarFolder_Path"] ?? "/Contents/imgs/avatars");
        private readonly SysConfigCache _configsCache;
        private readonly SysModuleCache _moduleCache;
        private readonly SysRoleCache _roleCache;
        private readonly SysUserCache _userCache;

        public UserController()
        {
            _userCache = new SysUserCache();
            _roleCache = new SysRoleCache();
            _configsCache = new SysConfigCache();
            _moduleCache = new SysModuleCache();
        }

        // GET: User
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        #region Extend Functions

        private void SaveAvatar(HttpPostedFileBase avatarFileBase, string virtualAvatarFolderPath, int? userId)
        {
            if (avatarFileBase == null || userId <= 0 || string.IsNullOrEmpty(virtualAvatarFolderPath)) return;
            var absoluteAvatarFolderPath = HostingEnvironment.MapPath(virtualAvatarFolderPath);
            if (string.IsNullOrEmpty(absoluteAvatarFolderPath)) return;

            absoluteAvatarFolderPath = Path.Combine(absoluteAvatarFolderPath, userId.ToString());

            if (!Directory.Exists(absoluteAvatarFolderPath)) Directory.CreateDirectory(absoluteAvatarFolderPath);

            avatarFileBase.SaveAs(Path.Combine(absoluteAvatarFolderPath, $"Avatar{Path.GetExtension(avatarFileBase.FileName)}"));
        }

        /// <summary>
        /// kiểm tra mật khẩu mới có nằm trong blacklist ko
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        private bool PasswordInBlacklist(string password)
        {
            // đọc file blacklist
            string filePath = @"/Configs/BlacklistPassword/Blacklist.txt";
            string fullPath = HostingEnvironment.MapPath(filePath);
            var blacklist = new List<string>(System.IO.File.ReadAllLines(fullPath));
            return blacklist.Contains(password);
        }

        #endregion

        #region Main Action

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get()
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var searchCondititions = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var lstUsers = _userCache.Get(out total, searchCondititions);
            lstUsers.ForEach(u =>
            {
                u.AvatarPath = string.IsNullOrEmpty(u.Avatar) ? null : $"{_avatarFolderPath}/{u.UserId.ToString()}/{u.Avatar}";
            });

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data = lstUsers },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new SysUserModel { ListRoles = _roleCache.GetAll() };
            return PartialView("_Add", model);
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(SysUserModel model)
        {
            string avatarPath = string.IsNullOrEmpty(model.Avatar) ? null : $"{_avatarFolderPath}/{model.UserId.GetValueOrDefault().ToString()}/{model.Avatar}";
            if (model.AvatarFileBase != null)
            {
                string uploadError; // [ATTT SEC-FILE-01] ly do cu the
                if (!IsSafeUpload(model.AvatarFileBase, model.UploadExtensions, out uploadError))
                {
                    ModelState.AddModelError("Avatar",
                        string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ" : uploadError);
                    model.ListRoles = _roleCache.GetAll();
                    model.AvatarPath = avatarPath;
                    return PartialView("_User", model);
                }
            }

            if (!ModelState.IsValid)
            {
                model.ListRoles = _roleCache.GetAll();
                model.AvatarPath = avatarPath;
                return PartialView("_User", model);
            }

            string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
            Regex regex = new Regex(strRegex);
            model.Email = model.Email.Replace(" ", "");
            if (!regex.IsMatch(model.Email))
            {
                model.ListRoles = _roleCache.GetAll();
                model.AvatarPath = avatarPath;
                ModelState.AddModelError("Email", "[Email] không hợp lệ");
                return PartialView("_User", model);
            }

            model.UserName = model.UserName.Replace(" ", "").ToLower();
            // ràng buộc username chỉ cho phép duy nhất dấu chấm đầu tiên
            string username = model.UserName;
            var firstDot = username.IndexOf(".");
            username = username.Replace(".", "");
            // kiểm tra chuỗi chuẩn hóa
            if (username != EString.ConvertToUnSign(username))
            {
                model.ListRoles = _roleCache.GetAll();
                model.AvatarPath = avatarPath;
                ModelState.AddModelError("UserName", "[Tài khoản] không hợp lệ");
                return PartialView("_User", model);
            }
            if (firstDot > 0)
            {
                username = username.Substring(0, firstDot) + "." + username.Substring(firstDot, username.Length - firstDot);
                model.UserName = username;
            }

            model.RoleIDs = string.IsNullOrEmpty(model.RoleIDs) ? null : model.RoleIDs.Trim(',');
            model.Password = EString.GenerateStrongPassword(8);

            var mailNewUser = new SysMailUserModel
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Password = model.Password,
                HostUrl = Request.Url?.Host,
                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                Key = EString.RandomStringNumber(150)
            };

            var salt = UPasswordHash.GenerateSalt(model.Password);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.Password, salt);

            var userId = _userCache.Save(new SysUserModel
            {
                UserId = 0,
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Password = passwordHash,
                Salt = salt,
                Avatar = model.AvatarFileBase == null ? null : $"Avatar{Path.GetExtension(model.AvatarFileBase?.FileName)}",//string.IsNullOrEmpty(model.Avatar) ? model.AvatarFileBase?.FileName : model.Avatar,
                RoleIDs = model.RoleIDs,
                IsActive = true,
                IsFirstLogin = false,
                IsCheckOTP = false, // mặc định không OTP
                KeyQRcode = model.KeyQRcode,
                Reason = "Thêm mới"
                //HostlUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "")
            }, User.UserName);

            if (userId == -9)
            {
                model.ListRoles = _roleCache.GetAll();
                model.AvatarPath = avatarPath;
                ModelState.AddModelError("UserName", "[Tài khoản] đã được sử dụng");
                return PartialView("_User", model);
            }
            else if (userId == -8)
            {
                model.ListRoles = _roleCache.GetAll();
                model.AvatarPath = avatarPath;
                ModelState.AddModelError("Email", "[Email] đã được sử dụng");
                return PartialView("_User", model);
            }
            else if (userId == 0) // lỗi ngoại lệ
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"Tạo tài khoản thất bại. Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            else if (userId > 0)
            {
                SaveAvatar(model.AvatarFileBase, _avatarFolderPath, userId);

                var dataHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                    HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateNewUser"]),
                    mailNewUser);

                AppProcessor.Mailer.PushEmail(new List<MailModel>
                {
                    new MailModel
                    {
                        From = null,
                        DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                        Subject = $"[{AppProcessor.Messagor.GetMessage("App_Title")}] Thông tin tài khoản {model.FullName}",
                        To = new List<string> { model.Email },
                        IsBodyHtml = true,
                        Body = dataHtml,
                        DicImgs = new Dictionary<string, byte[]>
                        {
                            {
                                "LogoApp",
                                System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                            }
                        }
                    }
                });
            }
            _userCache.SaveEmailRegister(model.Email, mailNewUser.Key);
            var response = CreateMessage($"{_userTitle} [{model.FullName}]", EnumProcessType.Add, userId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _userCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            model.RoleIDs = string.Join(",", _userCache.GetRoles(model.UserId).Select(g => g.RoleId));
            model.ListRoles = _roleCache.GetAll();
            model.AvatarPath = string.IsNullOrEmpty(model.Avatar)
                ? null
                : $"{_avatarFolderPath}/{model.UserId.ToString()}/{model.Avatar}";
            return PartialView("_Edit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(SysUserModel model)
        {
            string avatarPath = string.IsNullOrEmpty(model.Avatar) ? null : $"{_avatarFolderPath}/{model.UserId.GetValueOrDefault().ToString()}/{model.Avatar}";
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");

            if (model.AvatarFileBase != null)
            {
                string uploadError; // [ATTT SEC-FILE-01] ly do cu the
                if (!IsSafeUpload(model.AvatarFileBase, model.UploadExtensions, out uploadError))
                {
                    ModelState.AddModelError("Avatar",
                        string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ !" : uploadError);
                    model.ListRoles = _roleCache.GetAll();
                    model.AvatarPath = avatarPath;
                    return PartialView("_User", model);
                }
            }

            if (ModelState.IsValid)
            {
                string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
                Regex regex = new Regex(strRegex);
                if (!regex.IsMatch(model.Email))
                {
                    ModelState.AddModelError("Email", "Email không hợp lệ");
                    model.AvatarPath = avatarPath;
                    return PartialView("_User", model);
                }

                int? userId;
                model.RoleIDs = string.IsNullOrEmpty(model.RoleIDs) ? null : model.RoleIDs.Trim(',');
                // khó hiểu chỗ lưu / không lưu password này ghê, cần xem lại !!!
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
                        KeyQRcode = model.KeyQRcode,
                        Reason = model.Reason
                    }, User.UserName);
                else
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
                        KeyQRcode = model.KeyQRcode,
                        Reason = model.Reason,
                        Password = null,
                        Salt = null,
                        Avatar = model.AvatarFileBase == null ? null : $"Avatar{Path.GetExtension(model.AvatarFileBase?.FileName)}",//string.IsNullOrEmpty(model.Avatar) ? model.AvatarFileBase?.FileName : model.Avatar,
                    }, User.UserName);

                if (userId == -9)
                {
                    model.ListRoles = _roleCache.GetAll();
                    model.AvatarPath = avatarPath;
                    ModelState.AddModelError("Email", "[Email] không đúng định dạng");
                    return PartialView("_User", model);
                    //return Json(new {
                    //    status = false,
                    //    message = CreateMessage($"Tài khoản <b>[{model.UserName}]</b>", EnumProcessType.DataExisted, EnumMsgIcon.Error)
                    //});
                }
                else if (userId == -8)
                {
                    model.ListRoles = _roleCache.GetAll();
                    model.AvatarPath = avatarPath;
                    ModelState.AddModelError("Email", "[Email] đã được sử dụng");
                    return PartialView("_User", model);
                    //return Json(new {
                    //    status = false,
                    //    message = CreateMessage($"Email <b>[{model.Email}]</b>", EnumProcessType.DataExisted, EnumMsgIcon.Error)
                    //});
                }
                else if (userId == 0)
                {
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage($"Tạo tài khoản thất bại. Phát sinh lỗi hệ thống!", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    });
                }
                else if (userId > 0)
                {
                    if (model.AvatarFileBase != null)
                    {
                        SaveAvatar(model.AvatarFileBase, _avatarFolderPath, userId);
                    }
                }
                var response = CreateMessage($"{_userTitle} [{model.FullName}]", EnumProcessType.Edit, userId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }

            model.ListRoles = _roleCache.GetAll();
            model.AvatarPath = avatarPath;
            return PartialView("_User", model);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _userCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_userTitle} [{model.FullName}]</b>");
            return PartialView("_Delete", model);
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(SysUserModel model)
        {
            var deleted = _userCache.Delete(model, User.UserName);

            var response = CreateMessage($"{_userTitle} [{model.FullName}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult IsExistUser(string userName, int userId)
        {
            var model = _userCache.GetByUserName(userName);
            if (model == null)
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            if (userId < 1)
                return Json(new
                {
                    status = false
                });
            if (model.UserId != userId)
                return Json(new
                {
                    status = false
                });
            return Json(new
            {
                status = true
            });
        }

        [HttpGet]
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ChangePassword(int id = 0)
        {
            var currentUser = _userCache.GetById(id);
            if (currentUser == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tài khoản",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            return PartialView("_ChangePassword", new ChangePasswordModel
            {
                FullName = currentUser.FullName,
                UserName = currentUser.UserName,
                Email = currentUser.Email
            });
        }

        [HttpPost]
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ChangePassword(ChangePasswordModel model)
        {
            ModelState.Remove("CurrentPassword");
            if (!ModelState.IsValid) return PartialView("_Password", model);
            if (!Regex.IsMatch(model.NewPassword, @"^(?=(.*\d){2})(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z\d]).{8,}$"))
            {
                ModelState.AddModelError("NewPassword",
                    "Mật khẩu phải dài ít nhất 8 ký tự và bao gồm ký tự thường, ký tự hoa, chữ số và ký tự đặc biệt");
                return PartialView("_Password", model);
            }

            if (PasswordInBlacklist(model.NewPassword))
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu yếu");
                return PartialView("_Password", model);
            }

            var salt = UPasswordHash.GenerateSalt(model.NewPassword);
            var passwordHash = UPasswordHash.GenerateCryptoPassword(model.NewPassword, salt);

            var userId = _userCache.ResetPassword(
                model.UserName,
                passwordHash,
                salt,
                model.Reason,
                User.UserName
            );
            switch (userId)
            {
                case -1:
                    return Json(new
                    {
                        status = false,
                        message = CreateMessage("Tài khoản không tồn tại hoặc đã khoá", EnumProcessType.NonFormat, EnumMsgIcon.Error)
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
                        message = CreateMessage("Mật khẩu", EnumProcessType.Edit, EnumMsgIcon.Success)
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ResetPassword(int id = 0)
        {
            var model = _userCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            if (!model.IsActive)
                return Json(new
                {
                    status = true,
                    message = CreateMessage(
                        $"{_userTitle} <b>[{model.FullName} - {model.UserName}]</b> đã ngưng hoạt động.",
                        EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            model.Reason = "Reset password";
            ViewBag.ConfirmMessage =
                $"Bạn muốn đặt lại mật khẩu cho tài khoản <b>[{model.FullName} - {model.UserName}]</b>?";
            return PartialView("_ResetPassword", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ResetPassword(SysUserModel model)
        {
            var userModel = _userCache.GetById(model.UserId.GetValueOrDefault(0));
            if (userModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            if (!userModel.IsActive)
                return Json(new
                {
                    status = true,
                    message = CreateMessage(
                        $"{_userTitle} <b>[{model.FullName} - {model.UserName}]</b> đã ngưng hoạt động.",
                        EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });

            model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
            //var baseToken = $"{userModel.Password}-{DateTime.Now.AddHours(24).Ticks}";
            //var passPharse = userModel.Password;
            //var tokenResetPassword = EStringCipher.Encrypt(baseToken, passPharse);
            //model.DetailUrl = Url.Action("ResetPassword", "Account",
            //    new { area = "", userName = model.UserName, token = tokenResetPassword });
            //----- Key-------
            model.DetailUrl = EString.RandomStringNumber(150);

            var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                HostingEnvironment.MapPath(ConfigurationManager.AppSettings["EmailTemplates_TemplateResetPassword"]),
                model);

            AppProcessor.Mailer.PushEmail(new List<MailModel>
            {
                new MailModel
                {
                    Subject =
                        $"[{AppProcessor.Messagor.GetMessage("App_Title")}] {AppProcessor.Messagor.GetMessage("MailSubject_ResetPassword_Message")}",
                    To = new List<string> { model.Email },
                    Body = mailBodyHtml,
                    IsBodyHtml = true,
                    DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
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
            // Lưu thông tin vào cache
            _userCache.SaveEmailRegister(model.Email, model.DetailUrl);
            return Json(new
            {
                status = true,
                message = CreateMessage($"Đã gửi yêu cầu đặt lại mật khẩu đến <b>{_userTitle} [{model.Email}]</b> ",
                    EnumProcessType.NonFormat, EnumMsgIcon.Success)
            }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeActive(int id = 0)
        {
            var model = _userCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = $"Bạn muốn ngưng hoạt động <b>{_userTitle} [{model.FullName}]</b> ?";
            return PartialView("_DeActive", model);
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeActive(SysUserModel model)
        {
            if (ModelState.IsValidField("Reason"))
            {
                var isSuccess = _userCache.DeActive(model, User.UserName);

                var response = CreateMessage($"Ngưng hoạt động <b>{_userTitle} [{model.FullName}]</b> thành công",
                    EnumProcessType.NonFormat, isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }

            ViewBag.ConfirmMessage = $"Bạn muốn ngưng hoạt động <b>{_userTitle} [{model.FullName}]</b>";
            return PartialView("_DeActive", model);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Active(int id = 0)
        {
            var model = _userCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = $"Bạn muốn kích hoạt lại <b>{_userTitle} [{model.FullName}]</b>";
            return PartialView("_Active", model);
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Active(SysUserModel model)
        {
            if (ModelState.IsValidField("Reason"))
            {
                var isSuccess = _userCache.Active(model, User.UserName);

                var response = CreateMessage($"Kích hoạt <b>{_userTitle} [{model.FullName}]</b> thành công",
                    EnumProcessType.NonFormat, isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }

            ViewBag.ConfirmMessage = $"Bạn muốn kích hoạt lại <b>{_userTitle} [{model.FullName}]</b>";
            return PartialView("_Active", model);
        }

        #endregion

        #region User Via Role

        [AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpPost]
        public ActionResult GetUsersViaRole(int? roleId)
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var searchCondititions = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;

            var dataUsers = _userCache.GetViaRole(roleId, out total, searchCondititions);

            var result =
                Json(
                    new
                    {
                        draw = Convert.ToInt32(draw),
                        recordsTotal = total,
                        recordsFiltered = total,
                        data = dataUsers
                    }, JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult UsersViaRole(int roleId)
        {
            var model = _roleCache.GetById(roleId);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_roleTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_UsersViaRole", model);
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddUser(int roleId)
        {
            var model = _roleCache.GetById(roleId);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_roleTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            int iTotalUsers;
            var lstSelectedUsers = _userCache.GetViaRole(roleId, out iTotalUsers);
            model.ListUsers = _userCache.GetAll().Where(u => !lstSelectedUsers.Exists(su => su.UserId == u.UserId))
                .ToList();

            return PartialView("_AddUser", model);
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddUser(SysRoleModel model)
        {
            if (!ModelState.IsValid)
            {
                int iTotalUsers;
                var lstSelectedUsers = _userCache.GetViaRole(model.RoleId, out iTotalUsers);
                model.ListUsers = _userCache.GetAll().Where(u => !lstSelectedUsers.Exists(su => su.UserId == u.UserId))
                    .ToList();
                return PartialView("_UserRole", model);
            }

            var roleId = _roleCache.AddUser(new SysRoleModel
            {
                RoleId = model.RoleId,
                Users = model.Users
                //Users = string.Join(",", model.SelectedUsers)
            });

            var response = CreateMessage(
                string.Format(AppProcessor.Messagor.GetMessage("Add_User_To_Role"), $"[{model.Name}]"),
                EnumProcessType.Add,
                roleId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult RemoveUser(int roleId, int userId)
        {
            var userModel = _userCache.GetById(userId);
            if (userModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            var roleModel = _roleCache.GetById(roleId);
            if (roleModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_roleTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            roleModel.UserId = userId;

            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Remove_From_Role"),
                    $"<b>[{userModel.FullName}]</b>", $"<b>[{roleModel.Name}]</b>"));
            return PartialView("_RemoveUser", roleModel);
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult RemoveUser(SysRoleModel model)
        {
            var isSuccess = _roleCache.RemoveUser(model.RoleId, model.UserId);
            var userModel = _userCache.GetById(model.UserId);
            var roleModel = _roleCache.GetById(model.RoleId);

            var response = CreateMessage(
                string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Remove_From_Role"),
                    $"<b>[{userModel.FullName}]</b>", $"<b>[{roleModel.Name}]</b>"), EnumProcessType.Delete,
                isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);

            return Json(new { status = true, message = response });
        }

        #endregion

        #region Permit

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Permit(int id = 0)
        {
            var userModel = _userCache.GetById(id);
            if (userModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            var userPermitModel = new UserPermitModel
            {
                Email = userModel.Email,
                FullName = userModel.FullName,
                UserName = userModel.UserName,
                UserId = userModel.UserId,
                OfficeName = userModel.OfficeName,

                RoleIDs = string.Join(",", _userCache.GetRoles(userModel.UserId).Select(g => g.RoleId)),
                ListRoles = _roleCache.GetAll(),

                ModuleIDs = string.Join(",", _moduleCache.GetByUserName(userModel.UserName).Select(g => g.ModuleId)),
                ListModules = _moduleCache.GetAll()
            };

            return PartialView("_Permit", userPermitModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Permit(UserPermitModel model)
        {
            if (ModelState.IsValid)
            {
                var retInt = _userCache.Permit(model.UserId, model.RoleIDs, model.ModuleIDs);

                var response =
                    CreateMessage(
                        $"{AppProcessor.Messagor.GetMessage("Modal_Title_Accessibility")} - {_userTitle} [{model.FullName}]",
                        EnumProcessType.Edit, retInt > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response });
            }

            model.ListRoles = _roleCache.GetAll();
            model.ListModules = _moduleCache.GetAll();

            return PartialView("_PermitBody", model);
        }

        #endregion
    }
}