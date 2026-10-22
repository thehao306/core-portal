using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.NewByOneCatListControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Configuration;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class NewByOneCatListController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBNewsCache _newCache;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;

        public string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"];

        public NewByOneCatListController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newCache = new QTTBNewsCache();
        }

        public ActionResult Index(Guid? controlId = null)
        {
            var culture = (string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (NewByOneCatListConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewByOneCatListConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewByOneCatListConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }

            if (currentConfigNew.DisplayNumber <= 0)
            {
                currentConfigNew.DisplayNumber = 4;
            }

            var selectedNew = _newCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber, culture)
                              ?? new System.Collections.Generic.List<CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai.QTTBTinBaiMoiByCatModel>();

            foreach (var t in selectedNew)
            {
                t.ImageUrl = SetDefaultImge.SetImage(t.ImageUrl, _defImg);
            }
            currentConfigNew.SelectedNew = selectedNew;

            if (selectedNew.Count > 0 && string.IsNullOrEmpty(currentConfigNew.CatName))
            {
                currentConfigNew.CatName = selectedNew[0].CatName;
            }

            return PartialView("~/Areas/Controls/Views/NewByOneCatList/Index.cshtml", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(string panelId, string controlId)
        {
            Guid? pId = null;
            Guid g1;
            if (!string.IsNullOrEmpty(panelId) && Guid.TryParse(panelId, out g1))
            {
                pId = g1;
            }

            Guid? cId = null;
            Guid g2;
            if (!string.IsNullOrEmpty(controlId) && Guid.TryParse(controlId, out g2))
            {
                cId = g2;
            }

            var currentConfigNew = cId.HasValue ? (NewByOneCatListConfigModel)Session[$"Control-{cId}-Config"] : null;
            if (currentConfigNew == null)
            {
                var configModel = cId.HasValue ? _configCache.GetByControl(cId) : null;
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewByOneCatListConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewByOneCatListConfigModel
                    {
                        PanelId = pId,
                        ControlId = cId
                    };
                }
            }

            if (currentConfigNew.PanelId == null && pId.HasValue)
            {
                currentConfigNew.PanelId = pId;
            }
            if (currentConfigNew.ControlId == null && cId.HasValue)
            {
                currentConfigNew.ControlId = cId;
            }

            var cats = _catBiz.GetListCat();
            currentConfigNew.ListNewByCat = cats.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            return PartialView("~/Areas/Controls/Views/NewByOneCatList/_Config.cshtml", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(NewByOneCatListConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (ModelState["PanelId"] != null)
            {
                ModelState["PanelId"].Errors.Clear();
            }

            var cats = _catBiz.GetListCat();
            model.ListNewByCat = cats.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            if (!ModelState.IsValid)
            {
                return PartialView("~/Areas/Controls/Views/NewByOneCatList/_ConfigBody.cshtml", model);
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
