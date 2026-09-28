using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TB_QuanLyChuyenMucController : AppController
    {
        private readonly QTTBChuyenMucCache _chuyenmucCache;
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");

        public TB_QuanLyChuyenMucController()
        {
            _chuyenmucCache = new QTTBChuyenMucCache();
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // GET: Danh sách Chuyên mục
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
            var data = _chuyenmucCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Chỉnh sửa thông tin chuyên mục
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(string id)
        {
            var model = _chuyenmucCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            model.LstParentID = _chuyenmucCache.GetListCat().Select(c => new QTTBDanhSachCategoryModel { CatID = c.CatID, CatName = c.CatView }).ToList();
            return PartialView("_Edit", model);
        }

        /// <summary>
        /// Xử lý lưu thông tin Chuyên mục sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(QTTBChuyenMucModel model)
        {
            model.LstParentID = _chuyenmucCache.GetListCat().Select(c => new QTTBDanhSachCategoryModel { CatID = c.CatID, CatName = c.CatView }).ToList();
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.CatID))
                {
                    return PartialView("_EditView", model);
                }
                if (string.IsNullOrEmpty(model.CatName))
                {
                    return PartialView("_EditView", model);
                }
            }
            model.CatID = EString.RemoveSpecialCharacters(model.CatID);
            var id = _chuyenmucCache.Save(model);
            var response = CreateMessage($"Chuyên mục [{model.CatName}]", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Thêm Chuyên mục mới
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new QTTBChuyenMucModel
            {
                // list chứa danh sách các chuyên mục
                LstParentID = _chuyenmucCache.GetListCat().Select(c => new QTTBDanhSachCategoryModel { CatID = c.CatID, CatName = c.CatView }).ToList()
            };
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Lưu chuyên mục sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(QTTBChuyenMucModel model)
        {
            model.LstParentID = _chuyenmucCache.GetListCat().Select(c => new QTTBDanhSachCategoryModel { CatID = c.CatID, CatName = c.CatView }).ToList();
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.CatID))
                {
                    return PartialView("_AddView", model);
                }

                if (string.IsNullOrEmpty(model.CatName))
                {
                    return PartialView("_AddView", model);
                }
            }
            // ID chuyên mục là duy nhất. Ràng buộc điều kiện bị trùng
            foreach (var valid in model.LstParentID)
            {
                if (model.CatID == valid.CatID)
                {
                    ModelState.AddModelError("CatID", "Mã chuyên mục đã tồn tại");
                    return PartialView("_AddView", model);
                }
            }
            var id = _chuyenmucCache.Save(model);
            var response = CreateMessage($"Chuyên mục [{model.CatName}]", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa Chuyên mục
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(string id)
        {
            var model = _chuyenmucCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Chuyên mục",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Chuyên mục [{model.CatName}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa chuyên mục khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QTTBChuyenMucModel model)
        {
            var deleted = _chuyenmucCache.Delete(model);
            var response = CreateMessage($"Chuyên mục [{model.CatName}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}