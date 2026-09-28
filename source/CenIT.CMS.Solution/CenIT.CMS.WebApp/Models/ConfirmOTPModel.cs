using TSFramework.App.Attributes;

namespace CenIT.CMS.WebApp.Models
{
    public class ConfirmOTPModel
    {
        [CustomDisplayName("Authorize_UserName")]
        [CustomRequired]
        public string UserName { get; set; }

        public string Email { get; set; }

        [CustomDisplayName("Authorize_UserOTP")]
        [CustomRequired]
        public string UserOTP { get; set; }

        public bool RedirectToLogin { get; set; } = false;

        public string ReturnUrl { get; set; }

    }
}