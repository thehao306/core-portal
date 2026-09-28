using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;


namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_DiaBanController : AppController
    {
        private readonly Cate_DiaBanCache _DiaBanCache = new Cate_DiaBanCache();

        private readonly string _DiaBanTitle = AppProcessor.Messagor.GetMessage("DiaBan_Title");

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
            var data = _DiaBanCache.Get(out total, dataSearch);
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
            var model = new Cate_DiaBanModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(Cate_DiaBanModel model)
        {
            ModelState.Remove("DiaBanCha_ID");
            if (!ModelState.IsValid)
            {
                return PartialView("_DiaBan", model);
            }

            string response;

            var result = _DiaBanCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _DiaBanCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_DiaBanTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(Cate_DiaBanModel model)
        {
            ModelState.Remove("DiaBanCha_ID");
            if (!ModelState.IsValid)
            {
                return PartialView("_DiaBan", model);
            }
            string response;

            var result = _DiaBanCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _DiaBanCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_DiaBanTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"{_DiaBanTitle} [{model.TenDiaBan}]");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Cate_DiaBanModel model)
        {
            var deleted = _DiaBanCache.Delete(model, User.UserName);

            if (deleted == -8)
            {
                return Json(new { status = true, message = CreateMessage($"Không thể xóa. {_DiaBanTitle} [{model.TenDiaBan}] đã được sử dụng",
                    EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_DiaBanTitle} [{model.TenDiaBan}]",
                EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

    }
}