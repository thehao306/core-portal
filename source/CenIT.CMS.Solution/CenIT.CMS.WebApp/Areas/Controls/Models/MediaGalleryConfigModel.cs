using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class MediaGalleryConfigModel : IMultiPortalControlConfig
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string Title { get; set; } = "Thư Viện Media";
        public string MediaType { get; set; } = "Photo"; // Photo, Video
        public string ViewTemplate { get; set; } = "PhotoGrid"; // PhotoGrid, VideoPlayer, Slider
        public int PageSize { get; set; } = 8;

        // Cấu hình áp dụng cho 1 hoặc nhiều Portal (Mục 6)
        public int PortalScopeMode { get; set; } = 0;
        public string TargetPortalIds { get; set; } = "0";

        public List<Photo_AlbumModel> ListAlbums { get; set; } = new List<Photo_AlbumModel>();
        public List<QLMVideoModel> ListVideos { get; set; } = new List<QLMVideoModel>();
    }
}
