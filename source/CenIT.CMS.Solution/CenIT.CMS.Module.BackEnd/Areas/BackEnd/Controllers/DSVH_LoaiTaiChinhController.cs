using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_LoaiTaiChinhController : AppController
    {
        private readonly Cate_LoaiTaiChinhCache _LoaiTaiChinhCache = new Cate_LoaiTaiChinhCache();

        private readonly string _LoaiTaiChinhTitle = AppProcessor.Messagor.GetMessage("LoaiTaiChinh_Title");

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            var model = new SearchDiSanVanHoaModel();
            return View(model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(SearchDiSanVanHoaModel model)
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            int draw;
            int.TryParse(Request.Form.GetValues("draw")?[0], out draw);
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            int startRec;
            int.TryParse(Request.Form.GetValues("start")?[0], out startRec);
            int pageSize;
            int.TryParse(Request.Form.GetValues("length")?[0], out pageSize);
            if (startRec < 0) startRec = 0;
            if (pageSize <= 0) pageSize = 10;

            var tuKhoa = model?.TuKhoa;
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrWhiteSpace(tuKhoa) ? (string.IsNullOrWhiteSpace(search) ? null : search.Trim()) : tuKhoa.Trim(),
                Order = string.IsNullOrWhiteSpace(order) ? "0" : order,
                OrderDir = string.Equals(orderDir, "desc", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC",
                StartIndex = startRec,
                PageSize = pageSize
            };

            try
            {
                int total;
                var data = _LoaiTaiChinhCache.Get(out total, dataSearch) ?? new List<Cate_LoaiTaiChinhModel>();
                return Json(
                    new { draw, recordsTotal = total, recordsFiltered = total, data },
                    JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(
                    new { draw, recordsTotal = 0, recordsFiltered = 0, data = new List<Cate_LoaiTaiChinhModel>(), error = "Không thể tải dữ liệu loại tài chính." },
                    JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new Cate_LoaiTaiChinhModel
            {
                ThuTu = 1,
                HienThi = true
            };
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(Cate_LoaiTaiChinhModel model)
        {
            if (model == null)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}", EnumProcessType.Add, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            if (!ModelState.IsValid)
            {
                return PartialView("_LoaiTaiChinh", model);
            }

            model.MaLoaiTaiChinh = model.MaLoaiTaiChinh?.Trim();
            model.TenLoaiTaiChinh = model.TenLoaiTaiChinh?.Trim();

            try
            {
                string response;
                var result = _LoaiTaiChinhCache.Save(model, User?.UserName);

                if (result == -9)
                    response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                        EnumProcessType.DataExisted,
                        EnumMsgIcon.Error);
                else if (result <= 0)
                    response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                        EnumProcessType.Add,
                        EnumMsgIcon.Error);
                else
                    response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                        EnumProcessType.Add,
                        EnumMsgIcon.Success);

                return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                var errResponse = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);
                return Json(new { status = true, message = errResponse }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            try
            {
                var model = _LoaiTaiChinhCache.GetById(id);
                if (model == null)
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"{_LoaiTaiChinhTitle}",
                            EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);

                return PartialView("_Edit", model);
            }
            catch (Exception)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(Cate_LoaiTaiChinhModel model)
        {
            if (model == null)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}", EnumProcessType.Edit, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            if (!ModelState.IsValid)
            {
                return PartialView("_LoaiTaiChinh", model);
            }

            model.MaLoaiTaiChinh = model.MaLoaiTaiChinh?.Trim();
            model.TenLoaiTaiChinh = model.TenLoaiTaiChinh?.Trim();

            try
            {
                string response;
                var result = _LoaiTaiChinhCache.Save(model, User?.UserName);

                if (result == -9)
                    response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                        EnumProcessType.DataExisted,
                        EnumMsgIcon.Error);
                else if (result <= 0)
                    response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                        EnumProcessType.Edit,
                        EnumMsgIcon.Error);
                else
                    response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                        EnumProcessType.Edit,
                        EnumMsgIcon.Success);

                return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                var errResponse = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);
                return Json(new { status = true, message = errResponse }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            try
            {
                var model = _LoaiTaiChinhCache.GetById(id);
                if (model == null)
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"{_LoaiTaiChinhTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);

                ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                    $"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]");

                return PartialView("_Delete", model);
            }
            catch (Exception)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Cate_LoaiTaiChinhModel model)
        {
            if (model == null || model.LoaiTaiChinh_ID <= 0)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}", EnumProcessType.Delete, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                var deleted = _LoaiTaiChinhCache.Delete(model, User?.UserName);

                if (deleted == -8)
                {
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"Không thể xóa. {_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}] đã được sử dụng",
                            EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                }

                var response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                var errResponse = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Delete, EnumMsgIcon.Error);
                return Json(new { status = true, message = errResponse }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
