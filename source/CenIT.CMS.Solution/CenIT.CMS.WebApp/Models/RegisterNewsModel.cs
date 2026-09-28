using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.WebApp.Models
{
    public class RegisterNewsModel : BaseModel
    {
        [CustomDisplayName("Register_Email")]
        [CustomRequired]
        public string EmailRegister { get; set; }
        public string HostUrl { get; set; }
        public string LinkCancel { get; set; }
    }
}