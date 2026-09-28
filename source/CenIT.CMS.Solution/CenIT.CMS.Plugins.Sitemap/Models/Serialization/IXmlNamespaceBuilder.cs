using System.Collections.Generic;
using System.Xml.Serialization;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    interface IXmlNamespaceBuilder
    {
        XmlSerializerNamespaces Create(IEnumerable<string> namespaces);
    }
}