using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using Newtonsoft.Json;
using System.Configuration;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ImportTinBaiController : AppController
    {
        private readonly string _imgsFolderPath = ConfigurationManager.AppSettings["Image_News_Path"];          //   /Contents/imgs/news
        private readonly string _recordsFolderPath = ConfigurationManager.AppSettings["Record_News_Path"];      //   /Contents/records
        private readonly string _importFolderPath = @"/Contents/imports/TinBai";
        private readonly string _tempFolderPath = @"/Contents/imports/TinBai/Temp";
        private readonly string _extensionNen = (ConfigurationManager.AppSettings["ExtensionNen"] ?? ".zip");
        private readonly string _extensionTinBai = (ConfigurationManager.AppSettings["ExtensionTinBai"] ?? ".pdf,.txt,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.zip,.rar,.jpg,.jpeg,.png,.gif,.mp3").ToLower();
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "");
        private readonly QTTBNewsBiz _tinBaiBiz = new QTTBNewsBiz();

        // GET: BackEnd/ImportTinBai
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
            var model = new ImportNewsViewModel();
            return PartialView("_AddFileData", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddFileData(ImportNewsViewModel model)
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
                                    && (_extensionTinBai.Contains(fileExtension) == true || fileExtension.Equals(".json") || fileExtension.Equals(".mp3")))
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
                        var extractFolder = ClearLastDataImport();    // {host}/Contents/imports/TinBai/Temp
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
                return Json(new { status = false, message = CreateMessage("Tập tin", EnumProcessType.DataNotExist, EnumMsgIcon.Error)});
            }
            string importFile = file.FileName;
            if (!importFile.EndsWith(".zip"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin không đúng định dạng");
                return PartialView("_FileData", model);
            }

            string extractPath = GiaiNenFile(file);
            string validateFolderImport = ValidateFileImport(extractPath);
            if (validateFolderImport.Length > 0)
            {
                ModelState.AddModelError("FileDataImport", validateFolderImport);
                return PartialView("_FileData", model);
            }
            */

            // lấy tên file json
            string importFile = Path.Combine(_tempFolderPath, GetFileJson());
            if (!importFile.EndsWith(".json"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }

            var resutlt = GetDataFromJsonFile(HostingEnvironment.MapPath(importFile));
            if (resutlt == null)
            {
                ModelState.AddModelError("FileDataImport", "Dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }
            int countTinBai = resutlt.TinBais.Count;
            int countChuyenMuc = resutlt.ChuyenMucs.Count;
            int countTheLoai = resutlt.TheLoais.Count;

            var message = CreateMessage("Upload tập tin thành công", EnumProcessType.NonFormat, (countTinBai > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = (countTinBai > 0), message, importFile, countChuyenMuc, countTheLoai /*, countTacGia, countTag*/ });

            /*
            #region VALIDATE
            // kiểm tra phải có ít nhất 1 tập tin
            if (Request.Files == null || Request.Files.Count == 0)
            {
                ModelState.AddModelError("FileDataImport", "Tập tin bắt buộc nhập");
                return PartialView("_FileData", model);
            }

            HttpPostedFileBase file = Request.Files[0];
            string importFile = file.FileName;
            if (!importFile.EndsWith(".zip"))
            {
                ModelState.AddModelError("FileDataImport", "Tập tin không đúng định dạng");
                return PartialView("_FileData", model);
            }

            var message = "";
            string extractPath = GiaiNenFile(file);
            string validateFolderImport = ValidateFileImport(extractPath);
            if (validateFolderImport.Length > 0)
            {
                ModelState.AddModelError("FileDataImport", validateFolderImport);
                return PartialView("_FileData", model);
            }
            #endregion

            importFile = Path.Combine("Temp", GetFileJson());
            var resutlt = GetDataFromJsonFile(HostingEnvironment.MapPath(Path.Combine(_importFolderPath, importFile)));
            if (resutlt == null)
            {
                ModelState.AddModelError("FileDataImport", "Dữ liệu không hợp lệ !");
                return PartialView("_FileData", model);
            }
            int countTinBai = resutlt.TinBais.Count;
            int countChuyenMuc = resutlt.ChuyenMucs.Count;
            int countTheLoai = resutlt.TheLoais.Count;

            message = CreateMessage("Upload tập tin thành công", EnumProcessType.NonFormat, (countTinBai > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = (countTinBai > 0), message, importFile, countChuyenMuc, countTheLoai });
            */
        }

        #region Xu ly trong file giai nen

        string ValidateFileImport(string extractPath) // {host}/Contents/imports/TinBai/Temp/
        {
            string errMess = "";
            if (string.IsNullOrEmpty(extractPath))
            {
                errMess = "Đã xảy ra lỗi trong quá trình xử lý";
            }
            else
            {
                string thuMucAnh = extractPath + _imgsFolderPath;
                string thuMucRecord = extractPath + _recordsFolderPath;
                string[] files = System.IO.Directory.GetFiles(extractPath);      // ds file trong thu muc export
                if (!System.IO.Directory.Exists(thuMucAnh) || !System.IO.Directory.Exists(thuMucRecord) || files.Length != 1)
                {
                    errMess = "Thư mục trong file import ko đúng định dạng";
                }
            }
            return errMess;
        }

        /// <summary>
        /// Giải nén file .zip và 
        /// trả về đường dẫn folder Extract file ({host}/Contents/import/tinbai/Temp/)
        /// </summary>
        /// <param name="zipPath"></param>
        /// <returns></returns>
        string GiaiNenFile(HttpPostedFileBase fileImport)
        {
            // SaveFile
            string fileFolderAbsolute = HostingEnvironment.MapPath(_importFolderPath);
            if (!Directory.Exists(fileFolderAbsolute)) Directory.CreateDirectory(fileFolderAbsolute);
            string pathFile = Path.Combine(fileFolderAbsolute, Path.GetFileName(fileImport.FileName));
            if (System.IO.File.Exists(pathFile))
            {
                // Xóa file import trước đó nếu trùng tên
                System.IO.File.Delete(pathFile);
            }
            fileImport.SaveAs(pathFile);

            // làm sạch thư mục tạm
            string extractFileTo = ClearLastDataImport();

            // Giải nén 
            try
            {
                System.IO.Compression.ZipFile.ExtractToDirectory(pathFile, extractFileTo);
            }
            catch
            {
                extractFileTo = "";
            }
            return extractFileTo;
        }

        /// <summary>
        /// Làm sạch dữ liệu import trước đó 
        /// và trả về đường dẫn thư mục extract file zip [{host}/Contents/imports/TinBai/Temp]
        /// </summary>
        /// <returns></returns>
        string ClearLastDataImport()
        {
            var extractFolder = HostingEnvironment.MapPath(_tempFolderPath);    // {host}/Contents/imports/TinBai/Temp
            // Clean folder
            if (Directory.Exists(extractFolder)) Directory.Delete(extractFolder, true);
            Directory.CreateDirectory(extractFolder);
            return extractFolder;
        }

        /// <summary>
        /// Lấy tên file Json trong file import
        /// </summary>
        /// <returns></returns>
        string GetFileJson()
        {
            var extractFolder = HostingEnvironment.MapPath(_tempFolderPath);    // {host}/Contents/imports/TinBai/Temp
            string[] files = Directory.GetFiles(extractFolder, "*.json");
            return Path.GetFileName(files[0]);
        }

        #endregion

        #region Luu vao database 
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult SaveFileData(string importFile)
        {
            string message;
            if (string.IsNullOrEmpty(importFile))
            {
                message = CreateMessage($"tập tin import", EnumProcessType.DataNotExist, EnumMsgIcon.Error);
                return Json(new { status = false, message });
            }
            string fileFolderAbsolute = HostingEnvironment.MapPath(_importFolderPath);
            string filePath = Path.Combine(fileFolderAbsolute, importFile);
            var jsonTree = GetDataFromJsonFile(filePath);
            if (jsonTree == null)
            {
                message = CreateMessage($"tập tin import", EnumProcessType.DataNotExist, EnumMsgIcon.Error);
                return Json(new { status = false, message });
            }
            DataTable tbChuyenMuc = EDataTable.ToDataTableWithTypes(jsonTree.ChuyenMucs);
            DataTable tbTheLoai = EDataTable.ToDataTableWithTypes(jsonTree.TheLoais);
            //DataTable tbTacGia = EDataTable.ToDataTableWithTypes(jsonTree.TacGias);
            //DataTable tbTag = EDataTable.ToDataTableWithTypes(jsonTree.Tags);
            DataTable tbTinBai = EDataTable.ToDataTableWithTypes(jsonTree.TinBais);
            //DataTable tbTinBai_TinLienQuan = EDataTable.ToDataTableWithTypes(jsonTree.TinBai_TinLienQuans);
            DataTable tbTinBai_MucLuc = EDataTable.ToDataTableWithTypes(jsonTree.TinBai_MucLucs);
            DataTable tbTinBai_Tag = EDataTable.ToDataTableWithTypes(jsonTree.TinBai_Tags);
            //DataTable tbTinBai_DanhGia = EDataTable.ToDataTableWithTypes(jsonTree.TinBai_DanhGias);

            // lưu toàn bộ cây dữ liệu
            //ret = _tinBaiBiz.ImportData(tbChuyenMuc, tbTheLoai, tbTacGia, tbTag, tbTinBai, tbTinBai_TinLienQuan, tbTinBai_MucLuc, tbTinBai_Tag, tbTinBai_DanhGia, User.UserName);
            var ret = _tinBaiBiz.ImportData(tbChuyenMuc, tbTheLoai,/* tbTacGia, tbTag,*/ tbTinBai, /*tbTinBai_TinLienQuan,*/ tbTinBai_MucLuc, tbTinBai_Tag,/* tbTinBai_DanhGia,*/ User.UserName);

            if (ret == 3 || ret == 4)
            {
                if (ret == 3) // import tin bai moi thanh coong
                {
                    var importRecordSuccess = ImportRecords();  // true -> ImportRecords success 
                    var importImageSuccess = ImportImages();    // true -> ImportImages success
                    message = CreateMessage($"Lưu dữ liệu thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success);
                }
                else // ret ==4
                {
                    /*
                     trường hợp này ko có tin bài mới nào được import 
                        do đã import trứóc đó hoặc 
                        các tin bài này đã thuộc ds tin có chuyên mục/thể loại ko có trong site import (site nhận dữ liệu)
                     */
                    message = CreateMessage($"Bạn đã lưu dữ liệu này rồi", EnumProcessType.NonFormat, EnumMsgIcon.Success);
                }
                return Json(new { status = true, message });
            }
            else
            {
                message = CreateMessage($"Đã xảy ra lỗi khi lưu dữ liệu. Mã lỗi: " + ret, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return Json(new { status = false, message });
            }
        }

        TinBaiTreeExportModel_v2 GetDataFromJsonFile(string pathFile)
        {
            // đọc chuỗi dữ liệu JSON (bao gồm: các danh mục, các đối tượng liên quan...)
            string jsonData = this.ReadFile(pathFile);

            // cây dữ liệu tổng hợp
            var jsonTree = JsonConvert.DeserializeObject<TinBaiTreeExportModel_v2>(jsonData, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Objects });
            if (jsonTree == null || jsonTree.Ten_Du_Lieu != "ExportTinBai")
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
        #endregion

        /// <summary>
        /// Import ảnh từ filePath
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        bool ImportImages()
        {
            string pathImg = HostingEnvironment.MapPath(_imgsFolderPath);               //   HOST/Contents/imgs/news
            bool success = true;
            try
            {
                var folderImportImage = _tempFolderPath + _imgsFolderPath;
                folderImportImage = HostingEnvironment.MapPath(folderImportImage);      //  HOST\Contents\imports\TinBai\Temp/Contents/imgs/news/

                string[] folders = System.IO.Directory.GetDirectories(folderImportImage, "*", System.IO.SearchOption.AllDirectories);
                foreach (string f in folders)
                {
                    string folderName = f.Split('\\').LastOrDefault();
                    string destDirectory = Path.Combine(pathImg, folderName);
                    MoveDirectory(f, destDirectory);
                }
            }
            catch
            {
                success = false;
            }
            return success;
        }

        /// <summary>
        /// Import file âm thanh 
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        bool ImportRecords()
        {
            bool success = true;
            try
            {
                var folderImportRecord = _tempFolderPath + _recordsFolderPath;
                folderImportRecord = HostingEnvironment.MapPath(folderImportRecord);    //  HOST\Contents\imports\TinBai\Temp/Contents/records/

                string[] files = System.IO.Directory.GetFiles(folderImportRecord);      // ds records
                if (files.Length > 0)
                {
                    foreach (string f in files)
                    {
                        string destFileName = HostingEnvironment.MapPath(_recordsFolderPath) + System.IO.Path.GetFileName(f);
                        MoveFile(f, destFileName);
                    }
                }
            }
            catch
            {
                success = false;
            }
            return success;
        }

        /// <summary>
        /// Copy file từ sourceFileName đến destFileName
        /// </summary>
        /// <param name="sourceFileName">file import</param>
        /// <param name="destFileName">file trên host</param>
        void MoveFile(string sourceFileName, string destFileName)
        {
            // xóa file đã tồn tại 
            if (System.IO.File.Exists(destFileName))
            {
                System.IO.File.Delete(destFileName);
            }
            // copy file mới qua
            System.IO.File.Copy(sourceFileName, destFileName, true);
        }

        /// <summary>
        /// Copy thư mục sourceDirectory đến destDirectory
        /// </summary>
        /// <param name="sourceDirectory">Thư mục chưa file import</param>
        /// <param name="destDirectory">Thư mục trên host</param>
        void MoveDirectory(string sourceDirectory, string destDirectory)
        {
            if (System.IO.Directory.Exists(destDirectory))
            {
                // nếu đã có thư mục sẵn -> Copy và ghi đè file ảnh
                string[] files = System.IO.Directory.GetFiles(sourceDirectory);      // ds records
                if (files.Length > 0)
                {
                    foreach (string f in files)
                    {
                        string destFileName = Path.Combine(destDirectory, System.IO.Path.GetFileName(f));
                        MoveFile(f, destFileName);
                    }
                }
            }
            else
            {
                // nếu chưa có thư mục sẵn -> Copy hết thư mục đó qua
                Directory.Move(sourceDirectory, destDirectory);
            }
        }
    }
}
