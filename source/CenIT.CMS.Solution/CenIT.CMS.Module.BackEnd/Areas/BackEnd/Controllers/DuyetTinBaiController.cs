using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DuyetTinBaiController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Title_BaiViet");
        private readonly QTTBNewsCache _newsCache;
        private readonly NewsLog _saveLog;

        public DuyetTinBaiController()
        {
            _newsCache = new QTTBNewsCache();
            _saveLog = new NewsLog();
        }

        #region Duyệt tin bài

        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult DuyetTin(int id)
        {
            var model = _newsCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Duyet"),
                $" <b>[{model.Headline}]</b>");
            return PartialView("_DuyetTinBai", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult DuyetTin(QTTBNewsModel model)
        {
            var result = _newsCache.UpdateStatus(model, 1);
            _saveLog.AddLog(model.ID, 3, result > 0 ? 1 : 2, User.UserName);
            var response = CreateMessage($"Chuyển sang trạng thái [Đã duyệt]", EnumProcessType.NonFormat,
                result > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion

        #region Không duyệt tin bài

        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult KhongDuyetTin(int id)
        {
            var model = _newsCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_KhongDuyet"),
                $" <b>[{model.Headline}]</b>");
            return PartialView("_KhongDuyetTinBai", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult KhongDuyetTin(QTTBNewsModel model)
        {
            var result = _newsCache.UpdateStatus(model, 2);
            _saveLog.AddLog(model.ID, 4, result > 0 ? 1 : 2, User.UserName);
            var response = CreateMessage($"Đã chuyển sang trạng thái [Không duyệt]", EnumProcessType.NonFormat,
                result > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion

        #region Chờ duyệt tin bài

        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult ChoDuyetTin(int id)
        {
            var model = _newsCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_ChoDuyet"),
                $" <b>[{model.Headline}]</b>");
            return PartialView("_ChoDuyetTinBai", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult ChoDuyetTin(QTTBNewsModel model)
        {
            var result = _newsCache.UpdateStatus(model, 0);
            _saveLog.AddLog(model.ID, 4, result > 0 ? 1 : 2, User.UserName);
            var response = CreateMessage($"Đã chuyển sang trạng thái [Chờ duyệt]", EnumProcessType.NonFormat,
                result > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion
    }
}