using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class AppLayoutController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("AppLayout_Title");
        private readonly SysLayoutCache _sysLayoutCache = new SysLayoutCache();
        private readonly SysConfigCache _configCache = new SysConfigCache();
        private readonly string _extensionNen = (ConfigurationManager.AppSettings["ExtensionNen"] ?? ".zip");
        private readonly string _extensionSkin = (ConfigurationManager.AppSettings["ExtensionSkin"] ?? ".css,.js,.cshtml");
        // LƯU Ý: ĐÂY LÀ CÁC BỘ GIAO DIỆN NÊN CHO PHÉP UPLOAD CÁC TỆP JS, CSS
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "").Replace(",.js", "").Replace(",.css", "");

        // GET: Layout
        [ActionType(Type = EnumActionType.View)]
        //[HttpGet]
        public ActionResult Index()
        {
            return View();
        }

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
            var data = _sysLayoutCache.Get(out total, dataSearch);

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
            var model = new SysLayoutModel();
            ViewBag.ExtensionNen = _extensionNen;
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(SysLayoutModel model)
        {
            if (!ModelState.IsValid) return PartialView("_AppLayout", model);
            // xử lý tệp nén
            if (model.ZipFile != null && model.ZipFile.ContentLength > 0)
            {
                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                var fileExtension = (Path.GetExtension(model.ZipFile.FileName) ?? "").ToLower();
                if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                    && _extensionNen.Contains(fileExtension) == true)
                {
                    var dirServer = Server.MapPath(@"~\Views\Skins\");
                    using (var archive = new ZipArchive(model.ZipFile.InputStream))
                    {
                        // kiểm tra các tệp bên trong
                        foreach (var entry in archive.Entries)
                        {
                            fileExtension = Path.GetExtension(entry.FullName);
                            if (!string.IsNullOrEmpty(fileExtension))
                            {
                                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                                if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                                    && _extensionSkin.Contains(fileExtension) == true)
                                {
                                    var fileName = Path.GetFileNameWithoutExtension(entry.FullName);
                                    // kiểm tra ký tự nhạy cảm trong tên tệp
                                    if (this.ValidSensitiveCharacters(fileName) == false)
                                    {
                                        return Json(new { status = true, message = CreateMessage($"Tập tin bên trong không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                                    }
                                }
                                else
                                {
                                    return Json(new { status = true, message = CreateMessage($"Tập tin bên trong không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                                }
                            }
                        }
                        // xả nén các tệp bên trong (lưu ý là không đổi tên tệp)
                        foreach (var entry in archive.Entries)
                        {
                            fileExtension = Path.GetExtension(entry.FullName);
                            if (!string.IsNullOrEmpty(fileExtension))
                            {
                                var fullFilePath = Path.Combine(dirServer, entry.FullName);
                                // xả nén một tập tin và ghi đè nếu có
                                entry.ExtractToFile(fullFilePath, true);
                            }
                            else
                            {
                                Directory.CreateDirectory(Path.Combine(dirServer, entry.FullName));
                            }
                        }
                    }

                    /*
                     // code cũ
                    var extensionRejects = _configCache.GetViaKey("CONFIG_FILE_EXTENSION_REJECT")?.ConfigValue;
                    var lstExtensionRejects = !string.IsNullOrEmpty(extensionRejects)
                        ? extensionRejects.Split(';').ToList()
                        : new List<string>();

                    using (var archive = new ZipArchive(model.ZipFile.InputStream))
                    {
                        foreach (var entry in archive.Entries)
                        {
                            var fileExtension = Path.GetExtension(entry.FullName);

                            if (!string.IsNullOrEmpty(fileExtension))
                            {
                                if (!lstExtensionRejects.Contains(fileExtension))
                                {
                                    var fullFilePath = Path.Combine(dirServer, entry.FullName);
                                    if (System.IO.File.Exists(fullFilePath)) System.IO.File.Delete(fullFilePath);

                                    entry.ExtractToFile(fullFilePath);
                                }
                                else
                                {
                                    // thông báo có chứa file không hợp lệ !
                                }
                            }
                            else
                            {
                                Directory.CreateDirectory(Path.Combine(dirServer, entry.FullName));
                            }
                        }
                    }
                    */
                }
                else
                {
                    // lỗi tập tin nén không hợp lệ !
                    return Json(new { status = true, message = CreateMessage($"Tập tin nén không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                }
            }

            var idLayout = _sysLayoutCache.Save(new SysLayoutModel
            {
                LayoutId = 0,
                LayoutName = model.LayoutName,
                LayoutView = model.LayoutView,
                Note = model.Note,
                NumberPanels = model.NumberPanels,
                Creator = User.UserName,
                CreateDated = DateTime.Now,
                Deleted = false
            });

            var response = CreateMessage($"{_funcName} [{model.LayoutName}]", EnumProcessType.Add,
                idLayout > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _sysLayoutCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ExtensionNen = _extensionNen;

            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(SysLayoutModel model)
        {
            if (!ModelState.IsValid) return PartialView("_AppLayout", model);
            // xử lý tệp nén
            if (model.ZipFile != null && model.ZipFile.ContentLength > 0)
            {
                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                var fileExtension = (Path.GetExtension(model.ZipFile.FileName) ?? "").ToLower();
                if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                    && _extensionNen.Contains(fileExtension) == true)
                {
                    var dirServer = Server.MapPath(@"~\Views\Skins\");
                    using (var archive = new ZipArchive(model.ZipFile.InputStream))
                    {
                        // kiểm tra các tệp bên trong
                        foreach (var entry in archive.Entries)
                        {
                            fileExtension = Path.GetExtension(entry.FullName);
                            if (!string.IsNullOrEmpty(fileExtension))
                            {
                                // kiểm tra tập tin hợp lệ (BlackList)
                                if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                                    && _extensionSkin.Contains(fileExtension) == true)
                                {
                                    var fileName = Path.GetFileNameWithoutExtension(entry.FullName);
                                    // kiểm tra ký tự nhạy cảm trong tên tệp
                                    if (this.ValidSensitiveCharacters(fileName) == false)
                                    {
                                        return Json(new { status = true, message = CreateMessage($"Tập tin bên trong không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                                    }
                                }
                                else
                                {
                                    return Json(new { status = true, message = CreateMessage($"Tập tin bên trong không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                                }
                            }
                        }
                        // xả nén các tệp bên trong (lưu ý là không đổi tên tệp)
                        foreach (var entry in archive.Entries)
                        {
                            fileExtension = Path.GetExtension(entry.FullName);
                            if (!string.IsNullOrEmpty(fileExtension))
                            {
                                var fullFilePath = Path.Combine(dirServer, entry.FullName);
                                // xả nén một tập tin và ghi đè nếu có
                                entry.ExtractToFile(fullFilePath, true);
                            }
                            else
                            {
                                Directory.CreateDirectory(Path.Combine(dirServer, entry.FullName));
                            }
                        }
                    }
                }
                else
                {
                    // lỗi tập tin nén không hợp lệ !
                    return Json(new { status = true, message = CreateMessage($"Tập tin nén không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                }
            }

            /* // code cũ
            if (model.ZipFile != null)
            {
                var dirServer = Server.MapPath(@"~\Views\Skins\");
                using (var archive = new ZipArchive(model.ZipFile.InputStream))
                {
                    foreach (var entry in archive.Entries)
                        if (!string.IsNullOrEmpty(Path.GetExtension(entry.FullName)))
                        {
                            var fullFilePath = Path.Combine(dirServer, entry.FullName);
                            if (System.IO.File.Exists(fullFilePath)) System.IO.File.Delete(fullFilePath);

                            entry.ExtractToFile(fullFilePath);
                        }
                        else
                        {
                            Directory.CreateDirectory(Path.Combine(dirServer, entry.FullName));
                        }
                }
            }
            */

            var idLayout = _sysLayoutCache.Save(new SysLayoutModel
            {
                LayoutId = model.LayoutId,
                LayoutName = model.LayoutName,
                LayoutView = model.LayoutView,
                Note = model.Note,
                NumberPanels = model.NumberPanels,
                Updater = User.UserName,
                UpdateDated = DateTime.Now,
                Deleted = false
            });

            var response = CreateMessage($"{_funcName} [{model.LayoutName}]", EnumProcessType.Edit,
                idLayout > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _sysLayoutCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete")
                , $"<b>{_funcName} [{model.LayoutName}]</b>");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(SysLayoutModel model)
        {
            var deleted = _sysLayoutCache.Delete(model);
            var response = CreateMessage($"{_funcName} [{model.LayoutName}]", EnumProcessType.Delete, deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ChangeActive(int id = 0)
        {
            var model = _sysLayoutCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            ViewBag.ConfirmActiveMessage = string.Format(AppProcessor.Messagor.GetMessage("Common_Confirm_Active")
                , $"<b>{_funcName} [{model.LayoutName}]</b>");

            return PartialView("_ChangeActive", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ChangeActive(SysLayoutModel model)
        {
            model.Updater = User.UserName;
            var isSuccess = _sysLayoutCache.Activated(model);
            if (isSuccess) MappingModuleWidget = new Dictionary<string, List<SysPanelModuleModel>>();
            var response = CreateMessage($"{_funcName} [{model.LayoutName}]", EnumProcessType.Edit,
                isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult SavePanels(int layoutId, string panels)
        {
            var dtPanels = new DataTable();
            dtPanels.Columns.Add("ContentPanelId", typeof(int));
            dtPanels.Columns.Add("Ordinal", typeof(int));
            dtPanels.Columns.Add("IsVisible", typeof(bool));

            panels.Split(',').ToList().ForEach(p =>
            {
                if (string.IsNullOrEmpty(p)) return;
                var arrPanels = p.Split('_');
                dtPanels.Rows.Add(arrPanels[0], arrPanels[1], true);
            });
            var ret = _sysLayoutCache.SavePanels(layoutId, dtPanels, User.UserName);

            var response = CreateMessage($"{AppProcessor.Messagor.GetMessage("AppLayout_Title")}", EnumProcessType.Edit,
                ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }
    }
}