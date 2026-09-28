using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using System.Linq;
using System.Configuration;
using System.Web.Hosting;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;
using CenIT.CMS.Core.Helper;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_TinTaiChinhController : AppController
    {
        private readonly Cate_TinTaiChinhCache _TinTaiChinhCache = new Cate_TinTaiChinhCache();
        private readonly Cate_LoaiTaiChinhCache _LoaiTaiChinhCache = new Cate_LoaiTaiChinhCache();
        private readonly string _tinTaiChinhFolderPath = ConfigurationManager.AppSettings["AppFileTinTaiChinhFolder_Path"];

        private readonly string _TinTaiChinhTitle = AppProcessor.Messagor.GetMessage("TinTaiChinh_Title");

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
                PageSize = pageSize,
            };
            int total;
            var data = _TinTaiChinhCache.Get(out total, null, dataSearch, model.LanguageKey);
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
            var model = new Cate_TinTaiChinhModel();
            model.FileOrLink = 1;
            model.NgayCongKhai = DateTime.Now;
            model.ListLoaiTaiChinh = _LoaiTaiChinhCache.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Text = d.TenLoaiTaiChinh,
                        Value = d.LoaiTaiChinh_ID.ToString()
                    }).ToList();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(Cate_TinTaiChinhModel model)
        {
            if (!ModelState.IsValid)
            {
                model.FileOrLink = 1;
                model.ListLoaiTaiChinh = _LoaiTaiChinhCache.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Text = d.TenLoaiTaiChinh,
                        Value = d.LoaiTaiChinh_ID.ToString()
                    }).ToList();
                return PartialView("_TinTaiChinh", model);
            }

            if (model.FileDinhKem != null && model.FileDinhKem.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf" };
                var extension = Path.GetExtension(model.FileDinhKem.FileName).ToLower();

                // Check đuôi file
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new
                    {
                        status = false,
                        message = "Chỉ cho phép upload file PDF"
                    }, JsonRequestBehavior.AllowGet);
                }

                var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileDinhKem.FileName);

                // Lấy đường dẫn vật lý
                var absoluteFolderPath = HostingEnvironment.MapPath(_tinTaiChinhFolderPath);
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // Lưu file
                var fullPath = Path.Combine(absoluteFolderPath, fileName);
                model.FileDinhKem.SaveAs(fullPath);

                // Gán URL để lưu DB
                model.UrlFileOrLink = $"{_tinTaiChinhFolderPath}/{fileName}";
            }

            string response;

            var result = _TinTaiChinhCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _TinTaiChinhCache.GetById(id);
            model.ListLoaiTaiChinh = _LoaiTaiChinhCache.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Text = d.TenLoaiTaiChinh,
                        Value = d.LoaiTaiChinh_ID.ToString()
                    }).ToList();
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_TinTaiChinhTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(Cate_TinTaiChinhModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ListLoaiTaiChinh = _LoaiTaiChinhCache.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Text = d.TenLoaiTaiChinh,
                        Value = d.LoaiTaiChinh_ID.ToString()
                    }).ToList();
                return PartialView("_TinTaiChinh", model);
            }

            if (model.FileDinhKem != null && model.FileDinhKem.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf" };
                var extension = Path.GetExtension(model.FileDinhKem.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new
                    {
                        status = false,
                        message = "Chỉ cho phép upload file PDF"
                    }, JsonRequestBehavior.AllowGet);
                }

                // Tạo tên file mới
                var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileDinhKem.FileName);

                var absoluteFolderPath = HostingEnvironment.MapPath(_tinTaiChinhFolderPath);
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // ===== XOÁ FILE CŨ (NẾU CÓ) =====
                if (!string.IsNullOrEmpty(model.UrlFileOrLink))
                {
                    var oldFilePath = HostingEnvironment.MapPath(model.UrlFileOrLink);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Lưu file mới
                var fullPath = Path.Combine(absoluteFolderPath, fileName);
                model.FileDinhKem.SaveAs(fullPath);

                // Gán URL mới
                model.UrlFileOrLink = $"{_tinTaiChinhFolderPath}/{fileName}";
            }

            string response;

            var result = _TinTaiChinhCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _TinTaiChinhCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_TinTaiChinhTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"{_TinTaiChinhTitle} [{model.TieuDe}]");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Cate_TinTaiChinhModel model)
        {
            var deleted = _TinTaiChinhCache.Delete(model, User.UserName);

            if (deleted == -8)
            {
                return Json(new { status = true, message = CreateMessage($"Không thể xóa. {_TinTaiChinhTitle} [{model.TieuDe}] đã được sử dụng",
                    EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
  
    }
}