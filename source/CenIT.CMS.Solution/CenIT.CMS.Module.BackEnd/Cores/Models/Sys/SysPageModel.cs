using System;
using System.Collections.Generic;
using System.Data;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysPageModel : BaseModel
    {
        public SysPageModel()
        {
            ListPanels = new List<SysPagePanelModel>();
            Controls = new List<SysPagePanelControlModel>();
            ControlsViaPanel = new Dictionary<Guid?, List<SysPagePanelControlModel>>();
        }

        public Guid? PageId { get; set; }

        [CustomRequired]
        [CustomDisplayName("Page_Name")]
        public string PageName { get; set; }

        [CustomRequired]
        [CustomDisplayName("Page_Key")]
        public string PageKey { get; set; }

        public bool IsHomePage { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public new int? TotalRow { get; set; } = 0;

        [CustomDisplayName("Panel_Title")]
        public string Panels { get; set; }

        public DataTable DataControls { get; set; }

        public Dictionary<Guid?, List<SysPagePanelControlModel>> ControlsViaPanel { get; set; }

        public List<SysPagePanelControlModel> Controls { get; set; }

        [CustomDisplayName("Panel_Title")]
        public List<SysPagePanelModel> ListPanels { get; set; }

        public bool IsDetailArticle => !string.IsNullOrEmpty(Article);

        public string Cate { get; set; }

        public string Article { get; set; }
    }
}