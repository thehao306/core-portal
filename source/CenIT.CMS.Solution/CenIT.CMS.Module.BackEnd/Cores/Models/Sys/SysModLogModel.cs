using System;
using System.Collections.Generic;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysModLogModel : ModLogModel
    {
        //public int Id { get; set; }
        //public DateTime LogDate { get; set; }
        //public string Message { get; set; }
        //public int ModuleId { get; set; }
        //public string Caller { get; set; }
        //public string Action { get; set; } = "";
        //public string Query { get; set; }
        //public string LogText { get; set; }
        //public string URL { get; set; }
        //public string RawURL { get; set; }
        //public string IP { get; set; }
        //public string LogUser { get; set; }
        //public string LogLevel { get; set; }
        //public string Logger { get; set; }
        // bonus
        public List<SysModLogActionModel> lst_Action = new List<SysModLogActionModel>();
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
    }

    public class SysModLogActionModel : BaseModel
    {
        public string Action { get; set; }
    }
}