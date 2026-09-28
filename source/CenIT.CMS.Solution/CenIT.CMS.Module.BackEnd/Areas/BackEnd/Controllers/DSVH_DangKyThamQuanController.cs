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
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_DangKyThamQuanController : AppController
    {
        private readonly DSVH_DangKyThamQuanCache _DangKyThamQuanCache = new DSVH_DangKyThamQuanCache();
        private readonly string _fileDangKyThamQuanFolderPath = ConfigurationManager.AppSettings["AppFileDangKyThamQuanFolder_Path"];
        private readonly string _maximumApprovedPerDay = ConfigurationManager.AppSettings["Maximum_Approved_Per_Day"];

        private readonly string _DangKyThamQuanTitle = AppProcessor.Messagor.GetMessage("DangKyThamQuan_Title");

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            var model = new SearchDangKyThamQuanModel();
            return View(model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(SearchDangKyThamQuanModel model)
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
            bool? status = null;

            if (model.Status == "1") status = true;
            else if (model.Status == "0") status = false;
            var data = _DangKyThamQuanCache.Get(out total, status, dataSearch);
            var config = new SysConfigCache()
                .GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")
                ?.ConfigValue;
            foreach (var item in data)
            {
                if (!string.IsNullOrEmpty(config))
                {
                    item.diaDiemThamQuanModels =
                        JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config)
                        ?? new List<DiaDiemThamQuanModel>();
                }

                if (!string.IsNullOrEmpty(item.DiemThamQuanIDs)
                    && item.diaDiemThamQuanModels != null)
                {
                    var ids = item.DiemThamQuanIDs.Split(';');

                    var names = new List<string>();

                    foreach (var d in ids)
                    {
                        int idDiaDiem;

                        if (int.TryParse(d, out idDiaDiem))
                        {
                            var item1 = item.diaDiemThamQuanModels
                                .FirstOrDefault(x => x.ID == idDiaDiem);

                            if (item1 != null)
                                names.Add(item1.Ten);
                        }
                    }

                    item.DiaDiemThamQuanTexts = string.Join(", ", names);
                }
            }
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
            var model = new DSVH_DangKyThamQuanModel();
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;

            if (!string.IsNullOrEmpty(config))
            {
                model.diaDiemThamQuanModels = JsonConvert
                    .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(DSVH_DangKyThamQuanModel model)
        {
            if (!ModelState.IsValid)
            {
                var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;

                if (!string.IsNullOrEmpty(config))
                {
                    model.diaDiemThamQuanModels = JsonConvert
                        .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
                }
                return PartialView("_DangKyThamQuan", model);
            }

            if (model.FileCongVan != null && model.FileCongVan.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf" };
                var extension = Path.GetExtension(model.FileCongVan.FileName).ToLower();

                // Check đuôi file
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new
                    {
                        status = false,
                        message = "Chỉ cho phép upload file PDF"
                    }, JsonRequestBehavior.AllowGet);
                }

                var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileCongVan.FileName);

                // Lấy đường dẫn vật lý
                var absoluteFolderPath = HostingEnvironment.MapPath(_fileDangKyThamQuanFolderPath);
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // Lưu file
                var fullPath = Path.Combine(absoluteFolderPath, fileName);
                model.FileCongVan.SaveAs(fullPath);

                // Gán URL để lưu DB
                model.UrlCongVan = $"{_fileDangKyThamQuanFolderPath}/{fileName}";
            }

            string response;

            var result = _DangKyThamQuanCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _DangKyThamQuanCache.GetById(id);
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;

            if (!string.IsNullOrEmpty(config))
            {
                model.diaDiemThamQuanModels = JsonConvert
                    .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_DangKyThamQuanTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(DSVH_DangKyThamQuanModel model)
        {
            if (!ModelState.IsValid)
            {
                var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;

                if (!string.IsNullOrEmpty(config))
                {
                    model.diaDiemThamQuanModels = JsonConvert
                        .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
                }
                return PartialView("_DangKyThamQuan", model);
            }

            if (model.FileCongVan != null && model.FileCongVan.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf" };
                var extension = Path.GetExtension(model.FileCongVan.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new
                    {
                        status = false,
                        message = "Chỉ cho phép upload file PDF"
                    }, JsonRequestBehavior.AllowGet);
                }

                // Tạo tên file mới
                var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileCongVan.FileName);

                var absoluteFolderPath = HostingEnvironment.MapPath(_fileDangKyThamQuanFolderPath);
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // ===== XOÁ FILE CŨ (NẾU CÓ) =====
                if (!string.IsNullOrEmpty(model.UrlCongVan))
                {
                    var oldFilePath = HostingEnvironment.MapPath(model.UrlCongVan);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Lưu file mới
                var fullPath = Path.Combine(absoluteFolderPath, fileName);
                model.FileCongVan.SaveAs(fullPath);

                // Gán URL mới
                model.UrlCongVan = $"{_fileDangKyThamQuanFolderPath}/{fileName}";
            }

            string response;

            var result = _DangKyThamQuanCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _DangKyThamQuanCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_DangKyThamQuanTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"{_DangKyThamQuanTitle} [{model.TenTruong}]");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(DSVH_DangKyThamQuanModel model)
        {
            var deleted = _DangKyThamQuanCache.Delete(model, User.UserName);

            if (deleted == -8)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"Không thể xóa. {_DangKyThamQuanTitle} [{model.TenTruong}] đã được sử dụng",
                    EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Approve(int id)
        {
            var model = _DangKyThamQuanCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_DangKyThamQuanTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Approve"),
                $"{_DangKyThamQuanTitle} [{model.TenTruong}]");

            return PartialView("_Approve", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Approve(DSVH_DangKyThamQuanModel model)
        {
            int maximum;
            if (!int.TryParse(_maximumApprovedPerDay, out maximum))
            {
                maximum = 1;
            }

            string response;

            var deleted = _DangKyThamQuanCache.Approve(model, maximum, User.UserName);

            if (deleted == -1)
                response = CreateMessage($"{_DangKyThamQuanTitle}",
                    EnumProcessType.DataLimit,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Approve,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }
    }
}