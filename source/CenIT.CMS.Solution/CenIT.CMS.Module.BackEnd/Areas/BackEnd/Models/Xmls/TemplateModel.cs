using System.Xml.Serialization;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls
{
    [XmlRoot("template")]
    public class TemplateModel
    {
        [XmlElement("color")]
        public string MainColor { get; set; }
    }
}