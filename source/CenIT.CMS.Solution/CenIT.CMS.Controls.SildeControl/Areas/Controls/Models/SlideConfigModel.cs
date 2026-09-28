using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.SildeControl.Areas.Controls.Models
{
    public class SlideConfigModel : ConfigControlModel
    {
        public SlideConfigModel()
        {
            ListAlbums = new List<ListItem>();
            ListImages = new List<Media_PictureModel>();
        }

        [CustomDisplayName("Control_Title")]
        public string SlideTitle { get; set; } = "Thư viện ảnh";

        [CustomDisplayName("Control_Title_EN")]
        public string SlideTitleEN { get; set; } = "Image library";

        //[JsonProperty("AlbumId")]
        [CustomDisplayName("MediaAlbum_Title")]
        [CustomRequired]
        public int? AlbumId { get; set; }

        [CustomDisplayName("Slide_IsShowTitle")]
        public bool IsShowTitle { get; set; } = false;

        [CustomDisplayName("Slide_Height")]
        public int? MaxHeight { get; set; } = 400;

        [JsonIgnore]
        public Media_AlbumModel SelectedAlbum { get; set; }

        [JsonIgnore]
        public List<ListItem> ListAlbums { get; set; }

        [JsonIgnore]
        public List<Media_PictureModel> ListImages { get; set; }

        //[JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        //[JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}