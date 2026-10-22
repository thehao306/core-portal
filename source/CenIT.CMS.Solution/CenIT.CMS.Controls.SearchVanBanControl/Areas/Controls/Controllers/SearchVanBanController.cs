using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class SearchVanBanController : AppController
    {
        private readonly VbVanBanCache _vanBanCache;
        private readonly VbLoaiVanBanCache _loaiVanBanCache;
        private readonly VbLinhVucCache _linhVucCache;
        private readonly VbNoiBanHanhCache _noiBanHanhCache;
        private readonly VbChuyenMucCache _chuyenMucCache;

        public SearchVanBanController()
        {
            _vanBanCache = new VbVanBanCache();
            _loaiVanBanCache = new VbLoaiVanBanCache();
            _linhVucCache = new VbLinhVucCache();
            _noiBanHanhCache = new VbNoiBanHanhCache();
            _chuyenMucCache = new VbChuyenMucCache();
        }
        public ActionResult Index(Guid? controlId = null)
        {
            var vanBanSearchModel = new VanBanSearchModel
            {
                ListLoaiVanBans = _loaiVanBanCache.GetAll(),
                ListNamPhatHanhs = _vanBanCache.GetAllNamPhatHanh(),
                ListLinhVucs = _linhVucCache.GetAll(),
                ListNoiBanHanhs = _noiBanHanhCache.GetAll(),
                ListChuyenMucs = _chuyenMucCache.GetAll()
            };
            return PartialView("Index", vanBanSearchModel);
        }

        [HttpPost]
        public ActionResult Reload(VanBanSearchModel model)
        {
            var vanBanSearchModel = new VanBanSearchModel
            {
                TuKhoa = "",
                ListLoaiVanBans = _loaiVanBanCache.GetAll(),
                ListNamPhatHanhs = _vanBanCache.GetAllNamPhatHanh(),
                ListLinhVucs = _linhVucCache.GetAll(),
                ListNoiBanHanhs = _noiBanHanhCache.GetAll(),
                ListChuyenMucs = _chuyenMucCache.GetAll()
            };
            return PartialView("_SearchView", vanBanSearchModel);
        }
    }
}