using System;

namespace CenIT.CMS.Core.Models
{
    public abstract class ConfigControlModel
    {
        public int Ordinal { get; set; }
        public int Width { get; set; } = 6;
        public Guid? PanelId { get; set; }
        public Guid? ControlId { get; set; }
    }
}