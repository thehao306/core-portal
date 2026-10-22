using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TSFramework.Core.Enums;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;
using CenIT.CMS.Controls.BannerSlideControl.Areas.Controls.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class BannerSlideController : AppController
    {
        private readonly TU_BannerCache _bannerCache;
        private readonly SysControlConfigCache _configCache;

        public BannerSlideController()
        {
            _bannerCache = new TU_BannerCache();
            _configCache = new SysControlConfigCache();
        }
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigBanner = (BannerSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerSlideConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            currentConfigBanner.SelectedTag = _bannerCache.GetByTagName(currentConfigBanner.TagName, culture);
            return PartialView("Index", currentConfigBanner);
        }

        /// <summary>
        /// Trang "Xem tat ca": hien thi TOAN BO banner cung nhom (TagName)
        /// duoi dang luoi. Duoc mo tu nut "Xem them" / tieu de cua control.
        /// </summary>
        /// <param name="tag">Ten nhom banner (TagName)</param>
        /// <param name="titleVn">Tieu de tieng Viet (lay tu cau hinh control)</param>
        /// <param name="titleEn">Tieu de tieng Anh (lay tu cau hinh control)</param>
        [AllowAnonymous]
        [HttpGet]
        [OutputCache(Duration = 60, VaryByParam = "tag;titleVn;titleEn")]
        public ActionResult ViewAll(string tag, string titleVn = null, string titleEn = null)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                return HttpNotFound();
            }

            var model = new BannerSlideConfigModel
            {
                TagName = tag,
                SelectedTag = _bannerCache.GetByTagName(tag, culture) ?? new List<TU_BannerModel>()
            };

            // [FIX] Nut doi ngon ngu o header chi doi tien to /vi-vn/ <-> /en-us/ va
            // GIU NGUYEN query string -> khong the tin vao "title dang xem" tai thoi
            // diem sinh link. Phai nhan CA HAI tieu de VN/EN roi chon theo culture
            // cua REQUEST HIEN TAI, co fallback sang ngon ngu con lai, cuoi cung la TagName.
            var isEn = culture != null && culture.Equals("en-us", StringComparison.OrdinalIgnoreCase);
            var pageTitle = isEn
                ? (!string.IsNullOrWhiteSpace(titleEn) ? titleEn : titleVn)
                : (!string.IsNullOrWhiteSpace(titleVn) ? titleVn : titleEn);
            pageTitle = string.IsNullOrWhiteSpace(pageTitle) ? tag : pageTitle.Trim();
            // Gioi han do dai de tranh URL bi lam dung (title den tu query string).
            // Razor tu escape HTML khi render @title nen khong co rui ro XSS.
            if (pageTitle.Length > 200)
            {
                pageTitle = pageTitle.Substring(0, 200);
            }
            if (isEn)
            {
                model.TitleEN = pageTitle;
            }
            else
            {
                model.TitleVN = pageTitle;
            }

            ViewBag.Title = pageTitle;
            // Duong dan TUYET DOI: route nay chay o area RONG (xem RouteConfig.cs)
            // nen MVC se tim view o ~/Views/BannerSlide/ - khong phai trong Areas.
            return View("~/Areas/Controls/Views/BannerSlide/ViewAll.cshtml", model);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigBanner = (BannerSlideConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigBanner == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigBanner = JsonConvert.DeserializeObject<BannerSlideConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigBanner = new BannerSlideConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var tags = _bannerCache.GetAllTag();
            currentConfigBanner.ListBannerSlide = tags.Select(b => new SelectListItem
            {
                Text = b.TagName,
                Value = b.TagName
            }).ToList();

            return PartialView("_Config", currentConfigBanner);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(BannerSlideConfigModel model)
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
                var banners = _bannerCache.Get(out iTotal);
                model.ListBannerSlide = banners.Select(b => new SelectListItem
                {
                    Text = b.TagName,
                    Value = b.TagName
                }).ToList();

                return PartialView("_ConfigBody", model);
            }

            //var configControl = new SysControlConfigModel
            //{
            //    ControlId = model.ControlId,
            //    FormData = JsonConvert.SerializeObject(model),
            //    UpdatedBy = User?.UserName
            //};

            //_configCache.Save(configControl);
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