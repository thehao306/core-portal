using System.Collections.Generic;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    interface IXmlNamespaceProvider
    {
        /// <summary>
        /// Gets the XML namespaces.
        /// Exposed for XML serializer.
        /// </summary>
        IEnumerable<string> GetNamespaces();
    }
}