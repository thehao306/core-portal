using System.IO;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    interface IXmlSerializer
    {
        string Serialize<T>(T data);
        void SerializeToStream<T>(T data, Stream stream);
    }
}