using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using System.Data.SqlTypes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class VB_VanBanController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("VanBan_Title");
        private readonly VbVanBanCache _vanBanCache;
        private readonly VbLoaiVanBanCache _loaiVanBanCache;
        private readonly VbLinhVucCache _linhVucCache;
        private readonly VbNoiBanHanhCache _noiBanHanhCache;
        private readonly VbFileUploadCache _fileUploadCache;
        private readonly VbChuyenMucCache _chuyenMucCache;

        public VB_VanBanController()
        {
            _vanBanCache = new VbVanBanCache();
            _loaiVanBanCache = new VbLoaiVanBanCache();
            _linhVucCache = new VbLinhVucCache();
            _noiBanHanhCache = new VbNoiBanHanhCache();
            _fileUploadCache = new VbFileUploadCache();
            _chuyenMucCache = new VbChuyenMucCache();
        }

        // GET: BackEnd/VB_VanBan
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            var vanBanSearchModel = new VanBanSearchModel
            {
                ListLoaiVanBans = _loaiVanBanCache.GetAll(),
                ListNamPhatHanhs = _vanBanCache.GetAllNamPhatHanh(),
                ListLinhVucs = _linhVucCache.GetAll(),
                ListNoiBanHanhs = _noiBanHanhCache.GetAll(),
                ListChuyenMucs = _chuyenMucCache.GetAll()
            };
            return View(vanBanSearchModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(VanBanSearchModel vanBanSearchModel)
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
            var data = _vanBanCache.Get(out total, dataSearch, vanBanSearchModel, null);
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new VbVanBanModel
            {
                VBID = 0,
                NgayPhatHanh = DateTime.Today,
                ListLoaiVanBans = _loaiVanBanCache.GetAll(),
                ListNoiBanHanhs = _noiBanHanhCache.GetAll(),
                ListLinhVucs = _linhVucCache.GetAll(),
                ListChuyenMucs = _chuyenMucCache.GetAll()
            };
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateInput(false)]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(VbVanBanModel model)
        {
            model.ListLoaiVanBans = _loaiVanBanCache.GetAll();
            model.ListNoiBanHanhs = _noiBanHanhCache.GetAll();
            model.ListLinhVucs = _linhVucCache.GetAll();
            model.ListChuyenMucs = _chuyenMucCache.GetAll();
            model.NguoiCapNhat = User.UserId;
            // valid
            if (!ModelState.IsValid) return PartialView("_VanBan", model);

            var tbLinhVucVB = new DataTable();
            tbLinhVucVB.Columns.Add("VBID", typeof(int));
            tbLinhVucVB.Columns.Add("LinhVucID", typeof(int));
            if (model.SelectedLinhVucIds != null)
            {
                foreach (string id in model.SelectedLinhVucIds)
                {
                    var dr = tbLinhVucVB.NewRow();
                    dr["VBID"] = model.VBID;
                    dr["LinhVucID"] = int.Parse(id);
                    tbLinhVucVB.Rows.Add(dr);
                }
            }
            // lưu văn bản
            var ret = _vanBanCache.Save(model, tbLinhVucVB);
            /*
            // kiểm tra bị trùng số ký hiệu
            if (ret == -1)
            {
                ModelState.AddModelError("SoKyHieu", "[Số ký hiệu] bị trùng");
                return PartialView("_VanBan", model);
            }
            */

            // luu file dinh kem
            var countFiles = Request.Files.Count;
            if (countFiles > 0)
            {
                // tạo bảng và lưu tập tin lên server
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    // kiểm tra định dạng file
                    string uploadError; // [ATTT SEC-FILE-01] ly do cu the
                    if (!IsSafeUpload(file, model.UploadExtensions, out uploadError))
                    {
                        var lyDo = string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ !" : uploadError;
                        var message = CreateMessage(file.FileName + ": " + lyDo,
                            EnumProcessType.NonFormat, EnumMsgIcon.Error);
                        return Json(new { status = 0, message });
                    }
                    byte[] noidung;
                    using (var binaryReader = new BinaryReader(file.InputStream))
                    {
                        noidung = binaryReader.ReadBytes(file.ContentLength);
                    }
                    _fileUploadCache.Save(new VbFileUploadModel
                    {
                        VBID = ret,
                        Ten = file.FileName,
                        KieuFile = file.ContentType,
                        NoiDung = noidung,
                    });
                }
            }
            var response = CreateMessage($"{_funcName}", EnumProcessType.Add, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = ret, message = response, alias = "Add", idVB = ret });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _vanBanCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            model.ListLoaiVanBans = _loaiVanBanCache.GetAll();
            model.ListNoiBanHanhs = _noiBanHanhCache.GetAll();
            model.ListLinhVucs = _linhVucCache.GetAll();
            model.ListChuyenMucs = _chuyenMucCache.GetAll();
            //model.ListLinhVucs = _linhVucCache.GetAllByVBID(model.VBID);
            model.ListFileUploads = _fileUploadCache.GetByVBID(model.VBID);
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateInput(false)]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(VbVanBanModel model)
        {
            model.ListLoaiVanBans = _loaiVanBanCache.GetAll();
            model.ListNoiBanHanhs = _noiBanHanhCache.GetAll();
            model.ListLinhVucs = _linhVucCache.GetAll();
            model.ListChuyenMucs = _chuyenMucCache.GetAll();
            model.NguoiCapNhat = User.UserId;
            model.ListFileUploads = _fileUploadCache.GetByVBID(model.VBID);
            // valid
            if (!ModelState.IsValid) return PartialView("_VanBan", model);

            var tbLinhVucVB = new DataTable();
            tbLinhVucVB.Columns.Add("VBID", typeof(int));
            tbLinhVucVB.Columns.Add("LinhVucID", typeof(int));
            if (model.SelectedLinhVucIds != null)
            {
                foreach (string id in model.SelectedLinhVucIds)
                {
                    var dr = tbLinhVucVB.NewRow();
                    dr["VBID"] = model.VBID;
                    dr["LinhVucID"] = int.Parse(id);
                    tbLinhVucVB.Rows.Add(dr);
                }
            }
            // lưu
            var ret = _vanBanCache.Save(model, tbLinhVucVB);
            /*
            // kiểm tra bị trùng số ký hiệu
            if (ret == -1)
            {
                ModelState.AddModelError("SoKyHieu", "[Số ký hiệu] bị trùng");
                return PartialView("_VanBan", model);
            }
            */

            var response = CreateMessage($"{_funcName} [{model.SoKyHieu}]", EnumProcessType.Edit, ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = ret, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _vanBanCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.SoKyHieu}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(VbVanBanModel model)
        {
            var deleted = _vanBanCache.Delete(model);
            var message = CreateMessage($"{_funcName} [{model.SoKyHieu}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = deleted, message });
        }

        ///////////// QUẢN LÝ TẬP TIN ĐÍNH KÈM /////////////

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ManageFileUpload(int id = 0)
        {
            if (id <= 0) return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            var model = new FileUploadViewModel
            {
                VBID = id,
                ListFileUploads = _fileUploadCache.GetByVBID(id)
            };
            return PartialView("_ManageFileUpload", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetFileUploadByVBID(int VBID)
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
            var data = _fileUploadCache.GetListByVBID(VBID, out total, dataSearch);
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        //[AllowAnonymous]
        [ActionType(Type = EnumActionType.View)]
        public FileResult DownloadFileUpload(int id)
        {
            Response.Headers.Add("Access-Control-Allow-Origin", "*"); // download setting
            var data = _fileUploadCache.GetById(id);
            if (data != null)
            {
                _vanBanCache.AddDownload(id);
            }
            byte[] fileBytes = data?.NoiDung;
            var fileName = data?.Ten;
            return File(fileBytes, data?.KieuFile, fileName);
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddFileUpload(int VBID = 0)
        {
            if (VBID <= 0) return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            var model = new FileUploadViewModel
            {
                VBID = VBID
            };
            return PartialView("_AddFileUpload", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddFileUpload(FileUploadViewModel model)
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
            if (!ModelState.IsValid) return PartialView("_FileUpload", model);

            // lưu
            var ret = 0;
            if (Request.Files != null && Request.Files.Count > 0)
            {
                // tạo bảng và lưu tập tin: lưu ý thứ tự cột để tránh lỗi "table-valued parameter doesn't conform"
                var tbFileUpload = new DataTable();
                tbFileUpload.Columns.Add("Ten", typeof(string)).MaxLength = 256;
                tbFileUpload.Columns.Add("NoiDung", typeof(SqlBinary));
                tbFileUpload.Columns.Add("KieuFile", typeof(string)).MaxLength = 256;
                tbFileUpload.Columns.Add("VBID", typeof(int));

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
                    dr["Ten"] = file.FileName;
                    using (var binaryReader = new BinaryReader(file.InputStream))
                    {
                        dr["NoiDung"] = binaryReader.ReadBytes(file.ContentLength);
                    }
                    dr["KieuFile"] = file.ContentType;
                    dr["VBID"] = model.VBID;
                    tbFileUpload.Rows.Add(dr);
                }
                // lưu nhiều tập tin cùng lúc
                ret = _fileUploadCache.SaveList(tbFileUpload);
            }
            var response = CreateMessage("Tập tin", EnumProcessType.Add, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = ret, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteFileUpload(int id = 0)
        {
            var model = _fileUploadCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage("Tập tin", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Tập tin [{model.Ten}]</b>");
            return PartialView("_DeleteFileUpload", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteFileUpload(VbFileUploadModel model)
        {
            var deleted = _fileUploadCache.Delete(model);
            var response = CreateMessage($"Tập tin [{model.Ten}]", EnumProcessType.Delete, deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}