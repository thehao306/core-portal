using System;
using System.Configuration;
using System.Linq;
using System.Security.Principal;
using TSFramework.Plugable.Interfaces;

namespace TSFramework.App.Principals
{
    public class AppPrincipal : IBasePrincipal
    {
        public AppPrincipal(string username)
        {
            Identity = new GenericIdentity(username);
        }

        public string[] Roles { get; set; }

        public string Token { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string Avatar { get; set; }

        public IIdentity Identity { get; }

        public int UserId { get; set; }

        public string FullName { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public int CurrentPortalId { get; set; } = 0;

        public bool IsSuperUser => IsInRole("SuperUser") || IsInRole("Administrator") || IsInRole("Admin");

        public bool IsPortalAdmin(int portalId) => IsSuperUser || IsInRole("PortalAdmin_" + portalId) || IsInRole("PortalAdmin");

        public bool IsEditor
        {
            get
            {
                // [ATTT SEC-03] Kiem tra quyen quan tri theo Role va fallback danh sach cau hinh
                if (IsSuperUser) return true;
                var dataUsers = ConfigurationManager.AppSettings["UserCanEditPage"];
                if (string.IsNullOrWhiteSpace(dataUsers) || string.IsNullOrWhiteSpace(UserName)) return false;
                return dataUsers.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Any(u => string.Equals(u.Trim(), UserName.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }

        public bool IsInRole(string role)
        {
            // [ATTT SEC-03] Chan leo thang dac quyen: So khop chinh xac tuyet doi, khong dung Contains
            if (string.IsNullOrWhiteSpace(role) || Roles == null) return false;
            return Roles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
        }
    }
}
