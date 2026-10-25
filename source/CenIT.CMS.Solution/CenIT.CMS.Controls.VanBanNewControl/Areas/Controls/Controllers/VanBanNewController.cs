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
using CenIT.CMS.Controls.VanBanNewControl.Areas.Controls.Models;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class VanBanNewController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly VbVanBanCache _vanBanCache;

        public VanBanNewController()
        {
            _configCache = new SysControlConfigCache();
            _vanBanCache = new VbVanBanCache();
        }

        public ActionResult Index(Guid? controlId = null)
        {
            try
            {
                var culture = (string)RouteData.Values["culture"] ?? CenIT.CMS.Core.Helper.CultureHelper.GetCurrentCulture();
                this.culture = culture;

                controlId = controlId ?? Guid.NewGuid();
                var currentConfigNew = (VanBanNewConfigModel)Session[$"Control-{controlId}-Config"];
                if (currentConfigNew == null)
                {
                    var configModel = _configCache.GetByControl(controlId);
                    if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                    {
                        try
                        {
                            currentConfigNew = JsonConvert.DeserializeObject<VanBanNewConfigModel>(configModel.ConfigControl);
                        }
                        catch
                        {
                            currentConfigNew = null;
                        }
                    }
                }

                if (currentConfigNew == null)
                {
                    currentConfigNew = new VanBanNewConfigModel
                    {
                        ControlId = controlId
                    };
                }

                // Gán giá trị mặc định nếu rỗng
                if (string.IsNullOrWhiteSpace(currentConfigNew.TitleVN)) currentConfigNew.TitleVN = "VĂN BẢN MỚI NHẤT";
                if (string.IsNullOrWhiteSpace(currentConfigNew.TitleEN)) currentConfigNew.TitleEN = "LATEST DOCUMENTS";
                if (string.IsNullOrWhiteSpace(currentConfigNew.SeeMoreVN)) currentConfigNew.SeeMoreVN = "Xem thêm";
                if (string.IsNullOrWhiteSpace(currentConfigNew.SeeMoreEN)) currentConfigNew.SeeMoreEN = "View more";
                if (currentConfigNew.DisplayNumber <= 0) currentConfigNew.DisplayNumber = 5;

                int takeCount = currentConfigNew.DisplayNumber;

                // Truy vấn danh sách văn bản mới nhất từ Cache/DB (Order = 4: sắp xếp theo ISNULL(NgayCapNhat, NgayTao) DESC)
                var dataSearch = new BaseSearchModel
                {
                    Search = null,
                    Order = "4",
                    OrderDir = "DESC",
                    StartIndex = 0,
                    PageSize = Math.Max(takeCount * 5, 50)
                };

                int total;
                var list = _vanBanCache.Get(out total, dataSearch, new VanBanSearchModel(), culture) ?? new List<VbVanBanModel>();

                if (list.Count > 0)
                {
                    // Sắp xếp order by theo NgayCapNhat mới nhất, trường hợp không có NgayCapNhat thì theo NgayTao
                    currentConfigNew.SelectedVanBan = list
                        .OrderByDescending(x => (x.NgayCapNhat.HasValue && x.NgayCapNhat.Value != DateTime.MinValue) ? x.NgayCapNhat.Value : x.NgayTao)
                        .ThenByDescending(x => x.NgayTao)
                        .ThenByDescending(x => x.VBID)
                        .Take(takeCount)
                        .ToList();
                }
                else
                {
                    currentConfigNew.SelectedVanBan = new List<VbVanBanModel>();
                }

                return PartialView("Index", currentConfigNew);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'><strong>VanBanNew Exception:</strong> {ex.ToString()}</div>");
            }
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfig = (VanBanNewConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfig == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    try
                    {
                        currentConfig = JsonConvert.DeserializeObject<VanBanNewConfigModel>(configModel.ConfigControl);
                    }
                    catch
                    {
                        currentConfig = null;
                    }
                }
            }

            if (currentConfig == null)
            {
                currentConfig = new VanBanNewConfigModel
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

            // Gán giá trị mặc định cho form cấu hình nếu chưa có
            if (string.IsNullOrWhiteSpace(currentConfig.TitleVN)) currentConfig.TitleVN = "VĂN BẢN MỚI NHẤT";
            if (string.IsNullOrWhiteSpace(currentConfig.TitleEN)) currentConfig.TitleEN = "LATEST DOCUMENTS";
            if (string.IsNullOrWhiteSpace(currentConfig.SeeMoreVN)) currentConfig.SeeMoreVN = "Xem thêm";
            if (string.IsNullOrWhiteSpace(currentConfig.SeeMoreEN)) currentConfig.SeeMoreEN = "View more";
            if (currentConfig.DisplayNumber <= 0) currentConfig.DisplayNumber = 5;

            return PartialView("_Config", currentConfig);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(VanBanNewConfigModel model)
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

            if (!ModelState.IsValid)
            {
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