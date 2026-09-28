using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Xml.Linq;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Languages
{
    public class LanguageXmlService
    {
        private static string XmlPath =>
         HostingEnvironment.MapPath("~/Lang/language.xml");

        private static readonly object _lock = new object();

        private XDocument LoadXml()
        {
            return XDocument.Load(XmlPath);
        }

        // READ
        public List<LanguageText> GetAll(string search = null)
        {
            var doc = LoadXml();

            var query = doc.Descendants("text")
                .Select(x => new LanguageText
                {
                    Key = x.Attribute("key")?.Value,
                    Vi = x.Element("vi")?.Value,
                    En = x.Element("en")?.Value
                });

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    (x.Key != null && x.Key.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (x.Vi != null && x.Vi.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (x.En != null && x.En.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                );
            }

            return query.ToList();
        }


        private void SaveXml(XDocument doc)
        {
            doc.Save(XmlPath);
        }

        public bool ExistsKey(string key)
        {
            var doc = LoadXml();

            return doc.Descendants("text")
                .Any(x => string.Equals(
                    x.Attribute("key")?.Value,
                    key,
                    StringComparison.OrdinalIgnoreCase));
        }

        public int Add(LanguageText model)
        {
            lock (_lock)
            {
                var doc = LoadXml();

                bool exists = doc.Descendants("text")
                    .Any(x => string.Equals(
                        x.Attribute("key")?.Value,
                        model.Key,
                        StringComparison.OrdinalIgnoreCase));

                if (exists)
                    return 0;

                doc.Root.Add(
                    new XElement("text",
                        new XAttribute("key", model.Key),
                        new XElement("vi", model.Vi),
                        new XElement("en", model.En)
                    )
                );

                SaveXml(doc);

                return 1;
            }
        }

        public int Update(LanguageText model)
        {
            lock (_lock)
            {
                var doc = LoadXml();

                var node = doc.Descendants("text")
                    .FirstOrDefault(x => x.Attribute("key")?.Value == model.Key);

                if (node != null)
                {
                    node.SetAttributeValue("key", model.Key);
                    node.Element("vi").Value = model.Vi;
                    node.Element("en").Value = model.En;
                    SaveXml(doc);
                }

                return 1;
            }
        }

        public int Delete(string key)
        {
            lock (_lock)
            {
                var doc = LoadXml();

                var node = doc.Descendants("text")
                    .FirstOrDefault(x => x.Attribute("key")?.Value == key);

                node?.Remove();
                SaveXml(doc);

                return 1;
            }
        }
    }
}