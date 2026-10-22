using System;
using System.Web;
using System.Web.Caching;

namespace CenIT.CMS.WebApp.Services
{
    /// <summary>
    /// [ATTT SEC-10] Chống tấn công Brute-Force đăng nhập độc lập với Session
    /// Tự động khóa IP / Tài khoản trong 15 phút nếu nhập sai quá 5 lần liên tiếp trong 5 phút.
    /// Sử dụng System.Web.HttpRuntime.Cache hiệu năng cao.
    /// </summary>
    public static class LoginAttemptManager
    {
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;
        private const int WindowMinutes = 5;

        private static Cache Cache => HttpRuntime.Cache;

        /// <summary>
        /// Kiểm tra IP hoặc Username có đang bị khóa hay không
        /// </summary>
        public static bool IsLocked(string ipAddress, string userName)
        {
            if (Cache == null) return false;

            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                var ipLockKey = "SEC_LOCK_IP_" + ipAddress.Trim();
                if (Cache[ipLockKey] != null) return true;
            }

            if (!string.IsNullOrWhiteSpace(userName))
            {
                var userLockKey = "SEC_LOCK_USER_" + userName.Trim().ToLowerInvariant();
                if (Cache[userLockKey] != null) return true;
            }

            return false;
        }

        /// <summary>
        /// Ghi nhận 1 lần đăng nhập thất bại
        /// </summary>
        public static void RecordFailedAttempt(string ipAddress, string userName)
        {
            if (Cache == null || string.IsNullOrWhiteSpace(ipAddress)) return;

            string ipFailKey = "SEC_FAIL_IP_" + ipAddress.Trim();
            int currentFails = 1;

            var val = Cache[ipFailKey];
            if (val != null && val is int)
            {
                currentFails = ((int)val) + 1;
            }

            Cache.Insert(ipFailKey, currentFails, null, DateTime.UtcNow.AddMinutes(WindowMinutes), Cache.NoSlidingExpiration);

            if (currentFails >= MaxFailedAttempts)
            {
                Cache.Insert("SEC_LOCK_IP_" + ipAddress.Trim(), true, null, DateTime.UtcNow.AddMinutes(LockoutMinutes), Cache.NoSlidingExpiration);
                if (!string.IsNullOrWhiteSpace(userName))
                {
                    Cache.Insert("SEC_LOCK_USER_" + userName.Trim().ToLowerInvariant(), true, null, DateTime.UtcNow.AddMinutes(LockoutMinutes), Cache.NoSlidingExpiration);
                }
            }
        }

        /// <summary>
        /// Xóa bộ đếm và mở khóa khi đăng nhập thành công
        /// </summary>
        public static void ResetAttempts(string ipAddress, string userName)
        {
            if (Cache == null) return;

            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                Cache.Remove("SEC_FAIL_IP_" + ipAddress.Trim());
                Cache.Remove("SEC_LOCK_IP_" + ipAddress.Trim());
            }

            if (!string.IsNullOrWhiteSpace(userName))
            {
                Cache.Remove("SEC_LOCK_USER_" + userName.Trim().ToLowerInvariant());
            }
        }
    }
}
