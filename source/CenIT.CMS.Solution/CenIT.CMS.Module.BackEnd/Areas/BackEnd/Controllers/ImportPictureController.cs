using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ImportPictureController : AppController
    {
        private readonly string _imgsFolderPath = ConfigurationManager.AppSettings["AppAlbumFolder_Path"]; // [/Contents/imgs/albums]
        //private readonly string _importFolderPath = @"/Contents/imports/Picture";
        private readonly string _extractFolderPath = @"/Contents/imports/Picture/Temp";
        private readonly string _extensionNen = (ConfigurationManager.AppSettings["ExtensionNen"] ?? ".zip");
        private readonly string _extensionAnh = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg").ToLower();
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "");
        private readonly Media_PictureBiz _pictureBiz = new Media_PictureBiz();

        // GET: BackEnd/ImportPicture
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddFileData()
        {
            var model = new ImportPictureViewModel();
            return PartialView("_AddFileData", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddFileData(ImportPictureViewModel model)
        {
            // kiểm tra phải có ít nhất 1 tập tin
            if (Request.Files == null || Request.Files.Count == 0)
            {
                ModelState.AddModelError("FileDataImport", "Tập tin bắt buộc nhập");
                return PartialView("_FileData", model);
            }
            // xử lý tệp nén
            HttpPostedFileBase file = Request.Files[0];
            if (file != null && file.ContentLength > 0)
            {
                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                var fileExtension = (Path.GetExtension(file.FileName) ?? "").ToLower();
                if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                    && _extensionNen.Contains(fileExtension) == true)
                {
                    using (var archive = new ZipArchive(file.InputStream))
                    {
                        // kiểm tra các tệp bên trong
                        foreach (var entry in archive.Entries)
                        {
                            fileExtension = Path.GetExtension(entry.FullName).ToLower();
                            if (!string.IsNullOrEmpty(fileExtension))
                            {
                                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                                if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                                    && (_extensionAnh.Contains(fileExtension) == true || fileExtension.Equals(".json")))
                                {
                                    var fileName = Path.GetFileNameWithoutExtension(entry.FullName);
                                    // kiểm tra ký tự nhạy cảm trong tên tệp
                                    if (this.ValidSensitiveCharacters(fileName) == false)
                                    {
                                        return Json(new { status = false, message = CreateMessage($"Tập tin bên trong không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                                    }
                                }
                                else
                                {
                                    return Json(new { status = false, message = CreateMessage($"Tập tin bên trong không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                                }
                            }
                        }
                        // làm sạch thư mục tạm và xả nén toàn bộ vào đó (lưu ý là không đổi tên tệp)
                        var extractFolder = ClearLastDataImport();    // {host}/Contents/imports/Picture/Temp
                        archive.ExtractToDirectory(extractFolder);
                    }
                }
                else
                {
                    // lỗi tập tin nén không hợp lệ !
                    return Json(new { status = false, message = CreateMessage($"Tập tin nén không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                }
            }
            else
            {
                return Json(new { status = false, message = CreateMessage("Tập tin nén", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }

            /*
            // code cũ
            if (file == null)
            {
                return Json(new { status = false, message = CreateMessage("Tập tin", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }

            string zipFile = file.FileName;
            if (!zipFile.EndsWith(".zip"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin không hợp lệ !");
                return PartialView("_FileData", model);
            }
            // tạo cây thư mục
            string fileFolderAbsolute = HostingEnvironment.MapPath(_importFolderPath);
            if (!Directory.Exists(fileFolderAbsolute)) Directory.CreateDirectory(fileFolderAbsolute);

            string pathZip = Path.Combine(fileFolderAbsolute, Path.GetFileName(file.FileName));
            // lưu lên server
            file.SaveAs(pathZip);

            string validMsg = GiaiNenFile(pathZip);
            if (validMsg.Length > 0)
            {
                ModelState.AddModelError("FileDataImport", validMsg);
                return PartialView("_FileData", model);
            }
            */

            // lấy tên file json
            string importFile = Path.Combine(_extractFolderPath, GetFileJson());
            if (!importFile.EndsWith(".json"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }

            var jsonTree = GetDataFromJsonFile(HostingEnvironment.MapPath(importFile));
            if (jsonTree == null)
            {
                ModelState.AddModelError("FileDataImport", "Dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }
            int countPicture = jsonTree.Pictures.Count;
            int countAlbum = jsonTree.Albums.Count;

            var message = CreateMessage("Upload tập tin thành công", EnumProcessType.NonFormat, (countPicture > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = (countPicture > 0), message, importFile, countAlbum });

            /*
            // kiểm tra phải có ít nhất 1 tập tin
            if (Request.Files == null || Request.Files.Count == 0)
            {
                ModelState.AddModelError("FileDataImport", "Tập tin bắt buộc nhập");
                return PartialView("_FileData", model);
            }

            HttpPostedFileBase file = Request.Files[0];
            string zipFile = file.FileName;
            if (!zipFile.EndsWith(".zip"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin không hợp lệ !");
                return PartialView("_FileData", model);
            }
            // tạo đường dẫn thư mục
            string fileFolderAbsolute = HostingEnvironment.MapPath(_importFolderPath);
            string pathZip = Path.Combine(fileFolderAbsolute, Path.GetFileName(file.FileName));
            // lưu lên server
            if (!Directory.Exists(fileFolderAbsolute)) Directory.CreateDirectory(fileFolderAbsolute);
            file.SaveAs(pathZip);

            var message = "";
            string validMsg = GiaiNenFile(pathZip);
            if (validMsg.Length > 0)
            {
                ModelState.AddModelError("FileDataImport", validMsg);
                return PartialView("_FileData", model);
            }

            // lấy tên file json
            string importFile = GetFileJson();
            if (!importFile.EndsWith(".json"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }

            var jsonTree = GetDataFromJsonFile(HostingEnvironment.MapPath(Path.Combine(_extractFolderPath, importFile)));
            if (jsonTree == null)
            {
                ModelState.AddModelError("FileDataImport", "Dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }
            int countPicture = jsonTree.Pictures.Count;
            int countAlbum = jsonTree.Albums.Count;

            importFile = Path.Combine(_extractFolderPath, importFile);
            message = CreateMessage("Upload tập tin thành công", EnumProcessType.NonFormat, (countPicture > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = (countPicture > 0), message, importFile, countAlbum });
            */
        }

        /*
        /// <summary>
        /// Giải nén file zip và kiểm tra dữ liệu
        /// </summary>
        /// <param name="pathFile"></param>
        /// <returns></returns>
        [NonAction]
        string GiaiNenFile(string pathFile)
        {
            string errMess = "";
            // làm sạch thư mục tạm
            string extractFolder = ClearLastDataImport();
            // giải nén 
            try
            {
                ZipFile.ExtractToDirectory(pathFile, extractFolder);
            }
            catch
            {
                errMess = "Xảy ra lỗi trong quá trình giải nén !";
            }
            // kiểm tra các file sau giải nén
            string[] files = Directory.GetFiles(extractFolder);
            if (files.Length != 1 || files[0].EndsWith(".json") == false)
            {
                errMess = "Các tập tin sau giải nén không hợp lệ !";
            }
            return errMess;
        }
        */

        /// <summary>
        /// Xóa dữ liệu import trước đó và trả về đường dẫn thư mục extract file zip [{host}/Contents/imports/Picture/Temp]
        /// </summary>
        [NonAction]
        string ClearLastDataImport()
        {
            string folder = HostingEnvironment.MapPath(_extractFolderPath);
            // xóa dữ liệu tạm trước đó
            if (Directory.Exists(folder))
            {
                new DirectoryInfo(folder).Delete(true);
            }
            // tạo cây thư mục tạm
            Directory.CreateDirectory(folder);
            return folder;
        }

        /// <summary>
        /// Lấy tên file Json trong thư mục tạm
        /// </summary>
        [NonAction]
        string GetFileJson()
        {
            var extractFolder = HostingEnvironment.MapPath(_extractFolderPath);    // {host}/Contents/imports/Picture/Temp
            string[] files = Directory.GetFiles(extractFolder, "*.json");
            return Path.GetFileName(files[0]);
        }

        [NonAction]
        PictureTreeExportModel GetDataFromJsonFile(string pathFile)
        {
            // đọc chuỗi dữ liệu JSON (bao gồm: các danh mục, các đối tượng liên quan...)
            string jsonData = this.ReadFile(pathFile);
            // cây dữ liệu tổng hợp
            var jsonTree = JsonConvert.DeserializeObject<PictureTreeExportModel>(jsonData);
            if (jsonTree == null || jsonTree.Ten_Du_Lieu != "ExportPicture")
            {
                return null;
            }
            return jsonTree;
        }

        [NonAction]
        private string ReadFile(string pathAbsolute)
        {
            string jsonResult = "";
            if (!string.IsNullOrEmpty(pathAbsolute))
            {
                using (StreamReader streamReader = new StreamReader(pathAbsolute))
                {
                    jsonResult = streamReader.ReadToEnd();
                }
            }
            return jsonResult;
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult SaveFileData(string importFile)
        {
            string message;
            if (string.IsNullOrEmpty(importFile))
            {
                message = CreateMessage("Chưa có tập tin dữ liệu !", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return Json(new { status = false, message });
            }
            string pathFile = HostingEnvironment.MapPath(importFile);
            var jsonTree = GetDataFromJsonFile(pathFile);
            if (jsonTree == null || jsonTree.Ten_Du_Lieu != "ExportPicture")
            {
                message = CreateMessage("Tập tin không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return Json(new { status = false, message });
            }
            DataTable tbAlbum = EDataTable.ToDataTableWithTypes(jsonTree.Albums);
            DataTable tbPicture = EDataTable.ToDataTableWithTypes(jsonTree.Pictures);
            // lưu toàn bộ cây dữ liệu
            int ret = _pictureBiz.ImportData(tbAlbum, tbPicture, User.UserName);
            if (ret > 0)
            {
                var msg = ImportImages();
                if (msg == "")
                {
                    message = CreateMessage($"Lưu dữ liệu thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success);
                    return Json(new { status = true, message });
                }
                else
                {
                    message = CreateMessage($"Lỗi khi lưu hình ảnh: " + msg, EnumProcessType.NonFormat, EnumMsgIcon.Success);
                    return Json(new { status = false, message });
                }
            }
            message = CreateMessage($"Lỗi khi lưu dữ liệu: " + ret, EnumProcessType.NonFormat, EnumMsgIcon.Error);
            return Json(new { status = false, message });
        }

        [NonAction]
        string ImportImages()
        {
            string retMsg = "";
            string destDirectory = HostingEnvironment.MapPath(_imgsFolderPath); // [{host}/Contents/imgs/albums}]
            string srcDirectory = HostingEnvironment.MapPath(_extractFolderPath + _imgsFolderPath); // [{host}/Contents/imports/Picture/Temp/Contents/imgs/albums}]
            try
            {
                this.CloneDirectory(srcDirectory, destDirectory);
            }
            catch (Exception ex)
            {
                retMsg = ex.Message;
            }
            return retMsg;
        }

        /// <summary>
        /// Copy cây thư mục bao gồm tập tin đi kèm (đệ quy)
        /// </summary>
        /// <param name="root">Thư mục tạm</param>
        /// <param name="dest">Thư mục chứa</param>
        void CloneDirectory(string root, string dest)
        {
            // tạo cây thư mục đa cấp
            foreach (var dir in Directory.GetDirectories(root))
            {
                // get the path of the new directory
                var dirNew = Path.Combine(dest, Path.GetFileName(dir));
                // create the directory if it doesn't already exist
                Directory.CreateDirectory(dirNew);
                // recursively clone the directory
                CloneDirectory(dir, dirNew);
            }
            // sao chép các file ở thư mục hiện tại
            foreach (var file in Directory.GetFiles(root))
            {
                System.IO.File.Copy(file, Path.Combine(dest, Path.GetFileName(file)), true);
            }
        }
    }
}
