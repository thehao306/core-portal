using TSFramework.App.Attributes;

namespace CenIT.CMS.WebApp.Models
{
    public class ResetPasswordModel
    {
        [CustomDisplayName("User_Label_UserName")]
        public string UserName { get; set; }

        [CustomRequired]
        [CustomDisplayName("Authorize_New_Password")]
        public string NewPassword { get; set; } = null;

        [CustomRequired]
        [CustomDisplayName("Authorize_Confirm_Password")]
        [CustomCompare("NewPassword", ErrorMessage = "Common_MessageCompareNotMatch")]
        public string ConfirmPassword { get; set; }

        public string Salt { get; set; }

        /// <summary>
        /// [ATTT SEC-PWD-08] Token dùng-một-lần bắt buộc phải được gửi kèm và
        /// kiểm tra lại ở bước POST. Tuyệt đối không tin UserName từ client.
        /// </summary>
        public string Token { get; set; }

        public string ErrMessage { get; set; }

        public bool IsPermit { get; set; } = true;
        [CustomRequired]
        [CustomDisplayName("User_Label_Email")]
        public string EmailConfirmPassword { get; set; }

    }
}