namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysMailUserModel
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string HostUrl { get; set; }
        public string DetailUrl { get; set; }
        public string SupportEmail { get; set; }
        public string Key { get; set; }
    }

    public class SysOTPUserModel : SysMailUserModel
    {
        public string UserOTP { get; set; }

    }
}