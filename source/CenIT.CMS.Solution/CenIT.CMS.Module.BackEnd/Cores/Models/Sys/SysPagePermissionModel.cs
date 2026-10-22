using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysPagePermissionModel : BaseModel
    {
        public int PagePermissionId { get; set; }
        public Guid PageId { get; set; }
        public int? RoleId { get; set; }
        public int? UserId { get; set; }
        public string PermissionKey { get; set; } // 'VIEW', 'EDIT_LAYOUT', 'MANAGE_PAGE'
        public bool AllowAccess { get; set; } = true;
        public string RoleName { get; set; }
        public string UserName { get; set; }
    }
}
