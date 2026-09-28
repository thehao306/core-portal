using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using CenIT.CMS.Plugins.Sitemap.Models.StyleSheets;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    class XmlSerializer : IXmlSerializer
    {
        private readonly IXmlNamespaceBuilder _xmlNamespaceBuilder;
        private readonly XmlProcessingInstructionHandler _xmlProcessingInstructionHandler;

        public XmlSerializer()
        {
            _xmlNamespaceBuilder = new XmlNamespaceBuilder();
            _xmlProcessingInstructionHandler = new XmlProcessingInstructionHandler();
        }

        public string Serialize<T>(T data)
        {
            StringWriter stringWriter = new StringWriterWithEncoding(Encoding.UTF8);
            SerializeToStream(data, settings => XmlWriter.Create(stringWriter, settings));
            return stringWriter.ToString();
        }

        public void SerializeToStream<T>(T data, Stream stream)
        {
            SerializeToStream(data, settings => XmlWriter.Create(stream, settings));
        }

        private void SerializeToStream<T>(T data, Func<XmlWriterSettings, XmlWriter> createXmlWriter)
        {
            IXmlNamespaceProvider namespaceProvider = data as IXmlNamespaceProvider;
            IEnumerable<string> namespaces = namespaceProvider != null ? namespaceProvider.GetNamespaces() : Enumerable.Empty<string>();
            XmlSerializerNamespaces xmlSerializerNamespaces = _xmlNamespaceBuilder.Create(namespaces);

            var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T));

            XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8,
                NamespaceHandling = NamespaceHandling.OmitDuplicates
            };

            using (XmlWriter writer = createXmlWriter(xmlWriterSettings))
            {
                if (data is IHasStyleSheets)
                {
                    _xmlProcessingInstructionHandler.AddStyleSheets(writer, data as IHasStyleSheets);
                }

                xmlSerializer.Serialize(writer, data, xmlSerializerNamespaces);
            }
        }
    }
}