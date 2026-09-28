using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls
{
    public class LanguageText
    {
        [CustomRequired]
        [CustomDisplayName("KeyLanguage")]
        public string Key { get; set; }
        [CustomRequired]
        [CustomDisplayName("KeyLanguageVN")]
        public string Vi { get; set; }
        [CustomRequired]
        [CustomDisplayName("KeyLanguageEN")]
        public string En { get; set; }
    }
}