using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysPagePanelControlModel : BaseModel
    {
        public Guid? ControlId { get; set; }

        public Guid PageId { get; set; }

        public Guid PanelId { get; set; }

        public string TypeControl { get; set; }

        public int Ordinal { get; set; }

        public int Width { get; set; }

        public bool IsDeleted { get; set; }
    }
}