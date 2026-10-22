using CenIT.CMS.Controls.HTMLControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerHTML;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class HTMLController : AppController
    {
        private readonly ManagerHTMLCache _htmlCache;
        private readonly SysControlConfigCache _configCache;

        public HTMLController()
        {
            _htmlCache = new ManagerHTMLCache();
            _configCache = new SysControlConfigCache();
        }

        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();

            var currentConfigHTML = (HTMLConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigHTML == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigHTML = JsonConvert.DeserializeObject<HTMLConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigHTML = new HTMLConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            // lấy keyHTML theo ngôn ngữ hiện tại
            var key = culture.StartsWith("en") ? currentConfigHTML.KeyHTML_EN : currentConfigHTML.KeyHTML_VN;
            currentConfigHTML.SelectedContent = _htmlCache.GetByKey(key);

            return PartialView("Index", currentConfigHTML);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigHTML = (HTMLConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigHTML == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigHTML = JsonConvert.DeserializeObject<HTMLConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigHTML = new HTMLConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var lstHTML = _htmlCache.GetAllKeyHTML();
            currentConfigHTML.ListHTML_VN = lstHTML.Where(b => b.LanguageKey == "vi-VN")
                .Select(b => new SelectListItem { Text = b.KeyHTML, Value = b.KeyHTML }).ToList();
            currentConfigHTML.ListHTML_EN = lstHTML.Where(b => b.LanguageKey == "en-US")
                .Select(b => new SelectListItem { Text = b.KeyHTML, Value = b.KeyHTML }).ToList();

            return PartialView("_Config", currentConfigHTML);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(HTMLConfigModel model)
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
                var lstHTML = _htmlCache.GetAllKeyHTML();
                model.ListHTML_VN = lstHTML.Where(b => b.LanguageKey == "vi-VN")
                    .Select(b => new SelectListItem { Text = b.KeyHTML, Value = b.KeyHTML }).ToList();
                model.ListHTML_EN = lstHTML.Where(b => b.LanguageKey == "en-US")
                    .Select(b => new SelectListItem { Text = b.KeyHTML, Value = b.KeyHTML }).ToList();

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