using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TB_QuanLyRSSController : AppController
    {
        private readonly QTTBRSSCache _rssCache;
        private readonly QTTBQuanLyRSSBiz _rssBiz;
        private readonly string _userTitle = AppProcessor.Messagor.GetMessage("User_Title");

        public TB_QuanLyRSSController()
        {
            _rssCache = new QTTBRSSCache();
            _rssBiz = new QTTBQuanLyRSSBiz();
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // GET: Danh sách RSS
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
            var data = _rssCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Thêm RSS mới
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new QTTBQuanLyRSSModel
            {
                // list chứa danh sách các chuyên mục
                lst_Category_ID = _rssBiz.GetListCat()
            };
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Lưu RSS sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(QTTBQuanLyRSSModel model)
        {
            model.lst_Category_ID = _rssBiz.GetListCat();
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.URL_RSS))
                {
                    return PartialView("_EditView", model);
                }
                if (string.IsNullOrEmpty(model.News_Category_ID))
                {
                    return PartialView("_EditView", model);
                }
            }
            var id = _rssCache.Save(model, User.UserName);
            var response = CreateMessage("RSS", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Chỉnh sửa thông tin RSS
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _rssCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            model.lst_Category_ID = _rssBiz.GetListCat();
            return PartialView("_Edit", model);
        }

        /// <summary>
        /// Xử lý lưu thông tin RSS sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(QTTBQuanLyRSSModel model)
        {
            model.lst_Category_ID = _rssBiz.GetListCat();
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.URL_RSS))
                {
                    return PartialView("_EditView", model);
                }
                if (string.IsNullOrEmpty(model.News_Category_ID))
                {
                    return PartialView("_EditView", model);
                }
            }
            var id = _rssCache.Save(model, User.UserName);
            var response = CreateMessage("RSS", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa RSS
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _rssCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage("RSS",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Chuyên mục [{model.CatName}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa RSS khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QTTBQuanLyRSSModel model)
        {
            var deleted = _rssCache.Delete(model);
            var response = CreateMessage($"Chuyên mục [{model.CatName}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xem thông tin chi tiết RSS theo đường link
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ViewRSS(int id = 0)
        {
            var model = _rssCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_userTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            model.lst_Category_ID = _rssBiz.GetListCat();
            return PartialView("_ViewRSS", model);
        }
    }
}