using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.TheLoaiTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DetailNewsController : AppController
    {
        private readonly QTTBChuyenMucCache _chuyenMucCache;
        private readonly QTTBTacGiaCache _tacGiaCache;
        private readonly QTTBQuanLyTagCache _tagCache;
        private readonly TheLoaiTinBaiCache _theLoaiCache;
        private readonly QTTBNewsCache _newsCache;
        private readonly string _newsFolderPath = ConfigurationManager.AppSettings["Image_News_Path"]; //     /Contents/imgs/news
        private readonly string _newsFolderRecordsPath = ConfigurationManager.AppSettings["Record_News_Path"]; // /Contents/records/
        private readonly string _extensionTinBai = (ConfigurationManager.AppSettings["ExtensionTinBai"] ?? ".pdf,.txt,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.zip,.rar,.jpg,.jpeg,.png,.gif,.mp3").ToLower();

        public DetailNewsController()
        {
            _chuyenMucCache = new QTTBChuyenMucCache();
            _tacGiaCache = new QTTBTacGiaCache();
            _tagCache = new QTTBQuanLyTagCache();
            _newsCache = new QTTBNewsCache();
            _theLoaiCache = new TheLoaiTinBaiCache();
        }

        // GET: BackEnd/DetailNews
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index(string catID, int id)
        {
            // tạo sẵn cái thư mục ảnh hôm nay nêú chưa có 
            var albumCode = DateTime.Now.ToString("yyyyMM");
            var absoluteAlbumFolderPath = HostingEnvironment.MapPath(_newsFolderPath);
            absoluteAlbumFolderPath = Path.Combine(absoluteAlbumFolderPath, albumCode);
            if (!Directory.Exists(absoluteAlbumFolderPath)) Directory.CreateDirectory(absoluteAlbumFolderPath);
            // -------------------------------------------

            var news = new QTTBNewsModel();
            news.FileDinhKem_Extensions = _extensionTinBai;

            if (id == 0)
            {
                news.ID = id;
                news.CatID = catID;
                news.ScheduleDate = DateTime.Now;
                news.ToiUuAnhDaiDien = true;
                news.UniqueKey = EString.RandomStringNumber(10) + DateTime.Now.ToUniversalTime().ToString("MMddyyyyhhmmssffftt");
                ViewBag.Title = string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Add"), AppProcessor.Messagor.GetMessage("Title_BaiViet"));
            }
            else
            {
                news = _newsCache.GetById(id);
                var tagsTemp = new List<string>();
                foreach (var tag in news.Tags)
                {
                    tagsTemp.Add(tag.ToString());
                }
                news.SelectedTagIds = tagsTemp;
                news.HeadlineKhongDau = EString.ConvertToUnSign(news.Headline.Replace(" ", "-"));
                ViewBag.Title = string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Edit"), AppProcessor.Messagor.GetMessage("Title_BaiViet"));
            }
            news.ListChuyenMucs = _chuyenMucCache.GetAll();
            news.ListTacGias = _tacGiaCache.TacGiaIsNotLock();
            news.ListTags = _tagCache.GetAll();
            news.ListTheLoaiTinBais = _theLoaiCache.GetAll();

            // kiem tra bai viet do co audio chua
            string hasRecord = "";
            var hostRercodsPath = HostingEnvironment.MapPath(@"/Contents/records");
            var fileRercod = Path.Combine(hostRercodsPath, news.UniqueKey + ".mp3");
            if (System.IO.File.Exists(fileRercod))
            {
                hasRecord = Path.Combine(_newsFolderRecordsPath, news.UniqueKey + ".mp3");
            }
            ViewBag.HasRecord = hasRecord;
            return View(news);
        }
    }
}