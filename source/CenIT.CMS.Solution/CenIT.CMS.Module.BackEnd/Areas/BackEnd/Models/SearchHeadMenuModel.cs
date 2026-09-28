using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class SearchHeadMenuModel
    {
        public SearchHeadMenuModel()
        {
            ListMenus = new List<SelectListItem>();
        }

        [CustomDisplayName("HeadMenu_Parent")]
        public int? ParentId { get; set; }

        public List<SelectListItem> ListMenus { get; set; }

        [CustomDisplayName("HeadMenu_UseFor")]
        public string UseFor { get; set; }

        public List<ListItem> ListUseFors => new List<ListItem>
        {
            new ListItem{ Text = AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal"), Value = "HORIZONTAL"},
            new ListItem{ Text = AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical"), Value = "VERTICAL"}
        };

        [CustomDisplayName("HeadMenu_StatusShow")]
        public int? StatusShow { get; set; }

        public List<ListItem> ListStatusShowIcons => new List<ListItem>
        {
            new ListItem { Text = AppProcessor.Messagor.GetMessage("HeadMenu_ShowIcon_Icon"), Value = "1" },
            new ListItem { Text = AppProcessor.Messagor.GetMessage("HeadMenu_ShowIcon_Text"), Value = "2" },
            new ListItem { Text = AppProcessor.Messagor.GetMessage("HeadMenu_ShowIcon_Both"), Value = "3" }
        };
    }
}