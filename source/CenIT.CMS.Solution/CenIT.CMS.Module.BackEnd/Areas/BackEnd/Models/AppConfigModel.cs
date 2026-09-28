using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class AppConfigModel
    {
        [CustomRequired]
        [CustomDisplayName("AppConfig_Label_KeyName")]
        public string AppKey { get; set; }

        [CustomRequired]
        [CustomDisplayName("AppConfig_Label_Value")]
        public string AppValue { get; set; }
    }
}