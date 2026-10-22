using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Controls.ThongBaoControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class ThongBaoControlController : AppController
    {
        private readonly TU_BannerCache _ThongBaoCache;
        private readonly SysControlConfigCache _configCache;

        public ThongBaoControlController()
        {
            _ThongBaoCache = new TU_BannerCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Controls/ThongBao
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigThongBao = (ThongBaoConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigThongBao == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigThongBao = JsonConvert.DeserializeObject<ThongBaoConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigThongBao = new ThongBaoConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            currentConfigThongBao.SelectedThongBao = currentConfigThongBao.ThongBaoId == null
                ? null
                : _ThongBaoCache.GetById(currentConfigThongBao.ThongBaoId.Value);
            return PartialView("Index", currentConfigThongBao);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigThongBao = (ThongBaoConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigThongBao == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigThongBao = JsonConvert.DeserializeObject<ThongBaoConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigThongBao = new ThongBaoConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            int iTotal;
            var ThongBaos = _ThongBaoCache.Get(out iTotal);
            currentConfigThongBao.ListThongBao = ThongBaos.Select(b => new SelectListItem
            {
                Text = b.TagName,
                Value = b.Banner_ID.ToString(),
                Group = new SelectListGroup { Name = b.Type_Banner == 0 ? "Banner tuyên truyền" : "Banner liên kết (slide)" }
            }).ToList();
            return PartialView("_Config", currentConfigThongBao);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(ThongBaoConfigModel model)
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
                int iTotal;
                var ThongBaos = _ThongBaoCache.Get(out iTotal);
                model.ListThongBao = ThongBaos.Select(b => new SelectListItem
                {
                    Text = b.TagName,
                    Value = b.Banner_ID.ToString(),
                    Group = new SelectListGroup { Name = b.Type_Banner == 0 ? "Banner tuyên truyền" : "Banner liên kết (slide)" }
                }).ToList();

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