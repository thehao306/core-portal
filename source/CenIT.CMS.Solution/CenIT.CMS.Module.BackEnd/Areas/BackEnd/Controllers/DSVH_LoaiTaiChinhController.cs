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
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(model.TuKhoa) ? (string.IsNullOrEmpty(search) ? null : search) : model.TuKhoa,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _LoaiTaiChinhCache.Get(out total, dataSearch);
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
            var model = new Cate_LoaiTaiChinhModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(Cate_LoaiTaiChinhModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_LoaiTaiChinh", model);
            }

            string response;

            var result = _LoaiTaiChinhCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _LoaiTaiChinhCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(Cate_LoaiTaiChinhModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_LoaiTaiChinh", model);
            }
            string response;

            var result = _LoaiTaiChinhCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _LoaiTaiChinhCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_LoaiTaiChinhTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Cate_LoaiTaiChinhModel model)
        {
            var deleted = _LoaiTaiChinhCache.Delete(model, User.UserName);

            if (deleted == -8)
            {
                return Json(new { status = true, message = CreateMessage($"Không thể xóa. {_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}] đã được sử dụng",
                    EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_LoaiTaiChinhTitle} [{model.TenLoaiTaiChinh}]",
                EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

    }
}