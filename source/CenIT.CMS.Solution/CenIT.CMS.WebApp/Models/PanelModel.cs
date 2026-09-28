using System;
using TSFramework.App.Attributes;

namespace CenIT.CMS.WebApp.Models
{
    public class PanelModel
    {
        [CustomRequired]
        public Guid? PageId { get; set; }
        public Guid? PanelId { get; set; }
        public int? Width { get; set; } = 12;
    }
}