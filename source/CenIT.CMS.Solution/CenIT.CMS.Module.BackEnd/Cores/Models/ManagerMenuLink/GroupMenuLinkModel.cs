using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuLink
{
    public class GroupMenuLinkModel : BaseModel
    {
        public int MenuGroup_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("HeadMenu_Icon")]
        public string Icon { get; set; } = "fas fa-heart";
        [CustomRequired]
        [CustomDisplayName("HeadMenu_Name")]
        public string NameGroup { get; set; }
        public bool IsShow { get; set; } = true;
    }
}