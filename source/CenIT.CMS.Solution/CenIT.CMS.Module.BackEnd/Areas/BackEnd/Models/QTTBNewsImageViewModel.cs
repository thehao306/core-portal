using System;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class QTTBNewsImageViewModel
    {
        public string ControlID { get; set; }
        public string FolderName { get; set; } = DateTime.Today.ToString("yyyyMMdd");
    }
}