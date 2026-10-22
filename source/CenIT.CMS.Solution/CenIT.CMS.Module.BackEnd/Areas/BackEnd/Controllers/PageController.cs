using System;
using System.Data;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using FastMember;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class PageController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Page_Title");
        private readonly SysPageCache _pageCache;
        private readonly SysControlConfigCache _configCache;

        public PageController()
        {
            _pageCache = new SysPageCache();
            _configCache = new SysControlConfigCache();
        }

        // GET: Page
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get()
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _pageCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new SysPageModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(SysPageModel model)
        {
            if (!ModelState.IsValid) return PartialView("_Page", model);

            var pageId = _pageCache.Save(new SysPageModel
            {
                PageKey = model.PageKey,
                PageName = model.PageName,
                IsHomePage = model.IsHomePage,
                IsActive = model.IsActive,
                UpdatedBy = User.UserName
            });
            if (pageId == -9)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName} {model.PageKey}", EnumProcessType.DataExisted, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_funcName} [{model.PageKey} - {model.PageName}]", EnumProcessType.Add, pageId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);

            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(Guid? id = null)
        {
            var model = _pageCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(SysPageModel model)
        {
            if (!ModelState.IsValid) return PartialView("_Page", model);
            var pageId = _pageCache.Save(new SysPageModel
            {
                PageId = model.PageId,
                PageKey = model.PageKey,
                PageName = model.PageName,
                IsHomePage = model.IsHomePage,
                IsActive = model.IsActive,
                UpdatedBy = User.UserName
            });

            if (pageId == -9)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName} {model.PageKey}", EnumProcessType.DataExisted, EnumMsgIcon.Error)
                });
            }

            var response = CreateMessage($"{_funcName} [{model.PageKey} - {model.PageName}]", EnumProcessType.Edit, pageId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);

            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Guid? id = null)
        {
            var model = _pageCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.PageKey} - {model.PageName}]</b>");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(SysPageModel model)
        {
            var deleted = _pageCache.Delete(model);

            var response = CreateMessage($"{_funcName} [{model.PageKey} - {model.PageName}]", EnumProcessType.Delete, deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);

            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SaveContentPage(SysPageModel model)
        {
            var pageModel = _pageCache.GetById(model.PageId);
            if (pageModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            if (model.Controls != null)
            {
                foreach (var ctrl in model.Controls)
                {
                    if (ctrl.Width <= 0 || ctrl.Width > 12)
                    {
                        ctrl.Width = 12;
                    }
                }
            }

            var dataControls = new DataTable();
            using (var reader = ObjectReader.Create(model.Controls, "PanelId", "ControlId", "TypeControl", "Width", "Ordinal"))
            {
                dataControls.Load(reader);
            }

            #region Save Config Controls

            foreach (var controlModel in model.Controls)
            {
                var jsonConfig = (string)Session[$"Control-{controlModel.ControlId}-Config-FormData"];
                if (!string.IsNullOrEmpty(jsonConfig))
                {
                    var configControl = new SysControlConfigModel
                    {
                        ControlId = controlModel.ControlId,
                        FormData = jsonConfig,
                        UpdatedBy = User?.UserName
                    };
                    _configCache.Save(configControl);
                }
            }

            #endregion

            model.DataControls = dataControls;
            model.UpdatedBy = User.UserName;
            var ret = _pageCache.SavePanels(model);
            if (ret > 0)
            {
                new SysPagePanelControlCache().InvalidateCache("SysPagePanelControlsCache");
                new SysPagePanelCache().InvalidateCache("SysPagePanelsCache");
            }
            var response = CreateMessage(string.Empty, EnumProcessType.Edit, ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);

            return Json(new { status = true, message = response });
        }

        // [P1 CORE-04] API lay danh sach cay trang theo Portal cho giao dien TreeView
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Tree(int? portalId)
        {
            var tree = _pageCache.GetTree(portalId ?? 0);
            return Json(new { status = true, data = tree }, JsonRequestBehavior.AllowGet);
        }
    }
}