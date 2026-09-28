using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysUserBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";

        private readonly string _sysRoleGetByUserId = "Sys_Role_GetByUserId";
        private readonly string _sysUserActive = "Sys_User_Active";
        private readonly string _sysUserChangePassword = "Sys_User_ChangePassword";
        private readonly string _sysUserDeActive = "Sys_User_DeActive";
        private readonly string _sysUserDelete = "Sys_User_Delete";
        private readonly string _sysUserGet = "Sys_User_Get";
        private readonly string _sysUserGetByEmail = "Sys_User_GetByEmail";
        private readonly string _sysUserGetById = "Sys_User_GetById";
        private readonly string _sysUserGetByUserName = "Sys_User_GetByUserName";
        private readonly string _sysUserGetViaRole = "Sys_User_GetViaRole";
        private readonly string _sysUserLogin = "Sys_User_Login";
        private readonly string _sysUserLoginViaEmail = "Sys_User_LoginViaEmail";
        private readonly string _sysUserPermit = "Sys_User_Permit";
        private readonly string _sysUserResetPassword = "Sys_User_ResetPassword";
        private readonly string _sysUserSave = "Sys_User_Save";
        private readonly string _sysUserSaveLogin = "Sys_User_SaveLogin";
        private readonly string _sysUserFirstLoginSave = "Sys_User_FirstLogin_Save";
        // [ATTT SEC-PWD-06] SP nâng cấp hash im lặng khi migrate SHA-1 -> PBKDF2.
        private readonly string _sysUserUpdatePasswordHash = "Sys_User_UpdatePasswordHash";
        // [ATTT SEC-AUTH-10] SP kiem tra trang thai khoa tai khoan (tu mo sau 15 phut).
        private readonly string _sysUserCheckLock = "Sys_User_CheckLock";
        // [ATTT SEC-ACL-07] SP ghi audit sự kiện tài khoản.
        private readonly string _sysUserAuditAction = "Sys_User_AuditAction";

        private List<SysUserModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<SysUserModel>(_sysUserGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataUser != null && dataUser.Count > 0)
                total = int.Parse(dataUser.First()?.TotalRow.ToString() ?? "0");
            return dataUser;
        }

        private SysUserModel LoadDetail(int userId)
        {
            var dataUser =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<SysUserModel>(_sysUserGetById, DATA_PROVIDER_NAME,
                    userId);
            return dataUser;
        }

        private SysUserModel LoadDetail(string userName)
        {
            var dataUser =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<SysUserModel>(_sysUserGetByUserName,
                    DATA_PROVIDER_NAME, userName);
            return dataUser;
        }

        public SysUserModel GetByEmail(string email)
        {
            var dataUser =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<SysUserModel>(_sysUserGetByEmail, DATA_PROVIDER_NAME,
                    email);
            return dataUser;
        }

        public SysUserModel Login(string userName, string password)
        {
            // [ATTT SEC-AUTH-10] Tu choi ngay neu tai khoan dang bi khoa (chong brute-force).
            if (IsLocked(userName)) return null;

            // [ATTT SEC-PWD-06] Verify ở C# (hỗ trợ CẢ SHA-1 cũ lẫn PBKDF2 mới) thay vì
            // để SP băm SHA-1. Lấy hồ sơ kèm hash+salt qua GetByUserName.
            var user = GetByUserName(userName);
            return VerifyAndMigrate(user, password);
        }

        public SysUserModel LoginViaEmail(string email, string password)
        {
            // [ATTT SEC-AUTH-10] Tu choi ngay neu tai khoan dang bi khoa.
            if (IsLocked(email)) return null;

            var user = GetByEmail(email);
            return VerifyAndMigrate(user, password);
        }

        /// <summary>
        /// [ATTT SEC-PWD-06] Kiểm tra mật khẩu và nâng cấp hash SHA-1 -> PBKDF2 khi
        /// người dùng đăng nhập thành công (migrate dần, không bắt ai đổi mật khẩu).
        /// Trả về hồ sơ đã che hash nếu đúng; null nếu sai / tài khoản không hợp lệ.
        /// </summary>
        /// <summary>
        /// [ATTT SEC-AUTH-10] Tra ve true neu tai khoan dang bi khoa (SP tu mo neu het han khoa).
        /// </summary>
        public bool IsLocked(string userName)
        {
            if (string.IsNullOrEmpty(userName)) return false;
            var val = AppProcessor.ProcedureProvider.ExecuteScalar(_sysUserCheckLock, DATA_PROVIDER_NAME, userName, 15);
            if (val == null || val == System.DBNull.Value) return false;
            try { return System.Convert.ToBoolean(val); } catch { return false; }
        }

        private SysUserModel VerifyAndMigrate(SysUserModel user, string password)
        {
            if (user == null || !user.IsActive) return null;
            if (string.IsNullOrEmpty(user.Password)) return null;

            var isLegacy = UPasswordHash.IsLegacyHash(user.Password);
            var ok = UPasswordHash.VerifyPassword(password, user.Password, user.Salt);
            if (!ok) return null;

            // Đăng nhập đúng bằng hash SHA-1 cũ -> nâng cấp sang PBKDF2 ngay, im lặng.
            if (isLegacy)
            {
                try
                {
                    var newHash = UPasswordHash.CreateHash(password); // PBKDF2$salt$hash, tự chứa salt
                    AppProcessor.ProcedureProvider.Execute(_sysUserUpdatePasswordHash, DATA_PROVIDER_NAME,
                        user.UserId, newHash, string.Empty);
                }
                catch
                {
                    // Nâng cấp hash là "best-effort": nếu lỗi thì lần sau thử lại,
                    // KHÔNG được chặn đăng nhập của người dùng.
                }
            }

            // Không trả hash/salt ra ngoài tầng đăng nhập.
            user.Password = null;
            user.Salt = null;
            return user;
        }

        public int Save(SysUserModel model, string savedBy)
        {
            var idUser = AppProcessor.ProcedureProvider.Execute(_sysUserSave,
                DATA_PROVIDER_NAME,
                model.UserId,
                model.Email,
                model.FullName,
                model.UserName,
                model.Password,
                model.Salt,
                model.Avatar,
                model.RoleIDs,
                model.IsActive,
                model.IsFirstLogin,
                model.IsCheckOTP,
                model.KeyQRcode,
                model.Reason,
                savedBy
            );

            return idUser.GetValueOrDefault(0);
        }

        public bool Delete(SysUserModel model, string deletedBy)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysUserDelete, DATA_PROVIDER_NAME, model.UserId,
                model.Reason, deletedBy);
            return result == model.UserId;
        }

        public bool DeActive(SysUserModel model, string deactiveBy)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysUserDeActive, DATA_PROVIDER_NAME, model.UserId,
                model.Reason, deactiveBy);
            return result == model.UserId;
        }

        public bool Active(SysUserModel model, string activeBy)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysUserActive, DATA_PROVIDER_NAME, model.UserId,
                model.Reason, activeBy);
            return result == model.UserId;
        }

        public List<SysUserModel> GetAll()
        {
            int total;
            var listUsers = LoadList(out total, null);
            return listUsers;
        }

        public SysUserModel GetById(int userId)
        {
            var user = LoadDetail(userId);
            return user;
        }

        public SysUserModel GetByUserName(string userName)
        {
            var user = LoadDetail(userName);
            return user;
        }

        public List<SysUserModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listUsers = LoadList(out total, search);
            return listUsers;
        }

        public List<SysRoleModel> GetRoles(int? userId)
        {
            var dataRoles =
                AppProcessor.ProcedureProvider.ExecuteTypedList<SysRoleModel>(_sysRoleGetByUserId, DATA_PROVIDER_NAME,
                    userId);
            return dataRoles;
        }

        public int ChangePassword(string userName, string oldPass, string newPass, string salt, string reason,
            string changeBy)
        {
            // [ATTT SEC-PWD-06] Verify mật khẩu HIỆN TẠI ở C# để hỗ trợ CẢ hai định dạng
            // (SHA-1 cũ và PBKDF2 mới). SP cũ p_Sys_User_ChangePassword băm SHA-1 nên sẽ
            // từ chối nhầm những tài khoản đã migrate sang PBKDF2.
            //
            // Tương thích ngược: controller vẫn đang gọi với oldPass ĐÃ được băm SHA-1
            // (qua GenerateCryptoPassword). Ta chấp nhận cả hai kiểu đầu vào:
            //   - oldPass là mật khẩu thô  -> verify trực tiếp.
            //   - oldPass là hash SHA-1 40 hex (cách gọi cũ) -> so khớp trực tiếp với hash
            //     đã lưu nếu tài khoản vẫn còn ở SHA-1.
            var user = GetByUserName(userName);
            if (user == null || !user.IsActive) return -1;              // không tồn tại / bị khoá
            if (string.IsNullOrEmpty(user.Password)) return -2;

            var stored = user.Password;
            var storedSalt = user.Salt;
            var oldOk = false;

            if (!string.IsNullOrEmpty(oldPass))
            {
                // (a) coi oldPass là mật khẩu thô
                oldOk = UPasswordHash.VerifyPassword(oldPass, stored, storedSalt);

                // (b) tương thích cách gọi cũ: oldPass là hash SHA-1 đã băm sẵn
                if (!oldOk && UPasswordHash.IsLegacyHash(stored) &&
                    string.Equals(oldPass, stored, System.StringComparison.OrdinalIgnoreCase))
                {
                    oldOk = true;
                }
            }
            if (!oldOk) return -2;                                       // mật khẩu hiện tại không đúng

            // Lưu mật khẩu MỚI dạng PBKDF2 (tự chứa salt). Controller được sửa để truyền
            // mật khẩu THÔ; nếu vô tình đã là chuỗi PBKDF2 thì dùng luôn (idempotent).
            var newHash = newPass != null && newPass.StartsWith(UPasswordHash.Pbkdf2Prefix)
                ? newPass
                : UPasswordHash.CreateHash(newPass);

            var affected = AppProcessor.ProcedureProvider.Execute(_sysUserUpdatePasswordHash,
                DATA_PROVIDER_NAME, user.UserId, newHash, string.Empty);

            // [ATTT SEC-ACL-07] Ghi audit sự kiện đổi mật khẩu vào Sys_UserLogs (không ghi hash/salt).
            if (affected.GetValueOrDefault(0) > 0)
                AppProcessor.ProcedureProvider.Execute(_sysUserAuditAction, DATA_PROVIDER_NAME,
                    userName, "CHANGE PASSWORD", string.IsNullOrEmpty(reason) ? "Đổi mật khẩu" : reason,
                    string.IsNullOrEmpty(changeBy) ? userName : changeBy);

            return affected.GetValueOrDefault(0) > 0 ? user.UserId.GetValueOrDefault(1) : 0;
        }

        public int ResetPassword(string userName, string newPass, string salt, string reason, string changeBy)
        {
            var valReturn = AppProcessor.ProcedureProvider.Execute(_sysUserResetPassword,
                DATA_PROVIDER_NAME,
                userName,
                newPass,
                salt,
                reason,
                changeBy
            );

            return valReturn.GetValueOrDefault(0);
        }

        public int SaveLogin(string userName, bool isValid, string senderIp, string senderHeader)
        {
            var iReturnInt = AppProcessor.ProcedureProvider.Execute(_sysUserSaveLogin, DATA_PROVIDER_NAME, userName,
                isValid, senderIp, senderHeader);
            return iReturnInt.GetValueOrDefault(0);
        }

        public List<SysUserModel> GetViaRole(int? roleId, out int total, BaseSearchModel search = null)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<SysUserModel>(_sysUserGetViaRole,
                DATA_PROVIDER_NAME,
                roleId,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataUser != null && dataUser.Count > 0)
                total = int.Parse(dataUser.First()?.TotalRow.ToString() ?? "0");

            return dataUser;
        }

        public int Permit(int? userId, string roleIds, string moduleIds)
        {
            var iReturnInt =
                AppProcessor.ProcedureProvider.Execute(_sysUserPermit, DATA_PROVIDER_NAME, userId, roleIds, moduleIds);
            return iReturnInt.GetValueOrDefault(0);
        }

        
        public int SaveFirstLogin(string email)
        {
            var idUser = AppProcessor.ProcedureProvider.Execute(_sysUserFirstLoginSave,
                DATA_PROVIDER_NAME,
                email
            );

            return idUser.GetValueOrDefault(0);
        }

    }
}