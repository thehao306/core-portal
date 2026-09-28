using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Plugins.Sitemap.Models;
using CenIT.CMS.Plugins.Sitemap.Models.Images;
using CenIT.CMS.Plugins.Sitemap.Models.StyleSheets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class SitemapController : AppController
    {
        private readonly ISitemapProvider _sitemapProvider;
        private readonly QTTBNewsCache _newsCl;

        public SitemapController()
        {
            _sitemapProvider = new SitemapProvider();
            _newsCl = new QTTBNewsCache();
        }

        // GET: Sitemap
        /// <summary>
        /// Create Data Sitemap: thường là gộp theo năm 2022.xml, 2023.xml
        /// </summary>
        /// <param name="id">{id}.xml</param>
        /// <returns></returns>
        public ActionResult Index(string id = null)
        {
            if (string.IsNullOrEmpty(id))
            {
                var lstYears = _newsCl.GetYear();
                var sitemapIndexModel = new SitemapIndexModel(lstYears.Select(y =>
                    new SitemapIndexNode($"{Request.Url.GetLeftPart(UriPartial.Authority)}/{y.Year}.xml")).ToList());

                //if (Request.Browser.Win32)
                //{
                //    sitemapIndexModel.StyleSheets = new List<XmlStyleSheet>
                //    {
                //        new XmlStyleSheet("/Contents/Sitemap/Sitemap.xsl")
                //    };
                //    return _sitemapProvider.CreateSitemapIndex(sitemapIndexModel);
                //}
                sitemapIndexModel.StyleSheets = new List<XmlStyleSheet>
                {
                    new XmlStyleSheet("/Contents/Sitemap/Sitemap.xsl")
                };
                return _sitemapProvider.CreateSitemapIndex(sitemapIndexModel);
            }

            var onYear = int.Parse(id);
            var lstNews = _newsCl.GetNews_ByYear(onYear);
            var lstSidemapNodes = new List<SitemapNode>();
            var lstImgs = new List<string>();

            lstNews.ForEach(n =>
            {
                if (!string.IsNullOrEmpty(n.Content))
                {
                    lstImgs = GetImagesInHTMLString(n.Content);
                }
                DateTime UpdatedTime = n.ModifyDate ?? n.CreatedDate ?? DateTime.Now;
                DateTime today = DateTime.Now;
                lstSidemapNodes.Add(new SitemapNode
                {
                    Url = $"{Request.Url.GetLeftPart(UriPartial.Authority)}/tin-bai/{n.CatID}/{EString.ConvertToUnSign(n.Headline.Replace(" ", "-"))}-{n.ID}",
                    LastModificationDate = UpdatedTime.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'"),
                    Images = lstImgs.Select(img => new SitemapImage
                    {
                        Title = Path.GetFileNameWithoutExtension(img),
                        //Url = img.IndexOf("https://", StringComparison.Ordinal) == 0 ? img : $"{Request.Url.GetLeftPart(UriPartial.Authority)}{img}"
                        Url = img.IndexOf("http", StringComparison.Ordinal) == 0 ? img : $"{Request.Url.GetLeftPart(UriPartial.Authority)}{img}" // cả http và https
                    }).ToList()
                });
            });
            var sitemapModel = new SitemapModel(lstSidemapNodes);
            //if (Request.Browser.Win32)
            //{
            //    sitemapModel.StyleSheets = new List<XmlStyleSheet>
            //    {
            //        new XmlStyleSheet("/Contents/Sitemap/SitemapDetail.xsl")
            //    };
            //    return _sitemapProvider.CreateSitemap(sitemapModel);
            //}
            sitemapModel.StyleSheets = new List<XmlStyleSheet>
            {
                new XmlStyleSheet("/Contents/Sitemap/SitemapDetail.xsl")
            };
            return _sitemapProvider.CreateSitemap(sitemapModel);
        }

        private List<string> GetImagesInHTMLString(string htmlString)
        {
            List<string> images = new List<string>();
            string pattern = @"<(img)\b[^>]*>";

            Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase);
            MatchCollection matches = rgx.Matches(htmlString);

            for (int i = 0, l = matches.Count; i < l; i++)
            {
                images.Add(Regex.Match(matches[i].Value, "<img.+?src=[\"'](.+?)[\"'].*?>", RegexOptions.IgnoreCase).Groups[1].Value);
            }

            return images;
        }
    }
}