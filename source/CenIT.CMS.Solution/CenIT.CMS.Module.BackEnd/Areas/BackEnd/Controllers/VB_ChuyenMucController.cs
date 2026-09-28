using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class VB_ChuyenMucController : AppController
    {
        private readonly string _funcName = "Chuyên mục văn bản";
        private readonly VbChuyenMucCache _chuyenMucCache;

        public VB_ChuyenMucController()
        {
            _chuyenMucCache = new VbChuyenMucCache();
            try
            {
                var msg = AppProcessor.Messagor.GetMessage("ChuyenMuc_Title");
                if (!string.IsNullOrEmpty(msg)) _funcName = msg;
            }
            catch { }
        }

        // GET: BackEnd/VB_ChuyenMuc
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
            var data = _chuyenMucCache.Get(out total, dataSearch);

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
            var model = new VbChuyenMucModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(VbChuyenMucModel model)
        {
            if (!ModelState.IsValid) return PartialView("_ChuyenMuc", model);
            var ret = _chuyenMucCache.Save(model);
            if (ret == -1)
            {
                ModelState.AddModelError("Ten", "[Tên] bị trùng !");
                return PartialView("_ChuyenMuc", model);
            }
            else if (ret == -2)
            {
                ModelState.AddModelError("ViTri", "[Vị trí] bị trùng !");
                return PartialView("_ChuyenMuc", model);
            }
            return Json(new { status = (ret > 0), message = CreateMessage($"{_funcName} [{model.Ten}]", EnumProcessType.Add, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error)) });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _chuyenMucCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = $"Bạn có chắc chắn muốn xóa <b>{_funcName} [{model.Ten}]</b> không?";
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(VbChuyenMucModel model)
        {
            var ret = _chuyenMucCache.Delete(model);
            if (!ret)
            {
                return Json(new { status = false, message = $"Không thể xóa [{model.Ten}] vì đang có văn bản thuộc chuyên mục này!" });
            }
            var response = CreateMessage($"{_funcName} [{model.Ten}]", EnumProcessType.Delete, EnumMsgIcon.Success);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _chuyenMucCache.GetById(id);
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
        public ActionResult Edit(VbChuyenMucModel model)
        {
            if (!ModelState.IsValid) return PartialView("_ChuyenMuc", model);
            var ret = _chuyenMucCache.Save(model);
            if (ret == -1)
            {
                ModelState.AddModelError("Ten", "[Tên] bị trùng !");
                return PartialView("_ChuyenMuc", model);
            }
            else if (ret == -2)
            {
                ModelState.AddModelError("ViTri", "[Vị trí] bị trùng !");
                return PartialView("_ChuyenMuc", model);
            }
            return Json(new { status = (ret > 0), message = CreateMessage($"{_funcName} [{model.Ten}]", EnumProcessType.Edit, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error)) });
        }
    }
}