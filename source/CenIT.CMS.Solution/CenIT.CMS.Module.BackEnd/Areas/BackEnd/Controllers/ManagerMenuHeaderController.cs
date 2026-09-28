using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ManagerMenuHeaderController : AppController
    {
        private readonly MenuHeaderBiz _headerBiz;
        private readonly MenuHeaderCache _headerCache;
        private readonly SysPageCache _sysPageCache;
        private readonly QTTBChuyenMucCache _chuyenMucCache;
        private readonly VbNoiBanHanhCache _noiBanHanhVBCache;

        private readonly string _objTitle = "Menu";

        public ManagerMenuHeaderController()
        {
            _headerBiz = new MenuHeaderBiz();
            _headerCache = new MenuHeaderCache();
            _sysPageCache = new SysPageCache();
            _chuyenMucCache = new QTTBChuyenMucCache();
            _noiBanHanhVBCache = new VbNoiBanHanhCache();
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            SearchHeadMenuModel model = new SearchHeadMenuModel
            {
                ListMenus = _headerCache.GetAll().Select(m => new SelectListItem { Text = m.NameView, Value = m.Menu_ID.ToString(), Group = new SelectListGroup { Name = m.UseFor == "HORIZONTAL" ? AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal") : AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical") } }).ToList()
            };
            return View(model);
        }

        // GET: Danh sách Menu
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(SearchHeadMenuModel model)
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
            var data = _headerCache.Get(out total, model.ParentId, model.UseFor, model.StatusShow, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Thêm Menu Header mới
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new MenuHeaderModel
            {
                // list chứa danh sách các menu
                LstParentID = _headerBiz.GetAllMenu(),
                ListMenus = _headerCache.GetAll().Select(m => new SelectListItem { Text = m.NameView, Value = m.Menu_ID.ToString(), Group = new SelectListGroup { Name = m.UseFor == "HORIZONTAL" ? AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal") : AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical") } }).ToList(),
                chuyenMucs = _chuyenMucCache.GetAll(),
                sysPages = _sysPageCache.GetAll(),
                noiBanHanhVBs = _noiBanHanhVBCache.GetAll()
            };
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Lưu chuyên mục sau khi thêm mới
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(MenuHeaderModel model)
        {
            if (!ModelState.IsValid)
            {
                model.chuyenMucs = _chuyenMucCache.GetAll();
                model.sysPages = _sysPageCache.GetAll();
                model.noiBanHanhVBs = _noiBanHanhVBCache.GetAll();
                model.LstParentID = _headerBiz.GetAllMenu();
                model.ListMenus = _headerCache.GetAll().Select(m => new SelectListItem
                {
                    Text = m.NameView,
                    Value = m.Menu_ID.ToString(),
                    Group = new SelectListGroup
                    {
                        Name = m.UseFor == "HORIZONTAL"
                            ? AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal")
                            : AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical")
                    }
                }).ToList();
                return PartialView("_HeadMenu", model);
            }
            // Nếu vị trí <= 0 thì sẽ mặc định là 1
            if (model.Position <= 0)
            {
                model.Position = 1.0;
            }
            var id = _headerCache.Save(model);
            var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }


        ///// <summary>
        ///// render lại menu cha
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[ActionType(Type = EnumActionType.Add)]
        //public ActionResult menucha(MenuHeaderModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        model.chuyenMucs = _chuyenMucCache.GetAll();
        //        model.sysPages = _sysPageCache.GetAll();
        //        model.noiBanHanhVBs = _noiBanHanhVBCache.GetAll();
        //        model.LstParentID = _headerBiz.GetAllMenu();
        //        model.ListMenus = _headerCache.GetAll().Select(m => new SelectListItem
        //        {
        //            Text = m.NameView,
        //            Value = m.Menu_ID.ToString(),
        //            Group = new SelectListGroup
        //            {
        //                Name = m.UseFor == "HORIZONTAL"
        //                    ? AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal")
        //                    : AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical")
        //            }
        //        }).ToList();
        //        return PartialView("_HeadMenu", model);
        //    }
        //    // Nếu vị trí <= 0 thì sẽ mặc định là 1
        //    if (model.Position <= 0)
        //    {
        //        model.Position = 1.0;
        //    }
        //    var id = _headerCache.Save(model);
        //    var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Add,
        //        id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
        //    return Json(new { status = true, message = response });
        //}


        /// <summary>
        /// Chỉnh sửa menu header
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _headerCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_objTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            model.LstParentID = _headerBiz.GetAllMenu();
            model.ListMenus = _headerCache.GetAll().Select(m => new SelectListItem
            {
                Text = m.NameView,
                Value = m.Menu_ID.ToString(),
                Group = new SelectListGroup
                {
                    Name = m.UseFor == "HORIZONTAL"
                        ? AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal")
                        : AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical")
                }
            }).ToList();
            model.chuyenMucs = _chuyenMucCache.GetAll();
            model.sysPages = _sysPageCache.GetAll();
            model.noiBanHanhVBs = _noiBanHanhVBCache.GetAll();
            return PartialView("_Edit", model);
        }

        /// <summary>
        /// Xử lý lưu header menu sau khi chỉnh sửa
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(MenuHeaderModel model)
        {
            if (!ModelState.IsValid)
            {
                model.chuyenMucs = _chuyenMucCache.GetAll();
                model.sysPages = _sysPageCache.GetAll();
                model.noiBanHanhVBs = _noiBanHanhVBCache.GetAll();
                model.LstParentID = _headerBiz.GetAllMenu();
                model.ListMenus = _headerCache.GetAll().Select(m => new SelectListItem
                {
                    Text = m.NameView,
                    Value = m.Menu_ID.ToString(),
                    Group = new SelectListGroup
                    {
                        Name = m.UseFor == "HORIZONTAL"
                            ? AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Horizontal")
                            : AppProcessor.Messagor.GetMessage("HeadMenu_UseFor_Vertical")
                    }
                }).ToList();

                return PartialView("_HeadMenuEdit", model);
            }
            var id = _headerCache.Save(model);
            var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa Menu
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _headerCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Menu",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Menu [{model.NameMenu}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa menu khi nhấn nút xóa
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(MenuHeaderModel model)
        {
            var deleted = _headerCache.Delete(model);
            var response = CreateMessage($"Menu [{model.NameMenu}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}