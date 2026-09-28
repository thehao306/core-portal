using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models
{
    public class LCT_LanhDao : BaseModel
    {
        public int LanhDaoId { get; set; }

        [CustomRequired]
        [CustomDisplayName("LCT_LanhDao_Ten")]
        public string Ten { get; set; }

        [CustomDisplayName("HienThi")]
        public bool HienThi { get; set; } = true;
    }
}