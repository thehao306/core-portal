using System.Collections.Generic;
using System.IO;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class SysLogModel
    {
        public SysLogModel()
        {
            ListErrFiles = ListInvLogFiles = ListJobLogFiles = new List<FileInfo>();
        }

        public List<FileInfo> ListErrFiles { get; set; }

        public List<FileInfo> ListInvLogFiles { get; set; }

        public List<FileInfo> ListJobLogFiles { get; set; }
    }
}