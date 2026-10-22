using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TSFramework.Core.Enums;
using TSFramework.App.Attributes;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Controls.VanBanTraCuuControl.Areas.Controls.Models;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class VanBanTraCuuController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly VbLoaiVanBanCache _loaiVanBanCache;

        public VanBanTraCuuController()
        {
            _configCache = new SysControlConfigCache();
            _loaiVanBanCache = new VbLoaiVanBanCache();
        }

        public ActionResult Index(Guid? controlId = null)
        {
            var culture = (string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
            this.culture = culture;

            controlId = controlId ?? Guid.NewGuid();
            var currentConfig = (VanBanTraCuuConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    try
                    {
                        currentConfig = JsonConvert.DeserializeObject<VanBanTraCuuConfigModel>(configModel.ConfigControl);
                    }
                    catch
                    {
                        currentConfig = null;
                    }
                }
            }

            if (currentConfig == null)
            {
                currentConfig = new VanBanTraCuuConfigModel
                {
                    ControlId = controlId
                };
            }

            if (currentConfig.Items == null || currentConfig.Items.Count == 0)
            {
                currentConfig.Items = CreateDefaultItems();
            }
            else
            {
                BackfillItemUrls(currentConfig.Items);
            }

            return PartialView("Index", currentConfig);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfig = (VanBanTraCuuConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    try
                    {
                        currentConfig = JsonConvert.DeserializeObject<VanBanTraCuuConfigModel>(configModel.ConfigControl);
                    }
                    catch
                    {
                        currentConfig = null;
                    }
                }
            }

            if (currentConfig == null)
            {
                currentConfig = new VanBanTraCuuConfigModel
                {
                    PanelId = panelId,
                    ControlId = controlId
                };
            }
            else
            {
                currentConfig.PanelId = panelId;
                currentConfig.ControlId = controlId;
            }

            var allLoaiVanBan = GetSafeLoaiVanBan();
            currentConfig.ListLoaiVanBan = allLoaiVanBan.Select(b => new SelectListItem
            {
                Text = b.Ten,
                Value = b.LoaiVanBanID.ToString()
            }).ToList();

            if (currentConfig.Items == null || currentConfig.Items.Count == 0)
            {
                currentConfig.Items = CreateDefaultItems(allLoaiVanBan);
            }
            else
            {
                BackfillItemUrls(currentConfig.Items);
            }

            return PartialView("_Config", currentConfig);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(VanBanTraCuuConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (model.Items != null && model.Items.Count > 6)
            {
                model.Items = model.Items.Take(6).ToList();
            }

            if (!ModelState.IsValid)
            {
                var allLoaiVanBan = GetSafeLoaiVanBan();
                model.ListLoaiVanBan = allLoaiVanBan.Select(b => new SelectListItem
                {
                    Text = b.Ten,
                    Value = b.LoaiVanBanID.ToString()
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

        private List<VbLoaiVanBanModel> GetSafeLoaiVanBan()
        {
            try
            {
                return _loaiVanBanCache.GetAll() ?? new List<VbLoaiVanBanModel>();
            }
            catch
            {
                return new List<VbLoaiVanBanModel>();
            }
        }

        private void BackfillItemUrls(List<VanBanTraCuuItemModel> items)
        {
            if (items == null) return;
            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.Url) && !string.IsNullOrWhiteSpace(item.LoaiVanBanID) && item.LoaiVanBanID != "0")
                {
                    item.Url = $"/van-ban/timkiem?id=0&tl={item.LoaiVanBanID}&bh=&n=&lv=&q=";
                }
            }
        }

        private List<VanBanTraCuuItemModel> CreateDefaultItems(List<VbLoaiVanBanModel> allLoaiVanBan = null)
        {
            allLoaiVanBan = allLoaiVanBan ?? GetSafeLoaiVanBan();

            var id1 = FindMatchingId(allLoaiVanBan, new[] { "chỉ đạo", "điều hành" }, "0");
            var id2 = FindMatchingId(allLoaiVanBan, new[] { "sao y" }, "0");
            var id3 = FindMatchingId(allLoaiVanBan, new[] { "góp ý", "dự thảo" }, "0");
            var id4 = FindMatchingId(allLoaiVanBan, new[] { "quy phạm", "pháp luật", "luật" }, "0");

            return new List<VanBanTraCuuItemModel>
            {
                new VanBanTraCuuItemModel
                {
                    TenTabVN = "VĂN BẢN CHỈ ĐẠO ĐIỀU HÀNH",
                    TenTabEN = "EXECUTIVE DOCUMENTS",
                    LoaiVanBanID = id1,
                    Url = $"/van-ban/timkiem?id=0&tl={id1}&bh=&n=&lv=&q="
                },
                new VanBanTraCuuItemModel
                {
                    TenTabVN = "VĂN BẢN SAO Y",
                    TenTabEN = "CERTIFIED TRUE COPIES",
                    LoaiVanBanID = id2,
                    Url = $"/van-ban/timkiem?id=0&tl={id2}&bh=&n=&lv=&q="
                },
                new VanBanTraCuuItemModel
                {
                    TenTabVN = "VĂN BẢN GÓP Ý, DỰ THẢO",
                    TenTabEN = "DRAFT DOCUMENTS FOR COMMENTS",
                    LoaiVanBanID = id3,
                    Url = $"/van-ban/timkiem?id=0&tl={id3}&bh=&n=&lv=&q="
                },
                new VanBanTraCuuItemModel
                {
                    TenTabVN = "VĂN BẢN QUY PHẠM PHÁT LUẬT",
                    TenTabEN = "LEGAL NORMATIVE DOCUMENTS",
                    LoaiVanBanID = id4,
                    Url = $"/van-ban/timkiem?id=0&tl={id4}&bh=&n=&lv=&q="
                }
            };
        }

        private string FindMatchingId(List<VbLoaiVanBanModel> list, string[] keywords, string fallbackId)
        {
            if (list == null || list.Count == 0) return fallbackId;
            foreach (var kw in keywords)
            {
                var matched = list.FirstOrDefault(x => !string.IsNullOrEmpty(x.Ten) &&
                    x.Ten.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0);
                if (matched != null) return matched.LoaiVanBanID.ToString();
            }
            return fallbackId;
        }
    }
}