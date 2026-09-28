using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class UserPermitModel
    {
        public UserPermitModel()
        {
            ListRoles = new List<SysRoleModel>();
            ListModules = new List<SysModuleModel>();
        }

        [CustomRequired]
        [CustomDisplayName("User_Title")]
        public int? UserId { get; set; }

        [CustomDisplayName("User_Label_OfficeName")]
        public string OfficeName { get; set; }

        [CustomDisplayName("User_Label_FullName")]
        public string FullName { get; set; }

        [CustomDisplayName("User_Label_UserName")]
        public string UserName { get; set; }

        [CustomDisplayName("User_Label_Email")]
        public string Email { get; set; }

        [CustomDisplayName("Role_Title")]
        public string RoleIDs { get; set; } = "";

        [CustomDisplayName("Role_Title")] public List<SysRoleModel> ListRoles { get; set; }

        [CustomDisplayName("Module_Title")] public string ModuleIDs { get; set; }

        [CustomDisplayName("Module_Title")] public List<SysModuleModel> ListModules { get; set; }
    }
}