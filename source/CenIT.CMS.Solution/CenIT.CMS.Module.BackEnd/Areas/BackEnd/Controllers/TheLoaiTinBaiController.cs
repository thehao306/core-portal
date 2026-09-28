using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.TheLoaiTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TheLoaiTinBaiController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("TheLoaiTinBai");
        private readonly TheLoaiTinBaiCache _theLoaiTinBaiCache;


        public TheLoaiTinBaiController()
        {
            _theLoaiTinBaiCache = new TheLoaiTinBaiCache();
        }
        // GET: BackEnd/TheLoaiTinBai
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
            var data = _theLoaiTinBaiCache.Get(out total, dataSearch);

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
            var model = new TheLoaiTinBaiModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(TheLoaiTinBaiModel model)
        {
            if (!ModelState.IsValid || model.NhuanBut < 0)
            {
                if (model.NhuanBut < 0)
                {
                    ModelState.AddModelError("NhuanBut", $"Dữ liệu [Nhuận bút] không hợp lệ");
                }
                return PartialView("_TheLoaiTinBai", model);
            }
            //if (!ModelState.IsValid) return PartialView("_TheLoaiTinBai", model);
            model.NguoiTao = User.UserName;
            var idTheLoaiTinBai = _theLoaiTinBaiCache.Save(model);
            var response = CreateMessage($"{_funcName} [{model.TenTheLoai}]", EnumProcessType.Add, idTheLoaiTinBai > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }


        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _theLoaiTinBaiCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.TenTheLoai}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(TheLoaiTinBaiModel model)
        {
            var deleted = _theLoaiTinBaiCache.Delete(model);
            var response = CreateMessage($"{_funcName} [{model.TenTheLoai}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _theLoaiTinBaiCache.GetById(id);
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
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(TheLoaiTinBaiModel model)
        {
            if (!ModelState.IsValid || model.NhuanBut < 0)
            {
                if (model.NhuanBut < 0)
                {
                    ModelState.AddModelError("NhuanBut", $"Dữ liệu [Nhuận bút] không hợp lệ");
                }
                return PartialView("_TheLoaiTinBai", model);
            }
            //if (!ModelState.IsValid) return PartialView("_NoiBanHanh", model);
            model.NguoiTao = User.UserName;
            var idTheLoaiTinBai = _theLoaiTinBaiCache.Save(model);

            var response = CreateMessage($"{_funcName} [{model.TenTheLoai}]", EnumProcessType.Edit, idTheLoaiTinBai > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}