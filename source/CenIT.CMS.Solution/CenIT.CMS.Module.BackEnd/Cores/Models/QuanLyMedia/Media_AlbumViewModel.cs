using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Cores.Models
{
    public class Media_AlbumViewModel
    {
        public int Album_ID { get; set; }

        public List<Media_AlbumModel> ListAlbum { get; set; }
    }
}