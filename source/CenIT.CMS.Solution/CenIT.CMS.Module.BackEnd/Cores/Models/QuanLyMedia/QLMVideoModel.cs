using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia
{
    public class QLMVideoModel : BaseModel
    {
        public int? Video_ID { get; set; }
        [CustomDisplayName("Album_Label_Title")]
        //[CustomRequired]
        public int Album_ID { get; set; }

        //[CustomRequired]
        [CustomDisplayName("Video_Label_Title")]
        public string TitleVideo { get; set; }
        [CustomDisplayName("Video_Label")]
        public string PathURL { get; set; }
        [CustomDisplayName("Video_Label")]
        public string FileName { get; set; }
        //public string FileNameVideoView { get; set; }
        [CustomDisplayName("Video_Label")]
        public HttpPostedFileBase VideoFileBase { get; set; }
        public string UserCreated { get; set; }
        public DateTime? DateCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime? DateUpdated { get; set; }
        public int CountView { get; set; }

        //[CustomDisplayName("Video_Label_Image")]
        //public string Image { get; set; }

        [CustomDisplayName("Video_Label_Image")]
        public string ThumbVideo { get; set; }
        //public string ThumbVideoView { get; set; }

        [CustomDisplayName("Video_Label_Image")]
        public HttpPostedFileBase ImageFileBase { get; set; } // hình đại diện

        public List<Media_AlbumModel> List_Album = new List<Media_AlbumModel>();
        public bool IsSaveLocal { get; set; }
        public string DuongDanVideo { get; set; }

        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionVideo"] ?? ".mp4");
        public string ThumbExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg");
        public List<QLMVideoFrameModel> ListFrame = new List<QLMVideoFrameModel>();
    }

    public class QLMVideoByAlbumModel
    {
        public int Video_ID { get; set; }
        public int Album_ID { get; set; }
        public string Album_Name { get; set; }
        public string TitleVideo { get; set; }
        public string PathURL { get; set; }
        public string FileName { get; set; }
        public string ThumbVideo { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsSaveLocal { get; set; }
        public string DuongDanVideo { get; set; }
        public int CountView { get; set; }
        public int TotalRow { get; set; }
    }

    public class QLMVideoGetAllAlbumModel
    {
        public int Album_ID { get; set; }
        public string Album_Name { get; set; }
    }

    public class QLMVideoFrameModel
    {
        public string FileName { get; set; }
        public string TitleFrame { get; set; }      // đặt title khi tạo list
        public string LinkFrame { get; set; }       // /Contents/imgs/albums/20230322/abc.jpg
        public string PathURL { get; set; }         // /Contents/imgs/albums/20230322
    }
}