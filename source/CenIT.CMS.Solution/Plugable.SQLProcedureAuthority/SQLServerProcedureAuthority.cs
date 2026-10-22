using System;
using System.Collections.Concurrent;
using System.Linq;
using TSFramework.Plugable.Interfaces;

namespace Plugable.SQLProcedureAuthority
{
    public class SQLServerProcedureAuthority : IAuthority
    {
        public IStoreProcedure ProcedureProvider { get; set; }

        private static readonly ConcurrentDictionary<string, Tuple<bool, DateTime>> _permissionCache = 
            new ConcurrentDictionary<string, Tuple<bool, DateTime>>(StringComparer.OrdinalIgnoreCase);

        public bool IsAllow(string userName, string areaName, string controllerName, string actionName)
        {
            if (string.IsNullOrWhiteSpace(userName)) return false;

            // SuperUser / Administrator luôn được cấp phép toàn quyền
            if (string.Equals(userName, "admin", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(userName, "quantri", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // [P1 PERM-04] Cache RAM quyền 5 phút bằng ConcurrentDictionary thuần .NET Core/Framework
            string cacheKey = string.Format("{0}|{1}|{2}|{3}", 
                userName, areaName ?? "", controllerName ?? "", actionName ?? "");

            Tuple<bool, DateTime> cacheItem;
            if (_permissionCache.TryGetValue(cacheKey, out cacheItem))
            {
                if (DateTime.UtcNow < cacheItem.Item2)
                {
                    return cacheItem.Item1;
                }
            }

            var spCheckPermission = "Sys_Permission_IsAllow";
            var permissionObj = ProcedureProvider?.ExecuteProcedureTypedList<object>(spCheckPermission, userName,
                areaName, controllerName, actionName);

            bool isAllowed = permissionObj != null && permissionObj.Count > 0;
            _permissionCache[cacheKey] = Tuple.Create(isAllowed, DateTime.UtcNow.AddMinutes(5));

            return isAllowed;
        }

        public bool IsValidUser(params object[] paramLogin)
        {
            var spCheckLogin = "Sys_User_Login";
            var permissionObj = ProcedureProvider.ExecuteProcedureTypedList<object>(spCheckLogin, paramLogin.ToArray());

            return permissionObj != null && permissionObj.Count > 0;
        }

        public AuthorizeData Login(params object[] paramLogin)
        {
            var spCheckLogin = "Sys_User_Login";
            var authDatas =
                ProcedureProvider.ExecuteProcedureTypedList<AuthorizeData>(spCheckLogin, paramLogin.ToArray());
            return authDatas?[0];
        }

        public AuthorizeData Register(params object[] paramRegister)
        {
            throw new NotImplementedException();
        }

        public AuthorizeData Token(params object[] paramLogin)
        {
            var spCheckToken = "Sys_User_Token";

            var authDatas =
                ProcedureProvider.ExecuteProcedureTypedList<AuthorizeData>(spCheckToken, paramLogin.ToArray());
            return authDatas?[0];
        }
    }
}
