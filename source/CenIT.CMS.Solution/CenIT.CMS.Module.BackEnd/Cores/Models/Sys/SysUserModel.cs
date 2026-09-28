using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Web;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysUserModel : BaseModel
    {
        public int? UserId { get; set; }

        [CustomDisplayName("User_Label_OfficeName")]
        public string OfficeName { get; set; }

        [CustomDisplayName("User_Label_FullName")]
        [CustomRequired]
        public string FullName { get; set; }

        [CustomRequired]
        [CustomDisplayName("User_Label_UserName")]
        public string UserName { get; set; }

        [CustomDisplayName("User_Label_Email")]
        [CustomRequired]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string DetailUrl { get; set; }
        public string Password { get; set; }
        public string Salt { get; set; }
        public bool IsFirstLogin { get; set; }
        public bool IsCheckOTP { get; set; }
        public string KeyQRcode { get; set; }
        public bool IsActive { get; set; }
        public bool IsOnline { get; set; }
        public string RoleIDs { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string HostUrl { get; set; }

        [CustomDisplayName("User_Label_Avatar")]
        public string Avatar { get; set; }

        [CustomDisplayName("User_Label_Avatar")]
        public string AvatarPath { get; set; }

        [CustomDisplayName("User_Label_Avatar")]
        public HttpPostedFileBase AvatarFileBase { get; set; }

        [RequiredIfNot("UserId", null)]
        [CustomDisplayName("Reason_Title")]
        public override string Reason { get; set; }

        public new int? TotalRow { get; set; } = 0;

        public List<SysRoleModel> ListRoles { get; set; }

        [CustomDisplayName("Role_Title")]
        public string Roles { get; set; }

        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg");

    }
}