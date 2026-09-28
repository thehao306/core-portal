using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;

namespace CenIT.CMS.WebApp.Models
{
    public class PageViewModel
    {
        public PageViewModel()
        {
            ControlsViaPanel = new Dictionary<Guid?, List<SysPagePanelControlModel>>();
            Controls = new List<SysPagePanelControlModel>();
            ListPanels = new List<SysPagePanelModel>();
        }

        public Dictionary<Guid?, List<SysPagePanelControlModel>> ControlsViaPanel { get; set; }

        public List<SysPagePanelControlModel> Controls { get; set; }

        public List<SysPagePanelModel> ListPanels { get; set; }

        public Guid? PageId { get; set; }

        public string PageName { get; set; }

        public string PageKey { get; set; }

        public bool IsHomePage { get; set; } = false;

    }
}