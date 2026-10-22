using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysPagePanelModel : BaseModel
    {
        public Guid? PanelId { get; set; }

        [CustomRequired]
        [CustomDisplayName("Page_Title")]
        public Guid PageId { get; set; }

        [CustomRequired]
        [CustomDisplayName("Panel_Ordinal")]
        public int? Ordinal { get; set; } = 1;

        [CustomRequired]
        [CustomDisplayName("Panel_Width")]
        public int? Width { get; set; } = 12;

        [CustomRequired]
        [CustomDisplayName("Panel_Note")]
        public string Note { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public string PaneName { get; set; }

        public string CssClass { get; set; }
    }
}
