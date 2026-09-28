using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Attributes;

namespace CenIT.CMS.WebApp.Models
{
    public class TwoFactorAuthenticationModel
    {
        [CustomDisplayName("Authorize_Passcode")]
        [CustomRequired]
        public string passcode { get; set; }

        public string username { get; set; }

        public ConfirmOTPModel Otp { get; set; }

    }
}