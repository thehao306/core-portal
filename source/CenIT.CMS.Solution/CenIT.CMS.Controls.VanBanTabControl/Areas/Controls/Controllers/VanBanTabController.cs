using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TSFramework.Core.Enums;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using CenIT.CMS.Controls.VanBanTabControl.Areas.Controls.Models;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class VanBanTabController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly VbVanBanCache _vanBanCache;
        private readonly VbChuyenMucCache _chuyenMucCache;

        public VanBanTabController()
        {
            _configCache = new SysControlConfigCache();
            _vanBanCache = new VbVanBanCache();
            _chuyenMucCache = new VbChuyenMucCache();
        }

        public ActionResult Index(Guid? controlId = null)
        {
            var culture = (string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            this.culture = culture;

            controlId = controlId ?? Guid.NewGuid();
            var currentConfig = (VanBanTabConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    try
                    {
                        currentConfig = JsonConvert.DeserializeObject<VanBanTabConfigModel>(configModel.ConfigControl);
                    }
                    catch
                    {
                        currentConfig = null;
                    }
                }
            }

            var allChuyenMucs = GetSafeChuyenMuc();

            if (currentConfig == null)
            {
                currentConfig = new VanBanTabConfigModel
                {
                    ControlId = controlId,
                    Items = CreateDefaultItems(allChuyenMucs)
                };
            }
            else
            {
                currentConfig.ControlId = controlId;
                if (currentConfig.Items == null || currentConfig.Items.Count == 0)
                {
                    currentConfig.Items = CreateDefaultItems(allChuyenMucs);
                }
            }

            if (currentConfig.DisplayNumber <= 0)
            {
                currentConfig.DisplayNumber = 5;
            }

            int takeCount = currentConfig.DisplayNumber;

            // 1. Nạp danh sách văn bản mới nếu tab Văn bản mới được bật hiển thị
            if (currentConfig.ShowTabVanBanMoi)
            {
                var searchMoi = new BaseSearchModel
                {
                    Search = null,
                    Order = "4",
                    OrderDir = "DESC",
                    StartIndex = 0,
                    PageSize = Math.Max(takeCount * 5, 50)
                };
                int totalMoi;
                var listMoi = _vanBanCache.Get(out totalMoi, searchMoi, new VanBanSearchModel(), culture) ?? new List<VbVanBanModel>();
                currentConfig.ListVanBanMoi = listMoi
                    .OrderByDescending(x => (x.NgayCapNhat.HasValue && x.NgayCapNhat.Value != DateTime.MinValue) ? x.NgayCapNhat.Value : x.NgayTao)
                    .ThenByDescending(x => x.NgayTao)
                    .ThenByDescending(x => x.VBID)
                    .Take(takeCount)
                    .ToList();
            }
            else
            {
                currentConfig.ListVanBanMoi = new List<VbVanBanModel>();
            }

            // 2. Nạp văn bản cho từng tab chuyên mục được cấu hình và bật hiển thị
            if (currentConfig.Items != null)
            {
                foreach (var item in currentConfig.Items)
                {
                    if (item.IsShow && item.ChuyenMucID > 0)
                    {
                        var searchTab = new BaseSearchModel
                        {
                            Search = null,
                            Order = "4",
                            OrderDir = "DESC",
                            StartIndex = 0,
                            PageSize = Math.Max(takeCount * 5, 50)
                        };
                        int totalTab;
                        var listTab = _vanBanCache.Get(out totalTab, searchTab, new VanBanSearchModel { ChuyenMucID = item.ChuyenMucID }, culture) ?? new List<VbVanBanModel>();
                        item.ListVanBan = listTab
                            .OrderByDescending(x => (x.NgayCapNhat.HasValue && x.NgayCapNhat.Value != DateTime.MinValue) ? x.NgayCapNhat.Value : x.NgayTao)
                            .ThenByDescending(x => x.NgayTao)
                            .ThenByDescending(x => x.VBID)
                            .Take(takeCount)
                            .ToList();
                    }
                    else
                    {
                        item.ListVanBan = new List<VbVanBanModel>();
                    }
                }
            }

            return PartialView("Index", currentConfig);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfig = (VanBanTabConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    try
                    {
                        currentConfig = JsonConvert.DeserializeObject<VanBanTabConfigModel>(configModel.ConfigControl);
                    }
                    catch
                    {
                        currentConfig = null;
                    }
                }
            }

            var allChuyenMucs = GetSafeChuyenMuc();

            if (currentConfig == null)
            {
                currentConfig = new VanBanTabConfigModel
                {
                    PanelId = panelId,
                    ControlId = controlId,
                    Items = CreateDefaultItems(allChuyenMucs)
                };
            }
            else
            {
                currentConfig.PanelId = panelId;
                currentConfig.ControlId = controlId;
                if (currentConfig.Items == null || currentConfig.Items.Count == 0)
                {
                    currentConfig.Items = CreateDefaultItems(allChuyenMucs);
                }
            }

            if (currentConfig.DisplayNumber <= 0)
            {
                currentConfig.DisplayNumber = 5;
            }

            currentConfig.ListChuyenMuc = allChuyenMucs.Select(c => new SelectListItem
            {
                Text = c.Ten,
                Value = c.ChuyenMucID.ToString()
            }).ToList();

            return PartialView("_Config", currentConfig);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(VanBanTabConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (model.DisplayNumber <= 0)
            {
                model.DisplayNumber = 5;
            }

            if (model.Items == null)
            {
                model.Items = new List<VanBanTabItemModel>();
            }

            if (!ModelState.IsValid)
            {
                var allChuyenMucs = GetSafeChuyenMuc();
                model.ListChuyenMuc = allChuyenMucs.Select(c => new SelectListItem
                {
                    Text = c.Ten,
                    Value = c.ChuyenMucID.ToString()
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

        private List<VbChuyenMucModel> GetSafeChuyenMuc()
        {
            try
            {
                return _chuyenMucCache.GetAll() ?? new List<VbChuyenMucModel>();
            }
            catch
            {
                return new List<VbChuyenMucModel>();
            }
        }

        private List<VanBanTabItemModel> CreateDefaultItems(List<VbChuyenMucModel> allChuyenMucs)
        {
            var items = new List<VanBanTabItemModel>();

            // Chuyên mục Góp ý dự thảo
            var gopY = allChuyenMucs.FirstOrDefault(c =>
                !string.IsNullOrEmpty(c.Ten) && (
                    c.Ten.IndexOf("góp ý", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    c.Ten.IndexOf("dự thảo", StringComparison.OrdinalIgnoreCase) >= 0
                ));
            int gopYId = gopY != null ? gopY.ChuyenMucID : 2;

            items.Add(new VanBanTabItemModel
            {
                ChuyenMucID = gopYId,
                TenTabVN = "VĂN BẢN GÓP Ý DỰ THẢO",
                TenTabEN = "DRAFT CONSULTATION",
                IsShow = true
            });

            // Chuyên mục Sao y
            var saoY = allChuyenMucs.FirstOrDefault(c =>
                !string.IsNullOrEmpty(c.Ten) && c.Ten.IndexOf("sao y", StringComparison.OrdinalIgnoreCase) >= 0);
            int saoYId = saoY != null ? saoY.ChuyenMucID : 1;

            items.Add(new VanBanTabItemModel
            {
                ChuyenMucID = saoYId,
                TenTabVN = "VĂN BẢN SAO Y",
                TenTabEN = "CERTIFIED COPIES",
                IsShow = true
            });

            return items;
        }
    }
}
