using System.IO;
using System.Text;

namespace CenIT.CMS.Plugins.Sitemap.Models.Serialization
{
    sealed class StringWriterWithEncoding : StringWriter
    {
        public StringWriterWithEncoding(Encoding encoding)
        {
            Encoding = encoding;
        }

        public override Encoding Encoding { get; }
    }
}