using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysContentPanelModel : BaseModel
    {
        public int ContentPanelId { get; set; }
        public int Ordinal { get; set; }
        public string ContentPanelName { get; set; }
        public string Note { get; set; }
        public int LayoutId { get; set; }
        public bool IsActive { get; set; }
        public bool Deleted { get; set; }
        public string NumberCols { get; set; } = "1_12";
        public new int? TotalRow { get; set; } = 0;
    }
}