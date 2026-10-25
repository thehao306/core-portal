using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace CenIT.CMS.Core.Models
{
    [XmlRoot("controls")]
    [Serializable]
    public class ControlSettings
    {
        [XmlElement(ElementName = "control")]
        public List<ControlSetting> Controls { get; set; }
    }

    [XmlRoot("ControlSetting")]
    [Serializable]
    public class ControlSetting
    {
        [XmlAttribute("key")]
        public string ControlKey { get; set; }

        [XmlAttribute("controller")]
        public string MainController { get; set; }

        [XmlAttribute("name")]
        public string ControlName { get; set; }

        [XmlAttribute("desc")]
        public string ControlDesc { get; set; }

        [XmlAttribute("actionConfig")]
        public string ActionConfig { get; set; }

        [XmlAttribute("width-modal-config")] public string WithModalConfig { get; set; } = "860";

        [XmlIgnore] public int Width { get; set; } = 12;

        [XmlIgnore]
        public Guid? ControlId { get; set; }

        [XmlIgnore]
        public Guid? PanelId { get; set; }

        // [P1 CORE-01] Mở rộng thuộc tính Module theo mô hình DNN
        [XmlIgnore]
        public string ControlTitle { get; set; }

        [XmlIgnore]
        public string ContainerSrc { get; set; }

        [XmlIgnore]
        public string ViewTemplate { get; set; }

        [XmlIgnore]
        public bool DisplayOnAllPages { get; set; }

        [XmlIgnore]
        public string CustomCssClass { get; set; }

        [XmlIgnore]
        public int CacheDuration { get; set; } = 60;
    }
}
