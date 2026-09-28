using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia
{
    public class PictureTreeExportModel
    {
        [JsonProperty(Order = int.MinValue)]
        public string Ten_Du_Lieu { get; set; } = "ExportPicture";
        public List<Media_AlbumExportModel> Albums { get; set; } = new List<Media_AlbumExportModel>();
        public List<Media_PictureExportModel> Pictures { get; set; } = new List<Media_PictureExportModel>();
    }

    public class VideoTreeExportModel
    {
        [JsonProperty(Order = int.MinValue)]
        public string Ten_Du_Lieu { get; set; } = "ExportVideo";
        public List<Media_AlbumExportModel> Albums { get; set; } = new List<Media_AlbumExportModel>();
        public List<Media_VideoExportModel> Videos { get; set; } = new List<Media_VideoExportModel>();
    }

    public class Media_AlbumExportModel
    {
        //public int Album_ID { get; set; } = 0; // giữ lại để chứa Id mới
        public string Album_Code { get; set; }
        public string URL_Thumb { get; set; }
        public string Album_Name { get; set; }
        public int View_Album { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string AlbumKey { get; set; }
    }

    public class Media_PictureExportModel
    {
        //public int Picture_ID { get; set; }
        public string AlbumKey { get; set; } // public int Album_ID { get; set; }
        public string PathURL { get; set; }
        public string TitlePicture { get; set; }
        public string FileName { get; set; }
        public string UserCreated { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime DateUpdated { get; set; }
        public int CountView { get; set; }
        public string PictureKey { get; set; }
    }

    public class Media_VideoExportModel
    {
        //public int Video_ID { get; set; }
        public string AlbumKey { get; set; } // public int Album_ID { get; set; }
        public string PathURL { get; set; }
        public string TitleVideo { get; set; }
        public string FileName { get; set; }
        public string ThumbVideo { get; set; }
        public string UserCreated { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime DateUpdated { get; set; }
        public int CountView { get; set; }
        public bool IsSaveLocal { get; set; }
        public string VideoKey { get; set; }
    }

    public class ExportPictureSearchModel
    {
        public DateTime DateStart { get; set; } = DateTime.Today;
        public DateTime DateEnd { get; set; } = DateTime.Today;
    }

    public class ImportPictureViewModel
    {
        public HttpPostedFileBase FileDataImport { get; set; }
    }

    public class ExportVideoSearchModel
    {
        public DateTime DateStart { get; set; } = DateTime.Today;
        public DateTime DateEnd { get; set; } = DateTime.Today;
    }

    public class ImportVideoViewModel
    {
        public HttpPostedFileBase FileDataImport { get; set; }
    }

}