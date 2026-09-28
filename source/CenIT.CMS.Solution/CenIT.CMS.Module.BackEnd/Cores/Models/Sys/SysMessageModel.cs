using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysMessageModel : BaseModel
    {
        [CustomRequired]
        [CustomDisplayName("Message_Label_LangCode")]
        public string LangCode { get; set; } = "vi-VN";

        [CustomRequired]
        [CustomDisplayName("Message_Label_LabelKey")]
        public string LabelKey { get; set; }

        [CustomRequired]
        [CustomDisplayName("Message_Label_Message")]
        public string Message { get; set; }

        public DateTime? ModifyDate { get; set; }

        public new int? TotalRow { get; set; } = 0;
    }
}