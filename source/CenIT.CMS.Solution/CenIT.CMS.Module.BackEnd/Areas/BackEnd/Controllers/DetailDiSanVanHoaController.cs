using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.TheLoaiTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DetailDiSanVanHoaController : AppController
    {
        private readonly QTTBChuyenMucCache _chuyenMucCache;
        private readonly QTTBTacGiaCache _tacGiaCache;
        private readonly QTTBQuanLyTagCache _tagCache;
        private readonly TheLoaiTinBaiCache _theLoaiCache;
        private readonly Cate_CapDiTichCache _capDiTichCache;
        private readonly Cate_DiaBanCache _diaBanCache;
        private readonly string _newsFolderPath = ConfigurationManager.AppSettings["Image_News_Path"]; //     /Contents/imgs/news
        private readonly string _newsFolderRecordsPath = ConfigurationManager.AppSettings["Record_News_Path"]; // /Contents/records/
        private readonly string catIDDSVH = ConfigurationManager.AppSettings["CM_DSVH_ID"] ?? "di-san-van-hoa";
        private readonly DSVH_DiSanVanHoaCache _dsvhCache;
        private readonly Cate_LoaiHinhDiTichCache _cate_LoaiHinhDiTichCache;
        private readonly Media_AlbumCache _media_AlbumCache;
        public DetailDiSanVanHoaController()
        {
            _chuyenMucCache = new QTTBChuyenMucCache();
            _tacGiaCache = new QTTBTacGiaCache();
            _tagCache = new QTTBQuanLyTagCache();
            _dsvhCache = new DSVH_DiSanVanHoaCache();
            _theLoaiCache = new TheLoaiTinBaiCache();
            _capDiTichCache = new Cate_CapDiTichCache();
            _diaBanCache = new Cate_DiaBanCache();
            _cate_LoaiHinhDiTichCache = new Cate_LoaiHinhDiTichCache();
            _media_AlbumCache = new Media_AlbumCache();
        }

        // GET: BackEnd/DetailDiSanVanHoa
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

            var newNews = new DSVH_DiSanVanHoaModel();
            if (id == 0)
            {
                newNews.ID = id;
                newNews.CatID = catIDDSVH;
                newNews.ScheduleDate = DateTime.Now;
                newNews.ToiUuAnhDaiDien = true;
                newNews.UniqueKey = EString.RandomStringNumber(10) + DateTime.Now.ToUniversalTime().ToString("MMddyyyyhhmmssffftt");
                ViewBag.Title = string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Add"), AppProcessor.Messagor.GetMessage("Title_DiSanVanHoa"));
            }
            else
            {
                newNews = _dsvhCache.GetById(id);
                var tagsTemp = new List<string>();
                foreach(var tag in newNews.Tags)
                {
                    tagsTemp.Add(tag.ToString());
                }
                newNews.SelectedTagIds = tagsTemp;
                newNews.HeadlineKhongDau = EString.ConvertToUnSign(newNews.Headline.Replace(" ", "-"));
                ViewBag.Title = string.Format(AppProcessor.Messagor.GetMessage("Modal_Title_Edit"), AppProcessor.Messagor.GetMessage("Title_DiSanVanHoa"));
            }
            newNews.ListChuyenMucs = _chuyenMucCache.GetAll();
            newNews.ListTacGias = _tacGiaCache.TacGiaIsNotLock();
            newNews.ListTags = _tagCache.GetAll();
            newNews.ListTheLoaiTinBais = _theLoaiCache.GetAll();
            newNews.ListCapDiTichs = _capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();
            newNews.ListDiaBans = _diaBanCache.GetAll().Where(x => x.HienThi == true).ToList();
            newNews.ListLoaiDiTichs = _cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();
            newNews.Albums = _media_AlbumCache.GetAllAlbums();

            // kiem tra bai viet do co audio chua
            string hasRecord = "";
            var hostRercodsPath = HostingEnvironment.MapPath(@"/Contents/records");
            var fileRercod = Path.Combine(hostRercodsPath, newNews.UniqueKey + ".mp3");
            if (System.IO.File.Exists(fileRercod))
            {
                hasRecord = Path.Combine(_newsFolderRecordsPath, newNews.UniqueKey + ".mp3");
            }
            ViewBag.HasRecord = hasRecord;
            return View(newNews);
        }
    }
}