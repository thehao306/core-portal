using System;
using System.Configuration;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Principals;

namespace CenIT.Providers.AppMembership
{
    public class AppMemberShipProvider : MembershipProvider
    {
        public AppMemberShipProvider()
        {
            _userApi = new SysUserCache();
        }

        public override bool EnablePasswordRetrieval { get; }
        public override bool EnablePasswordReset { get; }
        public override bool RequiresQuestionAndAnswer { get; }
        public override string ApplicationName { get; set; }
        public override int MaxInvalidPasswordAttempts { get; }
        public override int PasswordAttemptWindow { get; }
        public override bool RequiresUniqueEmail { get; }
        public override MembershipPasswordFormat PasswordFormat { get; }
        public override int MinRequiredPasswordLength { get; }
        public override int MinRequiredNonAlphanumericCharacters { get; }
        public override string PasswordStrengthRegularExpression { get; }

        public override MembershipUser CreateUser(string username, string password, string email,
            string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey,
            out MembershipCreateStatus status)
        {
            var newUser = new SysUserModel
            {
                Email = email,
                IsActive = true,
                Password = password,
                UserName = username,
                CreatedDate = DateTime.Now
            };
            var userId = _userApi.Save(newUser, "CenITProvider");
            status = MembershipCreateStatus.ProviderError;
            if (userId > 0)
                status = MembershipCreateStatus.Success;

            newUser.UserId = userId;
            return new AppMembershipUser(newUser);
        }

        public override bool ChangePasswordQuestionAndAnswer(string username, string password,
            string newPasswordQuestion, string newPasswordAnswer)
        {
            throw new NotImplementedException();
        }

        public override string GetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public override string ResetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override void UpdateUser(MembershipUser user)
        {
            throw new NotImplementedException();
        }

        public override bool ValidateUser(string email, string password)
        {
            var userModel = _userApi.Login(email, password);
            if (userModel == null) return false;
            var user = (AppMembershipUser)GetUser(userModel.Email, false);
            if (user == null) return false;
            if (HttpContext.Current == null) return true;

            IssueAuthCookie(user);
            return true;
        }

        /// <summary>
        /// [ATTT SEC-AUTH-04] Phát hành cookie đăng nhập cho một user ĐÃ xác thực bước 1
        /// (mật khẩu) — dùng sau khi OTP đúng, KHÔNG cần giữ mật khẩu thô trong Session.
        /// Trả về false nếu không tìm thấy user.
        /// </summary>
        public bool SignInByUserName(string userName)
        {
            if (HttpContext.Current == null) return false;
            var user = (AppMembershipUser)GetUser(userName, false);
            if (user == null) return false;
            IssueAuthCookie(user);
            return true;
        }

        /// <summary>
        /// Tạo và gắn cookie Forms Authentication (kèm cờ bảo mật) cho user.
        /// </summary>
        private static void IssueAuthCookie(AppMembershipUser user)
        {
            var avatarFolderPath = ConfigurationManager.AppSettings["AppAvatarFolder_Path"];
            if (string.IsNullOrWhiteSpace(avatarFolderPath))
            {
                avatarFolderPath = "/Contents/imgs/avatars";
            }
            avatarFolderPath = avatarFolderPath.TrimEnd('/');

            string userAvatar;
            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                userAvatar = _defaultAvatarStatic;
            }
            else if (user.Avatar.StartsWith("/") || user.Avatar.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                userAvatar = user.Avatar;
            }
            else
            {
                userAvatar = $"{avatarFolderPath}/{user.UserId.ToString()}/{user.Avatar.TrimStart('/')}";
            }

            var loginUser = new AppPrincipalSerializeModel
            {
                UserId = user.UserId.Value,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                Avatar = userAvatar,
                CreatedDate = user.CreationDate
            };

            var serializer = new JavaScriptSerializer();

            var userData = serializer.Serialize(loginUser);
            var authTicket = new FormsAuthenticationTicket(
                1,
                loginUser.UserName,
                DateTime.Now,
                DateTime.Now.AddMinutes(30),
                true,
                userData);

            var encTicket = FormsAuthentication.Encrypt(authTicket);
            var faCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket)
            {
                // [ATTT SEC-SESS-08] Chống XSS đánh cắp cookie (HttpOnly) và chỉ gửi qua HTTPS
                // khi request là HTTPS (Secure) để không phá login trên HTTP demo.
                // Lưu ý: .NET Framework 4.5.2 chưa có HttpCookie.SameSite (chỉ từ 4.7.2),
                // nên SameSite được gắn thủ công vào response header bên dưới.
                HttpOnly = true,
                Secure = HttpContext.Current.Request.IsSecureConnection,
                Path = FormsAuthentication.FormsCookiePath
            };
            HttpContext.Current.Response.Cookies.Add(faCookie);

            // [ATTT SEC-SESS-08] Gắn SameSite=Lax (chống CSRF) qua header vì API 4.5.2 thiếu property.
            AppendSameSiteLax(HttpContext.Current.Response, FormsAuthentication.FormsCookieName);
        }

        /// <summary>
        /// [ATTT SEC-SESS-08] Thêm thuộc tính SameSite=Lax vào header Set-Cookie của cookie
        /// chỉ định. .NET Framework 4.5.2 chưa hỗ trợ HttpCookie.SameSite nên phải chỉnh header.
        /// </summary>
        private static void AppendSameSiteLax(HttpResponse response, string cookieName)
        {
            if (response == null) return;
            var setCookies = response.Headers.GetValues("Set-Cookie");
            if (setCookies == null) return;

            response.Headers.Remove("Set-Cookie");
            foreach (var sc in setCookies)
            {
                var value = sc;
                if (sc.StartsWith(cookieName + "=", StringComparison.OrdinalIgnoreCase)
                    && sc.IndexOf("SameSite", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    value = sc + "; SameSite=Lax";
                }
                response.Headers.Add("Set-Cookie", value);
            }
        }

        public override bool UnlockUser(string userName)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser GetUser(string email, bool userIsOnline)
        {
            var userOnline = _userApi.GetByUserName(email);
            return userOnline == null ? null : new AppMembershipUser(userOnline);
        }

        public override string GetUserNameByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
            FormsAuthentication.SignOut();
            return true;
        }

        public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override int GetNumberOfUsersOnline()
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize,
            out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize,
            out int totalRecords)
        {
            throw new NotImplementedException();
        }

        #region Private Pro

        private static readonly string _defaultAvatarStatic = ConfigurationManager.AppSettings["AppAvatarDefault_URL"];

        private readonly SysUserCache _userApi;

        #endregion
    }

    public class AppMembershipUser : MembershipUser
    {
        public AppMembershipUser(SysUserModel user) : base("AppMembership", user.UserName, user.UserId, user.Email,
            string.Empty, string.Empty, true, false, user.CreatedDate.GetValueOrDefault(), DateTime.Now, DateTime.Now,
            DateTime.Now, DateTime.Now)
        {
            UserId = user.UserId;
            Email = user.Email;
            FullName = user.FullName;
            UserName = user.UserName;
            Avatar = user.Avatar;
            CreationDate = user.CreatedDate.GetValueOrDefault();
        }

        #region User Properties

        public int? UserId { get; set; }
        public sealed override string Email { get; set; }
        public string FullName { get; set; }
        public override string UserName { get; }
        public string Avatar { get; }
        public override DateTime CreationDate { get; }

        #endregion
    }
}
