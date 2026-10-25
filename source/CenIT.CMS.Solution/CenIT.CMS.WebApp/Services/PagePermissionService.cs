using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CenIT.CMS.WebApp.Services
{
    /// <summary>
    /// [P1/P2 SEC-06 & UI-01] Kiểm tra quyền hạn Trang qua fn_Sys_HasPagePermission trong SQL.
    /// Tuân thủ quy tắc Deny Wins, phân cấp cây Trang, và gán quyền đa tầng (Portal/Role/User).
    /// </summary>
    public static class PagePermissionService
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["CMSConn"]?.ConnectionString;

        public static bool HasPermission(Guid pageId, int userId, string permissionKey = "VIEW")
        {
            if (string.IsNullOrEmpty(ConnectionString)) return true;

            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("SELECT dbo.fn_Sys_HasPagePermission(@PageId, @UserId, @PermissionKey)", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.UniqueIdentifier) { Value = pageId });
                    cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });
                    cmd.Parameters.Add(new SqlParameter("@PermissionKey", SqlDbType.VarChar, 50) { Value = permissionKey ?? "VIEW" });

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToBoolean(result);
                    }
                }
            }
            catch (Exception)
            {
                // Fallback an toàn: nếu là VIEW cho phép xem, nếu là sửa/quản trị thì từ chối
                return permissionKey == "VIEW";
            }

            return permissionKey == "VIEW";
        }
    }
}
