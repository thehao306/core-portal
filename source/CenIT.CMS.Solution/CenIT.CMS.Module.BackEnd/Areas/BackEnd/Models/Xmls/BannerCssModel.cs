using System.Collections.Generic;
using System.Configuration;
using System.Xml.Serialization;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls
{
    [XmlRoot("CssBanners")]
    public class BannerCssViewModel
    {
        [XmlElement("CssFile")]
        public List<BannerCssModel> ListBannerCss = new List<BannerCssModel>();

        [XmlIgnore]
        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionBannerCss"] ?? ".css");

    }

    public class BannerCssModel
    {
        [XmlAttribute("filename")]
        public string FileName { get; set; }

        [XmlAttribute("apply")]
        public bool Apply { get; set; } = false;
    }
}