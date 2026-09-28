using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongBao;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyThongBao;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Processors;
namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class ThongBaoController : AppController
    {
        // GET: ThongBao
        private readonly string _thongBaoTitle = AppProcessor.Messagor.GetMessage("QLTBThongBao_Title");
        private readonly string _taptinTitle = AppProcessor.Messagor.GetMessage("FileName");
        private readonly QLTBThongBaoCache _thongBaoCache;
        private readonly QLTBThongBaoFileCache _thongBaoFileCache;
        private readonly QLTBThongBaoBiz _thongBaoBiz;
        public ThongBaoController()
        {
            PageKey = "thong-bao";
            DefaultPanels = new List<Guid?> {
                Guid.Parse("12AA9EEF-9A4A-4A48-903F-9275F8E14001"),
                Guid.Parse("13409A7E-E53A-4235-8C28-11D626857D13")
            };
            _thongBaoCache = new QLTBThongBaoCache();
           
            _thongBaoFileCache = new QLTBThongBaoFileCache();

            _thongBaoBiz = new QLTBThongBaoBiz();
        }

        public ActionResult Index(string id)
        {
            ViewBag.Title = _thongBaoTitle;
            var data = new QLTBThongBaoViewModel();
           
            if (!string.IsNullOrEmpty(id))
            {
                var dataAll = _thongBaoBiz.GetByIDView(Int32.Parse(id));
                if (dataAll.Count>0) {
                    var ThongBaoIndex = dataAll[0];
                    var FileDinhKemTBIndex = _thongBaoFileCache.GetByIDThongBao(int.Parse(id));
                    //lay tat ca thong bao duoc kich hoat
                    dataAll.RemoveAll(x => x.ThongBaoId == Int32.Parse(id));
                    data.ThongBaoIndex = ThongBaoIndex;
                    data.FileDinhKemTBIndex = FileDinhKemTBIndex;
                    data.ThongBaoLienQUan = dataAll;
                }
            }
            else
            {
                //khong co id thi lay thong bao moi nhat
                var ThongBaoLienQUan = _thongBaoBiz.GetAll();
                if (ThongBaoLienQUan.Count > 0) {
                    data.ThongBaoIndex = ThongBaoLienQUan[0];
                    ThongBaoLienQUan.RemoveAll(x => x.ThongBaoId == data.ThongBaoIndex.ThongBaoId);
                    var FileDinhKemTBIndex = _thongBaoFileCache.GetByIDThongBao(data.ThongBaoIndex.ThongBaoId);
                    data.ThongBaoLienQUan = ThongBaoLienQUan;
                    data.FileDinhKemTBIndex = FileDinhKemTBIndex;
                }
            }
            return View(data);
        }

        public FileResult Download(int id)
        {
            var data = _thongBaoFileCache.GetById(id);
            //if (data != null)
            //{
            //    _vanBanCache.AddDownload(id);
            //}
            byte[] fileBytes = data?.NoiDung;
            var fileName = data?.TenFile;
            return File(fileBytes, data?.KieuFile, fileName);
        }
    }
}