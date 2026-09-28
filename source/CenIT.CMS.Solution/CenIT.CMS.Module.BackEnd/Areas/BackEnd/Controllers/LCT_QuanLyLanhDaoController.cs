using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class LCT_QuanLyLanhDaoController : AppController
    {
        private readonly LCT_LanhDaoCache _lanhDaoCache;
        private readonly string _dataTitle = AppProcessor.Messagor.GetMessage("LCT_LanhDao");

        public LCT_QuanLyLanhDaoController()
        {
            _lanhDaoCache = new LCT_LanhDaoCache();
        }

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
                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total = 0;
            var data = _lanhDaoCache.GetSearch(out total, dataSearch);

            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Chỉnh sửa 
        /// </summary>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _lanhDaoCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_dataTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            return PartialView("_Edit", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(LCT_LanhDao model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_Info", model);
            }
            var ret = _lanhDaoCache.Save(model);
            var response = CreateMessage($"{_dataTitle} [{model.Ten}]", EnumProcessType.Edit,
                (ret > 0) ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            // thông báo lỗi chi tiết nếu có
            if (ret == -1)
            {
                response = CreateMessage($"{_dataTitle} [{model.Ten}] ", EnumProcessType.DataNotExist, EnumMsgIcon.Error);
            }
            return Json(new { status = (ret > 0), message = response });
        }

        /// <summary>
        /// Thêm mới
        /// </summary>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add()
        {
            var model = new LCT_LanhDao();
            return PartialView("_Add", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(LCT_LanhDao model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_Info", model);
            }
            var ret = _lanhDaoCache.Save(model);
            var response = CreateMessage($"{_dataTitle} [{model.Ten}]", EnumProcessType.Add,
                (ret > 0) ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = (ret > 0), message = response });
        }

        /// <summary>
        /// Xóa bỏ
        /// </summary>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _lanhDaoCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_dataTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_dataTitle} [{model.Ten}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(LCT_LanhDao model)
        {
            var ret = _lanhDaoCache.Delete(model);
            var response = CreateMessage($"{_dataTitle} [{model.Ten}]", EnumProcessType.Delete,
                (ret > 0) ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            // thông báo lỗi chi tiết nếu có
            if (ret == -1)
            {
                response = CreateMessage($"{_dataTitle} [{model.Ten}] ", EnumProcessType.DataNotExist, EnumMsgIcon.Error);
            }
            return Json(new { status = (ret > 0), message = response });
        }
    }
}