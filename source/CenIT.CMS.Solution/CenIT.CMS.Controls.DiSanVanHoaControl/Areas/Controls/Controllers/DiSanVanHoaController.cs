using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.DiSanVanHoaControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using TSFramework.Core.Utils;
using System.Configuration;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class DiSanVanHoaController : AppController
    {
        private readonly SysControlConfigCache _configCache; 
        private readonly DSVH_DiSanVanHoaCache _newCache;
        private readonly Cate_CapDiTichCache _cate_capDiTichCache;
        private readonly Cate_DiaBanCache _cate_daiaBanCache;
        private readonly Cate_LoaiHinhDiTichCache _cate_LoaiHinhDiTichCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public DiSanVanHoaController()
        {
            _configCache = new SysControlConfigCache();
            _cate_capDiTichCache = new Cate_CapDiTichCache();
            _cate_daiaBanCache = new Cate_DiaBanCache();
            _cate_LoaiHinhDiTichCache = new Cate_LoaiHinhDiTichCache();
            _newCache = new DSVH_DiSanVanHoaCache();
        }

        // GET: Controls/NewByCat
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (DiSanVanHoaConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<DiSanVanHoaConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new DiSanVanHoaConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            var SelectedNew = _newCache.GetNewsByCapDiTich(currentConfigNew.CapDiTich_ID, currentConfigNew.DiaBan_ID, currentConfigNew.LoaiDiSanVH_ID, culture, currentConfigNew.SoLuong);
            foreach(var item in SelectedNew)
            {

                item.ImageUrl = SetDefaultImge.SetImage(
                                item.ImageUrl,
                                _defImg);
            }
            currentConfigNew.SelectedNew = SelectedNew; //_newCache.GetNewsByCacheNews(currentConfigNew.CatID, 20);
            var db = currentConfigNew.DiaBan_ID != 0 ? currentConfigNew.DiaBan_ID.ToString() : "";
            var cdt = currentConfigNew.CapDiTich_ID != 0 ? currentConfigNew.CapDiTich_ID.ToString() : "";
            var ldt = currentConfigNew.LoaiDiSanVH_ID != 0 ? currentConfigNew.LoaiDiSanVH_ID.ToString() : "";

            currentConfigNew.SeeMoreUrl = $"db={db}&cdt={cdt}&ldt={ldt}&tk=";
            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (DiSanVanHoaConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<DiSanVanHoaConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new DiSanVanHoaConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var ListCapDiTichs = _cate_capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();
            var ListDiaBans = _cate_daiaBanCache.GetAll().Where(x => x.HienThi == true).ToList();
            var ListLoaiDiTichs = _cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();

            currentConfigNew.ListNewSlideCDT = ListCapDiTichs.Select(b => new SelectListItem
            {
                Text = b.TenCapDiTich,
                Value = b.CapDiTich_ID.ToString()
            }).ToList();

            currentConfigNew.ListNewSlideDB = ListDiaBans.Select(b => new SelectListItem
            {
                Text = b.TenDiaBan,
                Value = b.DiaBan_ID.ToString()
            }).ToList();

            currentConfigNew.ListNewSlideLHDT = ListLoaiDiTichs.Select(b => new SelectListItem
            {
                Text = b.TenLoaiDiSanVH,
                Value = b.LoaiDiSanVH_ID.ToString()
            }).ToList();

            return PartialView("_Config", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(DiSanVanHoaConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }



            if (string.IsNullOrEmpty(model.TitleVN) || string.IsNullOrEmpty(model.TitleEN))
            {
                var ListCapDiTichs = _cate_capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();
                var ListDiaBans = _cate_daiaBanCache.GetAll().Where(x => x.HienThi == true).ToList();
                var ListLoaiDiTichs = _cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();

                model.ListNewSlideCDT = ListCapDiTichs.Select(b => new SelectListItem
                {
                    Text = b.TenCapDiTich,
                    Value = b.CapDiTich_ID.ToString()
                }).ToList();

                model.ListNewSlideDB = ListDiaBans.Select(b => new SelectListItem
                {
                    Text = b.TenDiaBan,
                    Value = b.DiaBan_ID.ToString()
                }).ToList();

                model.ListNewSlideLHDT = ListLoaiDiTichs.Select(b => new SelectListItem
                {
                    Text = b.TenLoaiDiSanVH,
                    Value = b.LoaiDiSanVH_ID.ToString()
                }).ToList();
                return PartialView("_ConfigBody", model);
            }

            Session[$"Control-{model.ControlId}-Config"] = model;
            Session[$"Control-{model.ControlId}-Config-FormData"] = JsonConvert.SerializeObject(model);
            return Json(new
            {
                status = true,
                message = CreateMessage("Control", EnumProcessType.Edit, EnumMsgIcon.Success),
                data = model
            });
        }
    }
}