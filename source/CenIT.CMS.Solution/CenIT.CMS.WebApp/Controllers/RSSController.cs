using System;
using System.Collections.Generic;
using System.IO;
using System.ServiceModel.Syndication;
using System.Text;
using System.Web.Mvc;
using System.Xml;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using TSFramework.Core.Utils;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.WebApp.Helper;
using System.Text.RegularExpressions;
using TSFramework.App.Processors;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class RSSController : AppController
    {
        private readonly QTTBRSSCache _rssCl;
        private readonly QTTBChuyenMucCache _chuyenMucCl;
        private readonly SysConfigCache _sysConfigCache;

        public RSSController()
        {
            PageKey = "rss";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("82075487-9FF7-40D0-ACEB-5627B96A1BC9"),
                Guid.Parse("2B3334B4-295E-42AA-8C4E-F8CB7A17E5C1")
            };
            _rssCl = new QTTBRSSCache();
            _chuyenMucCl = new QTTBChuyenMucCache();
            _sysConfigCache = new SysConfigCache();
        }

        public ActionResult Index()
        {
            var lstCates = new List<CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai.QTTBChuyenMucModel>();
            try
            {
                string rssDir = Server.MapPath("~/Contents/Rss");
                if (!Directory.Exists(rssDir))
                {
                    Directory.CreateDirectory(rssDir);
                }
                DirectoryInfo di = new DirectoryInfo(rssDir);
                FileInfo[] files = di.GetFiles();
                foreach (FileInfo file in files)
                {
                    try { file.Delete(); } catch { }
                }

                AppProcessor.Logger.Message("Rss get category public");
                lstCates = _chuyenMucCl.GetAllPublicRss(culture) ?? new List<CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai.QTTBChuyenMucModel>();

                AppProcessor.Logger.Message("generate rss xml");
                foreach (var cate in lstCates)
                {
                    try { RssFeed(cate); } catch { }
                }
            }
            catch (Exception ex)
            {
                AppProcessor.Logger.Message("RSS ERROR: " + ex.ToString());
            }

            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default")?.ConfigValue ?? "";
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_RSS_PageType")?.ConfigValue ?? "article";
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_RSS_PageTitle")?.ConfigValue ?? "RSS Feed";
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_RSS_Description")?.ConfigValue ?? "RSS Feed";
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_RSS_Keywords")?.ConfigValue ?? "RSS";
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight")?.ConfigValue ?? "600";
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth")?.ConfigValue ?? "800";
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright")?.ConfigValue ?? "Portal";
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID")?.ConfigValue ?? "";
            #endregion

            return View(lstCates);
        }

        public void RssFeed(QTTBChuyenMucModel chuyenmucdetail)
        {
            if (chuyenmucdetail == null || string.IsNullOrEmpty(chuyenmucdetail.CatID)) return;
            AppProcessor.Logger.Message("Rss get category public for category: " + chuyenmucdetail.CatName);
            var idCat = EString.RemoveSpecialCharacters(chuyenmucdetail.CatID);
            if (string.IsNullOrEmpty(idCat)) return;
            var description = "RSS";
            var siteTitle = chuyenmucdetail.CatView ?? chuyenmucdetail.CatName ?? "RSS Feed";
            var siteUrl = Request.Url.Scheme + "://" + Request.Url.Host + "/Contents/Rss/" + idCat + ".xml";

            List<SyndicationItem> items = new List<SyndicationItem>();
            var c = _rssCl.GetAllNews_byCategoryIdParennt(idCat) ?? new List<QTTBNewsModel>();
            foreach (var i in c)
            {
                if (i == null || string.IsNullOrEmpty(i.Headline)) continue;
                SyndicationItem item = new SyndicationItem
                {
                    Title = new TextSyndicationContent(i.Headline ?? ""),
                    Summary = new TextSyndicationContent(i.Description ?? ""),
                    PublishDate = i.ScheduleDate ?? DateTime.Now
                };
                item.Links.Add(new SyndicationLink(new Uri(Request.Url.Scheme + "://" + Request.Url.Host + "/tin-bai/" + idCat + "/" + EString.ConvertToUnSign(i.Headline.Replace(" ", "-")) + "-" + i.ID)));
                items.Add(item);
            }

            var feed = new SyndicationFeed(siteTitle, description, new Uri(siteUrl))
            {
                Items = items
            };

            string mainFile = Server.MapPath("~/Contents/Rss/" + idCat + ".xml");
            using (FileStream fs = new FileStream(mainFile, FileMode.Create))
            {
                using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                {
                    XmlWriterSettings xs = new XmlWriterSettings
                    {
                        Indent = true
                    };
                    using (XmlWriter xw = XmlWriter.Create(w, xs))
                    {
                        xw.WriteStartDocument();
                        Rss20FeedFormatter formatter = new Rss20FeedFormatter(feed);
                        formatter.WriteTo(xw);
                        xw.Close();
                    }
                }
            }

        }

    }
}