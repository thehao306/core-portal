using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class TemplateViewModel
    {
        [CustomDisplayName("ConfigSkin_Color")]
        [CustomRequired]
        public string ColorCode { get; set; }
    }
}