using CenIT.CMS.Controls.TinXemNhieuControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class TinXemNhieuControlController : AppController
    {
        private readonly QTTBNewsCache _newsCache;
        private readonly SysControlConfigCache _configCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"];

        public TinXemNhieuControlController()
        {
            _newsCache = new QTTBNewsCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Controls/TinXemNhieu
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfig = (TinXemNhieuConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfig = JsonConvert.DeserializeObject<TinXemNhieuConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfig = new TinXemNhieuConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            var search = new BaseSearchModel
            {
                Search = null,
                Order = "0",
                OrderDir = "DESC",
                StartIndex = 0,
                PageSize = currentConfig.PageSize
            };

            var tinXemNhieu = _newsCache.GetTinXemNhieu(culture, search);
            foreach (var t in tinXemNhieu)
            {
                t.ImageUrl = SetDefaultImge.SetImage(
                   t.ImageUrl,
                   _defImg);
            }
            currentConfig.TinXemNhieus = tinXemNhieu;

            return PartialView("Index", currentConfig);
        }

        [HttpGet]
        public ActionResult LoadTinXemNhieu(int pageSize, int pageIndex)
        {
            var currentConfig = new TinXemNhieuConfigModel();

            var search = new BaseSearchModel
            {
                Search = null,
                Order = "0",
                OrderDir = "DESC",
                StartIndex = pageIndex * pageSize,
                PageSize = pageSize
            };

            var data = _newsCache.GetTinXemNhieu(culture, search);

            currentConfig.PageSize = pageSize;
            currentConfig.TinXemNhieus = data;

            ViewBag.PageIndex = pageIndex;

            return PartialView("_TinXemNhieuList", currentConfig);
        }


        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigTinXemNhieu = (TinXemNhieuConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigTinXemNhieu == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigTinXemNhieu = JsonConvert.DeserializeObject<TinXemNhieuConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigTinXemNhieu = new TinXemNhieuConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            //int iTotal;
            //var TinXemNhieus = _TinXemNhieuCache.Get(out iTotal);
            //currentConfigTinXemNhieu.ListTinXemNhieu = TinXemNhieus.Select(b => new SelectListItem
            //{
            //    Text = b.Headline,
            //    Value = b.ID.ToString()
            //}).ToList();
            return PartialView("_Config", currentConfigTinXemNhieu);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(TinXemNhieuConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (!ModelState.IsValid)
            {
                //int iTotal;
                //var TinXemNhieus = _TinXemNhieuCache.Get(out iTotal);
                //model.ListTinXemNhieu = TinXemNhieus.Select(b => new SelectListItem
                //{
                //    Text = b.Headline,
                //    Value = b.ID.ToString()
                //}).ToList();

                return PartialView("_ConfigBody", model);
            }

            var configControl = new SysControlConfigModel
            {
                ControlId = model.ControlId,
                FormData = JsonConvert.SerializeObject(model),
                UpdatedBy = User?.UserName
            };

            _configCache.Save(configControl);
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