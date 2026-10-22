using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.NewsByCatCodeControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using TSFramework.Core.Utils;
using System.Configuration;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class NewsByCatCodeController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newsBiz;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;
        private readonly QTTBNewsCache _newsCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public NewsByCatCodeController()
        {
            _configCache = new SysControlConfigCache();
            _newsBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _catCache = new QTTBChuyenMucCache();
            _newsCache = new QTTBNewsCache();
        }

        // GET: Controls/NewsByCatCode
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (NewsByCatCodeConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewsByCatCodeConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewsByCatCodeConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            //currentConfigNew.SelectedNews = _newsCache.GetNewsByCacheNews(currentConfigNew.CatID, currentConfigNew.DisplayNumber);
            //var lstNews = _newsCache.GetNewsByCacheNews(currentConfigNew.CatCode, currentConfigNew.DisplayNumber);
            var lstNews = _newsCache.GetNewsByCatCode(currentConfigNew.CatCode, currentConfigNew.DisplayNumber);
            foreach (var item in lstNews)
            {
                item.ImageUrl = SetDefaultImge.SetImage(item.ImageUrl, _defImg);
            }
            currentConfigNew.SelectedNews = lstNews;
            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (NewsByCatCodeConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewsByCatCodeConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewsByCatCodeConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            //var cats = _catBiz.GetListCat();
            //currentConfigNew.ListCat = cats.Select(b => new SelectListItem
            //{
            //    Text = b.CatName,
            //    Value = b.CatID
            //}).ToList();

            return PartialView("_Config", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(NewsByCatCodeConfigModel model)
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
                //var cats = _catBiz.GetListCat();
                //currentConfigNew.ListCat = cats.Select(b => new SelectListItem
                //{
                //    Text = b.CatName,
                //    Value = b.CatID
                //}).ToList();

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