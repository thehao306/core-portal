using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysCategoryPermissionModel : BaseModel
    {
        public int CatPermissionId { get; set; }
        public string CatId { get; set; }
        public int? RoleId { get; set; }
        public int? UserId { get; set; }
        public string PermissionKey { get; set; } // 'CREATE', 'EDIT', 'REVIEW', 'PUBLISH'
        public bool AllowAccess { get; set; } = true;
    }
}
