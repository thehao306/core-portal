using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Controls.ThongBaoSlideControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Reflection;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class ThongBaoSlideControlController : AppController
    {
        private readonly QTTBNewsCache _ThongBaoSlideCache;
        private readonly SysControlConfigCache _configCache;

        public ThongBaoSlideControlController()
        {
            _ThongBaoSlideCache = new QTTBNewsCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Controls/ThongBaoSlide
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigThongBaoSlide = (ThongBaoSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigThongBaoSlide == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigThongBaoSlide = JsonConvert.DeserializeObject<ThongBaoSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigThongBaoSlide = new ThongBaoSlideConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            currentConfigThongBaoSlide.ThongBaoSlides = _ThongBaoSlideCache.GetThongBao(currentConfigThongBaoSlide.PageSize, culture);

            return PartialView("Index", currentConfigThongBaoSlide);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigThongBaoSlide = (ThongBaoSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigThongBaoSlide == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigThongBaoSlide = JsonConvert.DeserializeObject<ThongBaoSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigThongBaoSlide = new ThongBaoSlideConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }
            
            //int iTotal;
            //var ThongBaoSlides = _ThongBaoSlideCache.Get(out iTotal);
            //currentConfigThongBaoSlide.ListThongBaoSlide = ThongBaoSlides.Select(b => new SelectListItem
            //{
            //    Text = b.Headline,
            //    Value = b.ID.ToString()
            //}).ToList();
            return PartialView("_Config", currentConfigThongBaoSlide);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(ThongBaoSlideConfigModel model)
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
                //var ThongBaoSlides = _ThongBaoSlideCache.Get(out iTotal);
                //model.ListThongBaoSlide = ThongBaoSlides.Select(b => new SelectListItem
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