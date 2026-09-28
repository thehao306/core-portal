using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Models;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class InfographicController : AppController
    {

        private readonly QTTBChuyenMucCache _cateCl;
        private readonly QTTBNewsCache _newCl;
        private readonly QTTBNewsRelatedCache _newsRelatedCache;
        private readonly QTTBQuanLyTagCache _tagCl;
        private readonly SysConfigCache _sysConfigCache;

        public InfographicController()
        {
            _cateCl = new QTTBChuyenMucCache();
            _newCl = new QTTBNewsCache();
            _newsRelatedCache = new QTTBNewsRelatedCache();
            _tagCl = new QTTBQuanLyTagCache();
            _sysConfigCache = new SysConfigCache();
        }

        // GET: Infographic
        //https://site-demo.cenit.vn/Infographic/khai-mac-dien-dan-dong-a-lan-thu-20-12616
        /// <summary>
        /// Thông tin page Infographic
        /// </summary>
        /// <param name="id">khai-mac-dien-dan-dong-a-lan-thu-20-12616</param>
        /// <returns></returns>
        public ActionResult Index(string id)
        {
            var sArticleInfo = EString.GetValueFromStringBaseOnTemplate("(.*?)", id)?[0];
            var sptInfos = sArticleInfo.Split('-');
            var articleId = int.Parse(sptInfos[sptInfos.Length - 1]);
            var articleModel = _newCl.GetById(articleId);

            if (articleModel == null || articleModel.StatusType != 1 || articleModel.ScheduleDate > DateTime.Now)
            {
                return RedirectToAction("NotFound", "Error");
            }
            if (articleModel.Infographic == false)
            {
                string articleString = EString.ConvertToUnSign(articleModel.Headline.Replace(" ", "-")) + "-" + articleModel.ID;
                return RedirectToAction("Index", "Article", new { cate = articleModel.CatID, article = articleString });
            }

            articleModel.CatName = _cateCl.GetById(articleModel.CatID)?.CatName;
            // add 1 view
            _newCl.UpdateTotalView(articleModel);

            ViewBag.Title = articleModel.Headline;

            TempData["StyleLandingPage"] = _sysConfigCache.GetViaKey("StyleLandingPage").ConfigValue;

            #region Infor Meta
            string anhDaiDien;
            if (articleModel.ImageFbUrl.Length == 0)
            {
                if (articleModel.ImageUrl.Length == 0)
                {
                    anhDaiDien = "/Contents/Base/imgs/codang.png";
                }
                else
                {
                    anhDaiDien = articleModel.ImageUrl;
                }
            }
            else
            {
                anhDaiDien = articleModel.ImageFbUrl;
            }

            TempData["PageType"] = "article";
            TempData["PageTitle"] = articleModel.Headline;
            TempData["Description"] = articleModel.Description;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = 800;
            TempData["ImageWidth"] = 354;
            #endregion

            return View(articleModel);
        }
    }
}