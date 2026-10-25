using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysContentRevisionModel : BaseModel
    {
        public long RevisionId { get; set; }
        public string ContentType { get; set; }
        public string ContentId { get; set; }
        public int RevisionNumber { get; set; }
        public string Title { get; set; }
        public string SnapshotJson { get; set; }
        public string ChangeSummary { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
