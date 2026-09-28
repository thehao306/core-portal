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
    public class TB_NewsRelatedController : AppController
    {
        private readonly string _tinTitle = AppProcessor.Messagor.GetMessage("Title_NewsRelated");

        private readonly QTTBChuyenMucCache _chuyenMucCache;
        private readonly QTTBNewsRelatedCache _newsRelatedCache;
        private readonly QTTBNewsCache _newsCache;

        public TB_NewsRelatedController()
        {
            _chuyenMucCache = new QTTBChuyenMucCache(); 
            _newsRelatedCache = new QTTBNewsRelatedCache();
            _newsCache = new QTTBNewsCache();
        }

        /// <summary>
        /// Thêm mục tin lieen quan moiws
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add(string id)
        {
            var newsRelatedSearchModel = new QTTBNewsRelatedSearchModel
            {
                NewsID = int.Parse(id),
                ListChuyenMucs = _chuyenMucCache.GetAll()
            };

            //var model = new QTTBMucLucModel();
            //// Giá trị UniqueKey
            //model.UniqueKey = id;
            //model.lst_MucLucCha = _muclucBiz.GetAllMucLuc(id);
            return PartialView("_Add", newsRelatedSearchModel);
        }

        

        #region Thêm tin liên quan vào ds
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult AddNewsRelated(int id)
        {
            var newsModel = _newsCache.GetById(id);
            
            if (newsModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_tinTitle} ",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            var newsRelated = new QTTBNewsRelatedModel
            {
                NewsIDMap = id,
                HeadlineMap = newsModel.Headline
            };

            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Add_NewsRelated"),
               $"<b>{_tinTitle} [{newsRelated.HeadlineMap}]</b>");

            return PartialView("_AddToList", newsRelated);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult AddNewsRelated(QTTBNewsRelatedModel model)
        {
            model.HanhDong = 1;
            var deleted = _newsRelatedCache.Save(model);
            var response = CreateMessage($"{_tinTitle} [{model.HeadlineMap}]", EnumProcessType.Add,
                deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
        #endregion

        #region Xóa tin liên quan đã chọn 
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteNewsRelated(int id)
        {
            var newsModel = _newsCache.GetById(id);
            
            if (newsModel == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_tinTitle} ",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            var newsRelated = new QTTBNewsRelatedModel
            {
                NewsIDMap = id,
                HeadlineMap = newsModel.Headline
            };

            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete_NewsRelated"),
               $"<b>{_tinTitle} [{newsRelated.HeadlineMap}]</b>");


            return PartialView("_Delete", newsRelated);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QTTBNewsRelatedModel model)
        {
            model.HanhDong = 2; 
            var deleted = _newsRelatedCache.Save(model);
            var response = CreateMessage($"{_tinTitle} [{model.HeadlineMap}]", EnumProcessType.Delete,
                deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
        #endregion

        #region Lấy danh sách tin liên quan đã chọn 
        /// <summary>
        /// Lấy ds tin liên quan đã chọn
        /// </summary>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetNewsSelect(QTTBNewsRelatedSearchModel model)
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
            var data = _newsRelatedCache.Get(out total, model, dataSearch);
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }
        #endregion

        #region Lấy danh sách tin bài chưa được chọn 
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(QTTBNewsRelatedSearchModel model)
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
            var data = _newsRelatedCache.GetListTinLienQuan(out total, model, dataSearch);
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }
        #endregion
    }
}