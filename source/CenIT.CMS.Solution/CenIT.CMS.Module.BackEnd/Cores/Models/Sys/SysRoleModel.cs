using System.Collections.Generic;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysRoleModel : BaseModel
    {
        public int RoleId { get; set; }

        [CustomRequired]
        [CustomDisplayName("Role_Label_Name")]
        public string Name { get; set; }

        public bool IsDeleted { get; set; }
        public List<SysFunctionModel> Functions { get; set; }
        public string Permissions { get; set; }
        public new int? TotalRow { get; set; } = 0;

        [CustomDisplayName("User_Title")] public string Users { get; set; }

        [CustomDisplayName("User_Title")] public List<string> SelectedUsers { get; set; }

        [CustomDisplayName("User_Title")] public List<SysUserModel> ListUsers { get; set; }

        public int UserId { get; set; } = 0;
    }
}