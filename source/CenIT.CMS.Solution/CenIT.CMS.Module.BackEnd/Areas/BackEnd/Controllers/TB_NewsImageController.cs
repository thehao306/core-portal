using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Web.Hosting;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using HtmlAgilityPack;
using System.Text.RegularExpressions;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TB_NewsImageController : AppController
    {
        private readonly string _imageNewsPath = ConfigurationManager.AppSettings["Image_News_Path"]; //     /Contents/imgs/news
        private readonly QTTBNewsCache _newsCache = new QTTBNewsCache();

        /// <summary>
        /// popup lấy danh sách hình trong nội dung tin bài
        /// </summary>
        /// <param name="controlId">control sẽ nhận URL hình</param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult ChoiceImages(string controlId)
        {
            QTTBNewsImageViewModel model = new QTTBNewsImageViewModel
            {
                ControlID = controlId
            };
            return PartialView("_ChoiceImages", model);
        }

        /// <summary>
        /// lấy danh sách hình trong nội dung tin bài
        /// </summary>
        /// <param name="newsModel"></param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult GetByContent(QTTBNewsModel newsModel)
        {
            var draw = Request.Form.GetValues("draw")?[0];

            // tạo ds hình đưa vào data
            var data = new List<QTTBNewsImageModel>();

            string imageInContentKey = "(//img)[{0}]"; //_sysConfigCache.GetViaKey("image_in_content").ConfigValue;
            // đếm ảnh trong nội dung
            int slAnh = CountImage(newsModel.Content);
            var docContent = new HtmlDocument();
            if (!string.IsNullOrEmpty(newsModel.Content))
            {
                docContent.LoadHtml(newsModel.Content);
            }

            // đọc danh sách hình trong nội dung
            for (int i = 1; i <= slAnh; i++)
            {
                string key = String.Format(imageInContentKey, i);
                var fileUrl = docContent.DocumentNode.SelectSingleNode(key).Attributes["src"].Value;
                var fileName = Path.GetFileName(fileUrl);
                data.Add(new QTTBNewsImageModel
                {
                    NewsImageID = i,
                    ImageName = fileName,
                    ImageUrl = fileUrl,
                });
            }

            int total = data.Count;
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Đếm ảnh trong Html
        /// </summary>
        /// <returns></returns>
        private static int CountImage(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return 0;
            }
            var text = @"<img[^>]*>";
            Regex rg = new Regex(text);
            MatchCollection matchedImage = rg.Matches(str); // matchedImage will be number of images
            var sumImage = matchedImage.Count;
            return sumImage;
        }

        /// <summary>
        /// popup lấy danh sách hình trong thư mục ngày
        /// </summary>
        /// <param name="id">id tin bài</param>
        /// <param name="controlId">control sẽ nhận URL hình</param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult ListImages(int id, string controlId)
        {
            QTTBNewsModel news = _newsCache.GetById(id) ?? new QTTBNewsModel();
            QTTBNewsImageViewModel model = new QTTBNewsImageViewModel
            {
                ControlID = controlId,
                FolderName = news.CreatedDate.GetValueOrDefault().ToString("yyyyMMdd")
            };
            return PartialView("_ListImages", model);
        }

        /// <summary>
        /// lấy danh sách hình trong thư mục ngày
        /// </summary>
        /// <param name="folder"></param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpPost]
        public ActionResult Get(string folder = null)
        {
            var draw = Request.Form.GetValues("draw")?[0];

            // xử lý đường dẫn thư mục
            //folder = "20221214";
            if (string.IsNullOrEmpty(folder)) folder = DateTime.Today.ToString("yyyyMMdd");
            string pathFull = _imageNewsPath + "/" + folder + "/";
            string pahtAbsolute = HostingEnvironment.MapPath(pathFull);
            var data = new List<QTTBNewsImageModel>();
            int id = 1;
            // lấy hình lên từ folder
            string[] arrFile = Directory.GetFiles(pahtAbsolute);
            foreach (var fileAbsolute in arrFile)
            {
                data.Add(new QTTBNewsImageModel
                {
                    NewsImageID = id++,
                    ImageName = Path.GetFileName(fileAbsolute),
                    ImageUrl = pathFull + Path.GetFileName(fileAbsolute),
                });
            }
            int total = data.Count;
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

    }
}