using System;
using System.Web.Mvc;
using CenIT.CMS.Plugins.Sitemap.Models.Routing;

namespace CenIT.CMS.Plugins.Sitemap.Models
{
    /// <inheritDoc/>
    public class SitemapProvider : ISitemapProvider
    {
        private readonly IBaseUrlProvider _baseUrlProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="SitemapProvider"/> class.
        /// </summary>
        public SitemapProvider()
        {
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="SitemapProvider"/> class.
        /// </summary>
        public SitemapProvider(IBaseUrlProvider baseUrlProvider)
        {
            _baseUrlProvider = baseUrlProvider;
        }


        /// <inheritDoc/>
        public ActionResult CreateSitemap(SitemapModel sitemapModel)
        {
            if (sitemapModel == null)
            {
                throw new ArgumentNullException(nameof(sitemapModel));
            }

            return new XmlResult<SitemapModel>(sitemapModel, _baseUrlProvider);
        }


        /// <inheritDoc/>
        public ActionResult CreateSitemapIndex(SitemapIndexModel sitemapIndexModel)
        {
            if (sitemapIndexModel == null)
            {
                throw new ArgumentNullException(nameof(sitemapIndexModel));
            }

            return new XmlResult<SitemapIndexModel>(sitemapIndexModel, _baseUrlProvider);
        }
    }
}