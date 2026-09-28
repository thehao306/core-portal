using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysControlConfigModel : BaseModel
    {
        public Guid? ControlId { get; set; }

        public string ConfigControl { get; set; }

        public string FormData { get; set; }
    }
}