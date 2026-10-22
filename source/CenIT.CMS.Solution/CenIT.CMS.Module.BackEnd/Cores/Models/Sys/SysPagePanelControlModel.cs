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

        // [P1 CORE-01] Mở rộng thuộc tính Control theo chuẩn DNN
        public string ControlTitle { get; set; }

        public string ContainerSrc { get; set; }

        public string ViewTemplate { get; set; }

        public bool DisplayOnAllPages { get; set; }

        public string CustomCssClass { get; set; }

        public int CacheDuration { get; set; } = 60;
    }
}
