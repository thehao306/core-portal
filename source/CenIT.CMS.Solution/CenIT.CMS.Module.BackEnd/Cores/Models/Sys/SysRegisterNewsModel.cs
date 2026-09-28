using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysRegisterNewsModel : BaseModel
    {
        public int ID { get; set; }

        [CustomRequired]
        [CustomDisplayName("RegisterNews_Email")]
        public string Email { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // bonus

        public new int? TotalRow { get; set; } = 0;
    }
}