using System;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysIPRequestModel
    {
        public string IP { get; set; }
        public bool IsLock { get; set; }
        public DateTime LastestRequest { get; set; }
    }
}