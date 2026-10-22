using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class SearchDiSanVanHoaController : AppController
    {
        private readonly VbVanBanCache _vanBanCache;
        private readonly VbLoaiVanBanCache _loaiVanBanCache;
        private readonly VbLinhVucCache _linhVucCache;
        private readonly VbNoiBanHanhCache _noiBanHanhCache;
        private readonly Cate_LoaiHinhDiTichCache cate_LoaiHinhDiTichCache;
        private readonly Cate_CapDiTichCache capDiTichCache;
        private readonly Cate_DiaBanCache cate_DiaBanCache;

        public SearchDiSanVanHoaController()
        {
            cate_LoaiHinhDiTichCache = new Cate_LoaiHinhDiTichCache();
            capDiTichCache = new Cate_CapDiTichCache();
            cate_DiaBanCache = new Cate_DiaBanCache();
        }
        public ActionResult Index(Guid? controlId = null)
        {
            var diSanVanHoaSearchAllModel = new DSVH_DiSanVanHoaSearchAllModel
            {
                ListCapDiTichs = capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                ListDiaBans = cate_DiaBanCache.GetAll().Where(x => x.HienThi == true).ToList(),
                ListLoaiHinhDiTichs = cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList()
            };
            return PartialView("Index", diSanVanHoaSearchAllModel);
        }

        [HttpPost]
        public ActionResult Reload(VanBanSearchModel model)
        {
            var diSanVanHoaSearchAllModel = new DSVH_DiSanVanHoaSearchAllModel
            {
                TuKhoa = "",
                ListCapDiTichs = capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                ListDiaBans = cate_DiaBanCache.GetAll().Where(x => x.HienThi == true).ToList(),
                ListLoaiHinhDiTichs = cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList()
            };
            return PartialView("_SearchView", diSanVanHoaSearchAllModel);
        }
    }
}