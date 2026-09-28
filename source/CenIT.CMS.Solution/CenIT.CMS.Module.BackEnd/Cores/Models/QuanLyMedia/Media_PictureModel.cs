using System;
using System.Collections.Generic;
using System.Configuration;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models
{
    public class Media_PictureModel : BaseModel
    {
        public int Picture_ID { get; set; }

        [CustomDisplayName("MediaAlbum")]
        [CustomRequired]
        public int Album_ID { get; set; }

        [CustomRequired]
        public string PathURL { get; set; }

        [CustomDisplayName("TitlePicture")]
        [CustomRequired]
        public string TitlePicture { get; set; }

        [CustomDisplayName("FileName")]
        [CustomRequired]
        public string FileName { get; set; }

        public DateTime DateUpdated { get; set; }
        public int CountView { get; set; }
        public string Album_Name { get; set; }

        // bonus
        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg");

        public List<Media_AlbumModel> ListAlbum { get; set; }
    }
}