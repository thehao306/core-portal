using CenIT.CMS.Core.Helper;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_TinTaiChinhController : AppController
    {
        private readonly Cate_TinTaiChinhCache _TinTaiChinhCache = new Cate_TinTaiChinhCache();
        private readonly Cate_LoaiTaiChinhCache _LoaiTaiChinhCache = new Cate_LoaiTaiChinhCache();
        private readonly string _tinTaiChinhFolderPath = ConfigurationManager.AppSettings["AppFileTinTaiChinhFolder_Path"] ?? "/Contents/files/TinTaiChinh";

        private readonly string _TinTaiChinhTitle = AppProcessor.Messagor.GetMessage("TinTaiChinh_Title");

        private List<SelectListItem> GetSelectListLoaiTaiChinh()
        {
            try
            {
                var list = _LoaiTaiChinhCache.GetAll() ?? new List<Cate_LoaiTaiChinhModel>();
                return list.Select(d => new SelectListItem
                {
                    Text = d.TenLoaiTaiChinh,
                    Value = d.LoaiTaiChinh_ID.ToString()
                }).ToList();
            }
            catch (Exception)
            {
                return new List<SelectListItem>();
            }
        }

        private static bool IsSafeExternalOrRelativeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return true;
            var trimmed = url.Trim();
            if (trimmed.StartsWith("/", StringComparison.Ordinal)) return true;
            Uri uri;
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out uri))
            {
                return string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        private void TryDeleteOldLocalFile(string oldVirtualUrl)
        {
            if (string.IsNullOrWhiteSpace(oldVirtualUrl)) return;
            var trimmed = oldVirtualUrl.Trim();
            if (!trimmed.StartsWith(_tinTaiChinhFolderPath.TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                var baseDir = HostingEnvironment.MapPath(_tinTaiChinhFolderPath);
                var oldFilePath = HostingEnvironment.MapPath(trimmed);
                if (string.IsNullOrEmpty(baseDir) || string.IsNullOrEmpty(oldFilePath)) return;

                var fullBase = Path.GetFullPath(baseDir);
                var fullOld = Path.GetFullPath(oldFilePath);
                if (fullOld.StartsWith(fullBase, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(fullOld))
                {
                    System.IO.File.Delete(fullOld);
                }
            }
            catch
            {
                // Bỏ qua nếu đường dẫn file cũ không hợp lệ hoặc đã bị xóa
            }
        }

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
            int draw;
            int.TryParse(Request.Form.GetValues("draw")?[0], out draw);
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            int startRec;
            int.TryParse(Request.Form.GetValues("start")?[0], out startRec);
            int pageSize;
            int.TryParse(Request.Form.GetValues("length")?[0], out pageSize);
            if (startRec < 0) startRec = 0;
            if (pageSize <= 0) pageSize = 10;

            var tuKhoa = model?.TuKhoa;
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrWhiteSpace(tuKhoa) ? (string.IsNullOrWhiteSpace(search) ? null : search.Trim()) : tuKhoa.Trim(),
                Order = string.IsNullOrWhiteSpace(order) ? "0" : order,
                OrderDir = string.Equals(orderDir, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC",
                StartIndex = startRec,
                PageSize = pageSize
            };

            try
            {
                int total;
                var data = _TinTaiChinhCache.Get(out total, null, dataSearch, model?.LanguageKey) ?? new List<Cate_TinTaiChinhModel>();
                return Json(
                    new { draw, recordsTotal = total, recordsFiltered = total, data },
                    JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(
                    new { draw, recordsTotal = 0, recordsFiltered = 0, data = new List<Cate_TinTaiChinhModel>(), error = "Không thể tải dữ liệu tin tài chính." },
                    JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new Cate_TinTaiChinhModel
            {
                FileOrLink = 1,
                NgayCongKhai = DateTime.Now,
                ListLoaiTaiChinh = GetSelectListLoaiTaiChinh()
            };
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(Cate_TinTaiChinhModel model)
        {
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_TinTaiChinhTitle}", EnumProcessType.Add, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            if (model.NgayCongKhai < new DateTime(1900, 1, 1))
            {
                model.NgayCongKhai = DateTime.Now;
                ModelState.Remove("NgayCongKhai");
            }

            if (!ModelState.IsValid)
            {
                if (model.FileOrLink != 1 && model.FileOrLink != 2) model.FileOrLink = 1;
                model.ListLoaiTaiChinh = GetSelectListLoaiTaiChinh();
                return PartialView("_TinTaiChinh", model);
            }

            if (model.FileOrLink == 2 && !IsSafeExternalOrRelativeUrl(model.UrlFileOrLink))
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage("Đường dẫn không hợp lệ (chỉ chấp nhận http://, https:// hoặc đường dẫn nội bộ).", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                if (model.FileOrLink == 1 && model.FileDinhKem != null && model.FileDinhKem.ContentLength > 0)
                {
                    string uploadError;
                    if (!IsSafeUpload(model.FileDinhKem, ".pdf", out uploadError))
                    {
                        return Json(new
                        {
                            status = false,
                            message = CreateMessage(uploadError ?? "Chỉ cho phép upload file PDF hợp lệ.", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                        }, JsonRequestBehavior.AllowGet);
                    }

                    var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileDinhKem.FileName);
                    var absoluteFolderPath = HostingEnvironment.MapPath(_tinTaiChinhFolderPath);
                    if (!string.IsNullOrEmpty(absoluteFolderPath))
                    {
                        if (!Directory.Exists(absoluteFolderPath))
                        {
                            Directory.CreateDirectory(absoluteFolderPath);
                        }

                        var fullPath = Path.Combine(absoluteFolderPath, fileName);
                        model.FileDinhKem.SaveAs(fullPath);
                        model.UrlFileOrLink = $"{_tinTaiChinhFolderPath.TrimEnd('/')}/{fileName}";
                    }
                }

                model.TieuDe = model.TieuDe?.Trim();
                model.UrlFileOrLink = model.UrlFileOrLink?.Trim();

                string response;
                var result = _TinTaiChinhCache.Save(model, User?.UserName);

                if (result == -9)
                    response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                        EnumProcessType.DataExisted,
                        EnumMsgIcon.Error);
                else if (result <= 0)
                    response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                        EnumProcessType.Add,
                        EnumMsgIcon.Error);
                else
                    response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                        EnumProcessType.Add,
                        EnumMsgIcon.Success);

                return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                var errResponse = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);
                return Json(new { status = false, message = errResponse }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            try
            {
                var model = _TinTaiChinhCache.GetById(id);
                if (model == null)
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"{_TinTaiChinhTitle}",
                            EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);

                if (model.FileOrLink != 1 && model.FileOrLink != 2) model.FileOrLink = 1;
                if (model.NgayCongKhai < new DateTime(1900, 1, 1)) model.NgayCongKhai = DateTime.Now;
                model.ListLoaiTaiChinh = GetSelectListLoaiTaiChinh();
                return PartialView("_Edit", model);
            }
            catch (Exception)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_TinTaiChinhTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(Cate_TinTaiChinhModel model)
        {
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_TinTaiChinhTitle}", EnumProcessType.Edit, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            if (model.NgayCongKhai < new DateTime(1900, 1, 1))
            {
                model.NgayCongKhai = DateTime.Now;
                ModelState.Remove("NgayCongKhai");
            }

            if (!ModelState.IsValid)
            {
                if (model.FileOrLink != 1 && model.FileOrLink != 2) model.FileOrLink = 1;
                model.ListLoaiTaiChinh = GetSelectListLoaiTaiChinh();
                return PartialView("_TinTaiChinh", model);
            }

            if (model.FileOrLink == 2 && !IsSafeExternalOrRelativeUrl(model.UrlFileOrLink))
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage("Đường dẫn không hợp lệ (chỉ chấp nhận http://, https:// hoặc đường dẫn nội bộ).", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                if (model.FileOrLink == 1 && model.FileDinhKem != null && model.FileDinhKem.ContentLength > 0)
                {
                    string uploadError;
                    if (!IsSafeUpload(model.FileDinhKem, ".pdf", out uploadError))
                    {
                        return Json(new
                        {
                            status = false,
                            message = CreateMessage(uploadError ?? "Chỉ cho phép upload file PDF hợp lệ.", EnumProcessType.NonFormat, EnumMsgIcon.Error)
                        }, JsonRequestBehavior.AllowGet);
                    }

                    var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileDinhKem.FileName);
                    var absoluteFolderPath = HostingEnvironment.MapPath(_tinTaiChinhFolderPath);
                    if (!string.IsNullOrEmpty(absoluteFolderPath))
                    {
                        if (!Directory.Exists(absoluteFolderPath))
                        {
                            Directory.CreateDirectory(absoluteFolderPath);
                        }

                        TryDeleteOldLocalFile(model.UrlFileOrLink);

                        var fullPath = Path.Combine(absoluteFolderPath, fileName);
                        model.FileDinhKem.SaveAs(fullPath);
                        model.UrlFileOrLink = $"{_tinTaiChinhFolderPath.TrimEnd('/')}/{fileName}";
                    }
                }

                model.TieuDe = model.TieuDe?.Trim();
                model.UrlFileOrLink = model.UrlFileOrLink?.Trim();

                string response;
                var result = _TinTaiChinhCache.Save(model, User?.UserName);

                if (result == -9)
                    response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                        EnumProcessType.DataExisted,
                        EnumMsgIcon.Error);
                else if (result <= 0)
                    response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                        EnumProcessType.Edit,
                        EnumMsgIcon.Error);
                else
                    response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                        EnumProcessType.Edit,
                        EnumMsgIcon.Success);

                return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                var errResponse = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);
                return Json(new { status = false, message = errResponse }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            try
            {
                var model = _TinTaiChinhCache.GetById(id);
                if (model == null)
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"{_TinTaiChinhTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);

                ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                    $"{_TinTaiChinhTitle} [{model.TieuDe}]");

                return PartialView("_Delete", model);
            }
            catch (Exception)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_TinTaiChinhTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Cate_TinTaiChinhModel model)
        {
            if (model == null || model.TinTaiChinh_ID <= 0)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_TinTaiChinhTitle}", EnumProcessType.Delete, EnumMsgIcon.Error)
                }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                var deleted = _TinTaiChinhCache.Delete(model, User?.UserName);

                if (deleted == -8)
                {
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"Không thể xóa. {_TinTaiChinhTitle} [{model.TieuDe}] đã được sử dụng",
                            EnumProcessType.NonFormat, EnumMsgIcon.Error)
                    }, JsonRequestBehavior.AllowGet);
                }

                var response = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                var errResponse = CreateMessage($"{_TinTaiChinhTitle} [{model.TieuDe}]",
                    EnumProcessType.Delete, EnumMsgIcon.Error);
                return Json(new { status = true, message = errResponse }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
