using System.Web;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Cores.Models
{
    public class Media_AlbumModel
    {
        public int Album_ID { get; set; }

        [CustomDisplayName("Album_Label_Name2")]
        [CustomRequired]
        public string Album_Name { get; set; }
        [CustomDisplayName("Album_Label_Code")]
        //[CustomRequired]
        public string Album_Code { get; set; }

        public string URL_Thumb { get; set; } = "";

        [CustomDisplayName("Album_Label_URL")] //File Thumb
        //[CustomRequired]
        public string Name_Thumb { get; set; }
        public string CreatedBy { get; set; } = "";

        [CustomDisplayName("Album_Label_View")]
        //[CustomRequired]
        public int View_Album { get; set; }

        public HttpPostedFileBase ThumbFileBase { get; set; }
        public int? TotalRow { get; set; } = 0;
    }
}