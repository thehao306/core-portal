using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyThongBao;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class QLTBThongBaoController : AppController
    {
        private readonly string _thongBaoTitle = AppProcessor.Messagor.GetMessage("QLTBThongBao_Title");
        private readonly string _taptinTitle = AppProcessor.Messagor.GetMessage("FileName");
        private readonly QLTBThongBaoCache _thongBaoCache;
        private readonly QLTBThongBaoFileCache _thongBaoFileCache;

        public QLTBThongBaoController()
        {
            _thongBaoCache = new QLTBThongBaoCache();
            _thongBaoFileCache = new QLTBThongBaoFileCache();
        }

        #region Quản lý thông báo
        // GET: BackEnd/QLTBThongBao
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            ViewBag.Title = _thongBaoTitle;
            return View();
        }

        [HttpPost]
        [AjaxOnly]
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
            var data = _thongBaoCache.Get(out total, dataSearch);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }


        /// <summary>
        /// Thêm thông báo mới
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new QLTBThongBaoModel();
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Lưu thông báo sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(QLTBThongBaoModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_ThongBao", model);
            }
            var id = _thongBaoCache.Save(model, User.UserName);
            var response = CreateMessage($"{_thongBaoTitle} [{model.TieuDe}]", EnumProcessType.Add,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Chỉnh sửa thông tin thông báo
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _thongBaoCache.GetById(id);
            // nếu model null thì báo lỗi
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_thongBaoTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        /// <summary>
        /// Xử lý lưu thông tin thông báo sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(QLTBThongBaoModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_ThongBao", model);
            }
            var id = _thongBaoCache.Save(model, User.UserName);
            var response = CreateMessage($"{_thongBaoTitle} [{model.TieuDe}]", EnumProcessType.Edit,
                id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /// <summary>
        /// Xóa thông báo
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _thongBaoCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_thongBaoTitle} ",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_thongBaoTitle} [{ model.TieuDe}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa thông báo khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QLTBThongBaoModel model)
        {
            var deleted = _thongBaoCache.Delete(model);
            var response = CreateMessage($"{_thongBaoTitle} [{ model.TieuDe}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
        #endregion

        #region Quản lý file upload trong thông báo
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ManageFileUpload(int id)
        {
            if (id <= 0) return Json(new { status = true, message = CreateMessage($"{_thongBaoTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            var model = new QLTBThongBaoFile_UploadModel
            {
                ThongBaoId = id,
            };
            return PartialView("_DSFiles", model);
        }

        /// <summary>
        /// Load ds file
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetManageFileUpload(int id)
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
            var data = _thongBaoFileCache.Get(id, out total, dataSearch);
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Upload file đính kèm
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddFileUpload(int id = 0)
        {
            if (id <= 0) return Json(new { status = true, message = CreateMessage($"{_taptinTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            var model = new QLTBThongBaoFile_UploadModel
            {
                ThongBaoId = id
            };
            return PartialView("_DSFiles_Add", model);
        }

        /// <summary>
        /// Upload file đính kèm
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddFileUpload(QLTBThongBaoFile_UploadModel model)
        {
            // kiểm tra phải có ít nhất 1 tập tin
            if (Request.Files == null || Request.Files.Count == 0)
            {
                ModelState.AddModelError("ListFileUploads", "Dữ liệu [tập tin] bắt buộc nhập");
            }
            else
            {
                ModelState.Remove("ListFileUploads");
            }
            // valid
            if (!ModelState.IsValid) return PartialView("_DSFiles_Add_FileUpload", model);

            // lưu
            var ret = 0;
            if (Request.Files != null && Request.Files.Count > 0)
            {
                // tạo bảng và lưu tập tin: lưu ý thứ tự cột để tránh lỗi "table-valued parameter doesn't conform"
                var tbFileUpload = new DataTable();
                tbFileUpload.Columns.Add("TenFile", typeof(string)).MaxLength = 256;
                tbFileUpload.Columns.Add("NoiDung", typeof(SqlBinary));
                tbFileUpload.Columns.Add("KieuFile", typeof(string)).MaxLength = 256;
                tbFileUpload.Columns.Add("ThongBaoId", typeof(int));

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    // kiểm tra định dạng file
                    string uploadError; // [ATTT SEC-FILE-01] ly do cu the
                    if (!IsSafeUpload(file, model.UploadExtensions, out uploadError))
                    {
                        var lyDo = string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ !" : uploadError;
                        var message = CreateMessage(file.FileName + ": " + lyDo,
                            EnumProcessType.NonFormat, EnumMsgIcon.Error);
                        return Json(new { status = 0, message });
                    }
                    var dr = tbFileUpload.NewRow();
                    dr["TenFile"] = file.FileName;
                    using (var binaryReader = new BinaryReader(file.InputStream))
                    {
                        dr["NoiDung"] = binaryReader.ReadBytes(file.ContentLength);
                    }
                    dr["KieuFile"] = file.ContentType;
                    dr["ThongBaoId"] = model.ThongBaoId;
                    tbFileUpload.Rows.Add(dr);
                }
                // lưu nhiều tập tin cùng lúc
                ret = _thongBaoFileCache.SaveList(tbFileUpload);
            }
            var response = CreateMessage($"{_taptinTitle} ", EnumProcessType.Add, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = ret, message = response });
        }

        /// <summary>
        /// Xóa file upload
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteFileUpload(int id = 0)
        {
            var model = _thongBaoFileCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage("Tập tin", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Tập tin [{model.TenFile}]</b>");
            return PartialView("_DSFiles_Delete", model);
        }

        /// <summary>
        /// Xóa file upload
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteFileUpload(QLTBThongBaoFileModel model)
        {
            var deleted = _thongBaoFileCache.Delete(model);
            var response = CreateMessage($"Tập tin [{model.TenFile}]", EnumProcessType.Delete, deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
        #endregion
    }
}