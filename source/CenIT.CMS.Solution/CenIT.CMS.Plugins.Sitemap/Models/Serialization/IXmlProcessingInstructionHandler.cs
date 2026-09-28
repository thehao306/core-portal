using System.Xml;
using CenIT.CMS.Plugins.Sitemap.Models.StyleSheets;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    interface IXmlProcessingInstructionHandler
    {
        void AddStyleSheets(XmlWriter xmlWriter, IHasStyleSheets model);
    }
}