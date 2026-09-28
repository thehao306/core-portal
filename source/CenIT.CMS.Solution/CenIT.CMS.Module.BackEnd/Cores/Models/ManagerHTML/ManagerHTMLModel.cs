using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.ManagerHTML
{
    public class ManagerHTMLModel : BaseModel
    {
        [CustomRequired]
        public int HTML_ID { get; set; }

        [CustomRequired]
        [CustomDisplayName("ManagerHTML_KeyHTML")]
        public string KeyHTML { get; set; }

        public string ContentHTML { get; set; }

        [CustomDisplayName("LanguageKey_Label")]
        public string LanguageKey { get; set; } = "vi-VN";

        public string UserCreated { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    //public class ManagerHTMLAllKeyModel
    //{
    //    public string KeyHTML { get; set; }
    //    public string LanguageKey { get; set; } = "vi-VN";
    //}
}