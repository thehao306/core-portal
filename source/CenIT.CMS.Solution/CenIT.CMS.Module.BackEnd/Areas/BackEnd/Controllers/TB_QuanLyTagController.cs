using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TB_QuanLyTagController : AppController
    {
        private readonly QTTBQuanLyTagCache _tagCache;
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");

        public TB_QuanLyTagController()
        {
            _tagCache = new QTTBQuanLyTagCache();
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // GET: Danh sách Tag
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
            var data = _tagCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Thêm tag mới
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new QTTBQuanLyTagModel();
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Lưu tag sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(QTTBQuanLyTagModel model)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.TagsName))
                {
                    return PartialView("_EditView", model);
                }
            }
            var id = _tagCache.Save(model, User.UserName);
            var response = CreateMessage($"Tag [{model.TagsName}]", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Chỉnh sửa thông tin tag
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _tagCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        /// <summary>
        /// Xử lý lưu thông tin tag sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(QTTBQuanLyTagModel model)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.TagsName))
                {
                    return PartialView("_EditView", model);
                }
            }
            var id = _tagCache.Save(model, User.UserName);
            var response = CreateMessage($"Tag [{model.TagsName}]", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa Tag
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _tagCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Tag",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Tag[{ model.TagsName}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa tag khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QTTBQuanLyTagModel model)
        {
            var deleted = _tagCache.Delete(model);
            var response = CreateMessage($"Tag[{ model.TagsName}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}