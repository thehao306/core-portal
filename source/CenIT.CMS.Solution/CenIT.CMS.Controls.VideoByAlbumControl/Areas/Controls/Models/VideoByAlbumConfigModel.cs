using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.VideoByAlbumControl.Areas.Controls.Models
{
    public class VideoByAlbumConfigModel : ConfigControlModel
    {
        public VideoByAlbumConfigModel()
        {
            ListVideoByAlbum = new List<SelectListItem>();
        }

        [CustomDisplayName("Control_Title")]
        public string ConTitle { get; set; } = "Thư viện video";

        [CustomDisplayName("Control_Title_EN")]
        public string ConTitleEN { get; set; } = "Video library";

        [CustomDisplayName("VideoByAlbum_AlbumID")]
        [JsonProperty("AlbumID")]
        [CustomRequired]
        public int? Album_ID { get; set; }

        [CustomDisplayName("VideoByAlbum_DisplayNumber")]
        [CustomRequired]
        public int DisplayNumber { get; set; } = 0; // Số video hiển thị

        [CustomDisplayName("Slide_Height")]
        public int? MaxHeight { get; set; } = 360;

        [JsonIgnore]
        public List<QLMVideoByAlbumModel> SelectedVideo { get; set; }

        [JsonIgnore]
        public List<SelectListItem> ListVideoByAlbum { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}