using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Gallery
{
    public class Photo_AlbumModel
    {
        public int Album_ID { get; set; }
        public string Album_Name { get; set; }
        public string URL_Thumb { get; set; }
        public int View_Album { get; set; }
        public string FullName { get; set; }

    }

    public class Album_DetailModel
    {
        public Photo_AlbumModel Infor { get; set; }
        public List<Media_PictureModel> Pictures { get; set; }
    }

    public class Photo_DetailModel
    {
        public Media_PictureModel Photo_Detail { get; set; }
        public List<Media_PictureModel> Pictures { get; set; }
    }

}