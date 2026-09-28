using System.Collections.Generic;
using System.Xml.Serialization;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls
{
    [XmlRoot("slides")]
    public class SlideShowModel
    {
        [XmlElement("slide")]
        public List<SlideModel> ListSlides { get; set; }
    }

    public class SlideModel
    {
        [XmlAttribute("img")]
        public string Image { get; set; }

        [XmlIgnore]
        public int Ordinal { get; set; } = 1;

        [XmlIgnore]
        public int ViewIndex { get; set; } = 1;

        [XmlIgnore]
        public string FileName { get; set; }
    }
}