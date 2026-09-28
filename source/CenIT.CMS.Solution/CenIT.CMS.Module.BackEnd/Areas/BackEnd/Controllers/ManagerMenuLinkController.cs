using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuLink;
using CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuLink;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuLink;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ManagerMenuLinkController : AppController
    {
        // BL CL của group menu
        private readonly GroupMenuLinkCache _groupCache;
        // BL CL của link menu
        private readonly MenuLinkBiz _linkBiz;
        private readonly MenuLinkCache _linkCache;
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");

        public ManagerMenuLinkController()
        {
            _groupCache = new GroupMenuLinkCache();
            _linkBiz = new MenuLinkBiz();
            _linkCache = new MenuLinkCache();
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // GET: Danh sách Group menu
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
            var data = _groupCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Thêm Menu mới
        /// </summary>
        ///  <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new GroupMenuLinkModel();
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Lưu menu sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(GroupMenuLinkModel model)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.NameGroup))
                {
                    return PartialView("_EditView", model);
                }
            }
            var id = _groupCache.Save(model);
            var response = CreateMessage($"Menu [{model.NameGroup}]", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Chỉnh sửa menu header
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _groupCache.GetById(id);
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
        /// Xử lý lưu menu sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(GroupMenuLinkModel model)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.NameGroup))
                {
                    return PartialView("_EditView", model);
                }
            }
            var id = _groupCache.Save(model);
            var response = CreateMessage($"Menu [{model.NameGroup}]", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa Menu
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _groupCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Menu",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Menu [{model.NameGroup}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa menu khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(GroupMenuLinkModel model)
        {
            var deleted = _groupCache.Delete(model);
            var response = CreateMessage($"Menu [{model.NameGroup}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Hiển thị popup chứa bảng link menu
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit | EnumActionType.Add)]
        public ActionResult LinkMenu(int id)
        {
            var model = _groupCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_LinkMenu", model);
        }

        /// <summary>
        /// Hiển thị danh sách link menu
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        // GET: Danh sách Group menu
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetMenuLink(GroupMenuLinkModel model)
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
            var data = _linkCache.Get(out total, model.MenuGroup_ID, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Chỉnh sửa menu liên kết
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult EditLinkMenu(int id)
        {
            var model = _linkCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            model.lst_ParentID = _linkBiz.GetAllMenu();
            return PartialView("_EditLink", model);
        }

        /// <summary>
        /// Xử lý lưu menu liên kết sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult EditLinkMenu(MenuLinkModel model)
        {
            model.lst_ParentID = _linkBiz.GetAllMenu();
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.NameMenu))
                {
                    return PartialView("_EditLinkView", model);
                }
            }
            var id = _linkCache.Save(model);
            var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa Menu Liên kết
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteLinkMenu(int id)
        {
            var model = _linkCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Menu",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Menu [{model.NameMenu}]</b>");
            return PartialView("_DeleteLink", model);
        }

        /// <summary>
        /// Xử lý xóa menu khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteLinkMenu(MenuLinkModel model)
        {
            var deleted = _linkCache.Delete(model);
            var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Thêm Menu liên kết mới
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddLinkMenu(int id)
        {
            var model = new MenuLinkModel
            {
                // Giá trị group id
                MenuGroup_ID = id,
                lst_ParentID = _linkBiz.GetAllMenu()
            };
            return PartialView("_AddLink", model);
        }

        /// <summary>
        /// Lưu menu liên kết sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddLinkMenu(MenuLinkModel model)
        {
            model.lst_ParentID = _linkBiz.GetAllMenu();
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.NameMenu))
                {
                    return PartialView("_EditLinkView", model);
                }
            }
            var id = _linkCache.Save(model);
            var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}