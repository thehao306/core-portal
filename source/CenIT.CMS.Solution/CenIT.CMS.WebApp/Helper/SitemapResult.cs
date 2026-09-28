using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;
using System.Xml;
using CenIT.CMS.WebApp.Models.SiteMap;

namespace CenIT.CMS.WebApp.Helper
{
    public class SitemapResult : ActionResult
    {
        private readonly IEnumerable<ISitemapItem> _items;
        private readonly ISitemapGenerator _generator;

        public SitemapResult(IEnumerable<ISitemapItem> items) : this(items, new SitemapGenerator())
        {
        }

        public SitemapResult(IEnumerable<ISitemapItem> items, ISitemapGenerator generator)
        {

            _items = items;
            _generator = generator;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            var response = context.HttpContext.Response;

            response.ContentType = "text/xml";
            response.ContentEncoding = Encoding.UTF8;

            using (var writer = new XmlTextWriter(response.Output))
            {
                writer.Formatting = Formatting.Indented;
                var sitemap = _generator.GenerateSiteMap(_items);

                sitemap.WriteTo(writer);
            }
        }
    }
}