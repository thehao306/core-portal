using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysModuleContentPanelModel : BaseModel
    {
        public int ContentPanelId { get; set; }
        public int ModuleId { get; set; }
        public int OrderBy { get; set; } = 0;
        public string ContentPanelName { get; set; }
        public string ModuleName { get; set; }
        public string MainController { get; set; }
        public string AssemblyName { get; set; }
        public string ModuleView { get; set; }
        public new int? TotalRow { get; set; } = 0;
    }
}