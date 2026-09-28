using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBQuanLyTagModel : BaseModel
    {
        [CustomRequired]
        public int Tags_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("QTTBQuanLyTag_TagsName")]
        public string TagsName { get; set; }
        public string UserCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class TagsType
    {
        public int Tags_ID { get; set; }
        public int News_ID { get; set; }
    }
}