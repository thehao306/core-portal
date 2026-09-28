using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia
{
    public class ListVideoByAlbumModel
    {
        public int Album_ID { get; set; }
        public int Video_ID { get; set; } = 0;
        public string Album_Name { get; set; }  
        public List<QLMVideoModel> listIndexView { get; set; } 
        public List<QLMVideoGetAllAlbumModel>listTagName { get; set; }

    }
}