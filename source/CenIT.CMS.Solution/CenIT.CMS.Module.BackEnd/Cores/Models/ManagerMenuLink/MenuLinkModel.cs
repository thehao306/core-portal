using System.Collections.Generic;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuLink
{
    public class MenuLinkModel : BaseModel
    {
        public int Menu_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("HeadMenu_Icon")]
        public string Icon { get; set; } = "fas fa-heart";
        [CustomRequired]
        [CustomDisplayName("HeadMenu_Name")]
        public string NameMenu { get; set; }
        public List<MenuLinkGetAllModel> lst_ParentID = new List<MenuLinkGetAllModel>();
        public int ParentID { get; set; }
        [CustomRequired]
        [CustomDisplayName("ManagerMenuLink_IsShowIcon")]
        public int IsShowIcon { get; set; } = 3;
        public string LinkURL { get; set; }
        public double Position { get; set; } = 1.0;
        [CustomRequired]
        public int MenuGroup_ID { get; set; }
        public string NameGroupMenu { get; set; }
    }
}