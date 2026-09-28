using System.Collections.Generic;
using System.Xml.Serialization;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    class XmlNamespaceBuilder : IXmlNamespaceBuilder
    {
        private readonly IDictionary<string, string> _prefixList;

        public XmlNamespaceBuilder()
        {
            _prefixList = new Dictionary<string, string>
            {
                { XmlNamespaces.SITEMAP, XmlNamespaces.SITEMAP_PREFIX },
                { XmlNamespaces.IMAGE, XmlNamespaces.IMAGE_PREFIX },
                { XmlNamespaces.NEWS, XmlNamespaces.NEWS_PREFIX},
                { XmlNamespaces.VIDEO, XmlNamespaces.VIDEO_PREFIX},
                { XmlNamespaces.XHTML, XmlNamespaces.XHTML_PREFIX}
            };
        }

        public XmlSerializerNamespaces Create(IEnumerable<string> namespaces)
        {
            XmlSerializerNamespaces result = new XmlSerializerNamespaces();
            result.Add(XmlNamespaces.SITEMAP_PREFIX, XmlNamespaces.SITEMAP);

            foreach (var ns in namespaces)
            {
                string prefix;
                if (_prefixList.TryGetValue(ns, out prefix))
                {
                    result.Add(prefix, ns);
                }
            }

            return result;
        }
    }
}