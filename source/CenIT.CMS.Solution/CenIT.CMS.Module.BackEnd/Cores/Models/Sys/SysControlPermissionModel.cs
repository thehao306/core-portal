using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysControlPermissionModel : BaseModel
    {
        public int ControlPermissionId { get; set; }
        public Guid ControlId { get; set; }
        public int? RoleId { get; set; }
        public int? UserId { get; set; }
        public string PermissionKey { get; set; } // 'VIEW', 'CONFIG', 'EDIT_CONTENT'
        public bool AllowAccess { get; set; } = true;
    }
}
