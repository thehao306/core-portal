using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_CauHinhDangKyController : AppController
    {
        private readonly DSVH_CauHinhDangKyCache _CauHinhDangKyCache = new DSVH_CauHinhDangKyCache();

        private readonly string _CauHinhDangKyTitle = AppProcessor.Messagor.GetMessage("CauHinhDangKy_Title");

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
                Search = search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _CauHinhDangKyCache.Get(out total, dataSearch);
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
            var model = new DSVH_CauHinhDangKyModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(DSVH_CauHinhDangKyModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_CauHinhDangKy", model);
            }

            string response;

            var result = _CauHinhDangKyCache.Save(model, User.UserName);
            var ngayDangKyStr = model.NgayDangKy?.ToString("dd/MM/yyyy");

            if (result == 0)
                response = CreateMessage($"{_CauHinhDangKyTitle} ngày [{ngayDangKyStr}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_CauHinhDangKyTitle} ngày [{ngayDangKyStr}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_CauHinhDangKyTitle} ngày [{ngayDangKyStr}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _CauHinhDangKyCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_CauHinhDangKyTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(DSVH_CauHinhDangKyModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_CauHinhDangKy", model);
            }
            string response;

            var result = _CauHinhDangKyCache.Save(model, User.UserName);
            var ngayDangKyStr = model.NgayDangKy?.ToString("dd/MM/yyyy");

            if (result == 0)
                response = CreateMessage($"{_CauHinhDangKyTitle} ngày [{ngayDangKyStr}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_CauHinhDangKyTitle} ngày [{ngayDangKyStr}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_CauHinhDangKyTitle} ngày [{ngayDangKyStr}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _CauHinhDangKyCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_CauHinhDangKyTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"{_CauHinhDangKyTitle} ngày [{model.NgayDangKy?.ToString("dd/MM/yyyy")}]");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(DSVH_CauHinhDangKyModel model)
        {
            var deleted = _CauHinhDangKyCache.Delete(model, User.UserName);

            if (deleted == -8)
            {
                return Json(new { status = true, message = CreateMessage($"Không thể xóa. {_CauHinhDangKyTitle} [{model.NgayDangKy}] đã được sử dụng",
                    EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_CauHinhDangKyTitle} [{model.NgayDangKy?.ToString("dd/MM/yyyy")}]",
                EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

    }
}