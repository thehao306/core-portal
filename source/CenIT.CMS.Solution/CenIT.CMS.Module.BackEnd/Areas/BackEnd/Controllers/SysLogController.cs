using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class SysLogController : AppController
    {
        /// <summary>
        /// [ATTT SEC-FILE-02] Chỉ cho phép thao tác trên tệp nằm trong đúng thư mục log.
        /// Trả về đường dẫn tuyệt đối đã chuẩn hoá, hoặc null nếu vi phạm (path traversal).
        /// </summary>
        [NonAction]
        private static string ResolveLogFile(string logDirKey, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return null;

            // Tên tệp phải "trần": không chứa ký tự đường dẫn, không chứa "..".
            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
            if (!string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal)) return null;

            var configured = ConfigurationManager.AppSettings[logDirKey];
            if (string.IsNullOrEmpty(configured)) return null;

            var baseDir = Path.GetFullPath(HostingEnvironment.MapPath("/" + configured));
            var full = Path.GetFullPath(Path.Combine(baseDir, fileName));

            // Sau khi chuẩn hoá, tệp bắt buộc vẫn phải nằm trong thư mục log.
            var prefix = baseDir.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return null;

            return full;
        }
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            var listErrFiles = new List<FileInfo>();
            var dirErrLogs =
                Path.Combine(HostingEnvironment.MapPath("/" + ConfigurationManager.AppSettings["LogPath"]));
            var errFiles = Directory.GetFiles(dirErrLogs);

            foreach (var file in errFiles)
            {
                var fi = new FileInfo(file);
                if (fi.LastAccessTime.Month == DateTime.Now.Month) listErrFiles.Add(fi);
            }

            listErrFiles = listErrFiles.OrderByDescending(fi => fi.LastAccessTime).Take(10).ToList();

            return View(new SysLogModel { ListErrFiles = listErrFiles });
        }

        [ActionType(Type = EnumActionType.View)]
        [AjaxOnly]
        [HttpGet]
        public ActionResult DeleteFile(string fileName, string type = "Err")
        {
            // [ATTT] fileName do người dùng cung cấp -> bắt buộc kiểm tra trước khi đụng tới đĩa.
            var fullPathFile = type == "Err" ? ResolveLogFile("LogPath", fileName) : null;

            if (fullPathFile == null || !System.IO.File.Exists(fullPathFile))
                return Json(new
                {
                    status = true,
                    message = CreateMessage("File Log", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $" tệp: <b>{fileName}</b>");
            var fi = new FileInfoModel { Name = fileName, FullName = fullPathFile };

            return PartialView("_Delete", fi);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteFile(FileInfoModel fi)
        {
            var isDeleted = false;
            // [ATTT] Bỏ qua FullName do client gửi lên, tự dựng lại từ tên tệp đã kiểm tra.
            var safePath = ResolveLogFile("LogPath", fi?.Name);
            if (safePath != null && System.IO.File.Exists(safePath))
            {
                System.IO.File.Delete(safePath);
                isDeleted = true;
            }

            var response = CreateMessage($"xoá file: <b>{fi.Name}</b>", EnumProcessType.Delete,
                isDeleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new
            {
                status = true,
                message = response,
                fileName = Regex.Replace(fi.Name, @"[^0-9a-zA-Z]+", "", RegexOptions.Compiled)
            });
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult DownloadFile(string fileName, string type = "Err")
        {
            // [ATTT] fileName do người dùng cung cấp -> bắt buộc kiểm tra trước khi đọc đĩa.
            var fullPathFile = type == "Err" ? ResolveLogFile("LogPath", fileName) : null;

            if (fullPathFile == null || !System.IO.File.Exists(fullPathFile))
                return Json(new
                {
                    status = true,
                    message = CreateMessage("File Log", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            var bytes = System.IO.File.ReadAllBytes(fullPathFile);
            return File(bytes, "text/plain", fileName);
        }

        [ActionType(Type = EnumActionType.View)]
        [AjaxOnly]
        [HttpGet]
        public ActionResult ViewErrFile(string fileName)
        {
            // [ATTT] fileName do người dùng cung cấp -> bắt buộc kiểm tra trước khi đọc đĩa.
            var fullPathFile = ResolveLogFile("LogPath", fileName);
            if (fullPathFile == null || !System.IO.File.Exists(fullPathFile))
                return Json(new
                {
                    status = true,
                    message = CreateMessage("File Log", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            var fileContents = System.IO.File.ReadAllLines(fullPathFile);
            return PartialView("_ViewFile", string.Join(Environment.NewLine, fileContents));
        }

        [ActionType(Type = EnumActionType.View)]
        [AjaxOnly]
        [HttpGet]
        public ActionResult DeleteOldFile()
        {
            return PartialView("_DeleteOldFile");
        }

        [ActionType(Type = EnumActionType.View)]
        [AjaxOnly]
        [HttpPost]
        public ActionResult DeleteOldFile(int monthAgo)
        {
            var dirErrLogs =
                Path.Combine(HostingEnvironment.MapPath("/" + ConfigurationManager.AppSettings["LogPath"]));
            var errFiles = Directory.GetFiles(dirErrLogs);

            foreach (var file in errFiles)
            {
                var fi = new FileInfo(file);
                if (fi.LastAccessTime < DateTime.Now.AddMonths(-1 * monthAgo)) fi.Delete();
            }

            var response = CreateMessage($"Đã Xoá file log của <b>{monthAgo}</b> tháng trước",
                EnumProcessType.Delete, EnumMsgIcon.Success);
            return Json(new { status = true, message = response });
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult ErrFile(DateTime? fromMonth, DateTime? toMonth)
        {
            fromMonth = fromMonth ?? DateTime.Now;
            toMonth = toMonth ?? DateTime.Now;

            var listErrFile = new List<FileInfo>();
            var dirErrLogs =
                Path.Combine(HostingEnvironment.MapPath("/" + ConfigurationManager.AppSettings["LogPath"]));
            var errFiles = Directory.GetFiles(dirErrLogs);

            foreach (var file in errFiles)
            {
                var fi = new FileInfo(file);
                if (fi.CreationTime.Month >= fromMonth.Value.Month && fi.CreationTime.Month <= toMonth.Value.Month)
                    listErrFile.Add(fi);
            }

            listErrFile = listErrFile.OrderByDescending(fi => fi.LastAccessTime).Take(30).ToList();

            return PartialView("_ErrFile", new SysLogModel { ListErrFiles = listErrFile });
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult InvLogFile(DateTime? fromMonth, DateTime? toMonth)
        {
            fromMonth = fromMonth ?? DateTime.Now;
            toMonth = toMonth ?? DateTime.Now;

            var lstInvLogFiles = new List<FileInfo>();
            var dirInvLog =
                Path.Combine(HostingEnvironment.MapPath("/" + ConfigurationManager.AppSettings["InvLogPath"]));
            var invLogFiles = Directory.GetFiles(dirInvLog);

            foreach (var file in invLogFiles)
            {
                var fi = new FileInfo(file);
                if (fi.CreationTime.Month >= fromMonth.Value.Month && fi.CreationTime.Month <= toMonth.Value.Month)
                    lstInvLogFiles.Add(fi);
            }

            lstInvLogFiles = lstInvLogFiles.OrderByDescending(fi => fi.LastAccessTime).Take(30).ToList();

            return PartialView("_InvLogFile", new SysLogModel { ListInvLogFiles = lstInvLogFiles });
        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult JobLogFile(DateTime? fromMonth, DateTime? toMonth)
        {
            fromMonth = fromMonth ?? DateTime.Now;
            toMonth = toMonth ?? DateTime.Now;

            var lstJobLogFiles = new List<FileInfo>();
            var dirJobLogs =
                Path.Combine(HostingEnvironment.MapPath("/" + ConfigurationManager.AppSettings["JobLogPath"]));
            var jobLogFiles = Directory.GetFiles(dirJobLogs);

            foreach (var file in jobLogFiles)
            {
                var fi = new FileInfo(file);
                if (fi.CreationTime.Month >= fromMonth.Value.Month && fi.CreationTime.Month <= toMonth.Value.Month)
                    lstJobLogFiles.Add(fi);
            }

            lstJobLogFiles = lstJobLogFiles.OrderByDescending(fi => fi.LastAccessTime).Take(30).ToList();

            return PartialView("_JobLogFile", new SysLogModel { ListInvLogFiles = lstJobLogFiles });
        }
    }
}