using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.IO.Compression;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ExportVanBanController : AppController
    {
        private readonly string _exportFolderPath = @"/Contents/Export";
        private readonly string _tempFolderPath = @"/Contents/Export/Temp";
        private readonly VbVanBanBiz _vanBanDB = new VbVanBanBiz();
        private readonly VbLoaiVanBanBiz _loaiVanBanDB = new VbLoaiVanBanBiz();
        private readonly VbNoiBanHanhBiz _noiBanHanhDB = new VbNoiBanHanhBiz();
        private readonly VbLinhVucBiz _linhVucDB = new VbLinhVucBiz();
        private readonly VbFileUploadBiz _fileUploadDB = new VbFileUploadBiz();

        // GET: BackEnd/ExportVanBan
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            var searchModel = new VanBanSearchModel();
            return View(searchModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetExport(VanBanSearchModel searchModel)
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
            var data = _vanBanDB.GetExport(out total, dataSearch, searchModel);
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }
        
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ExportData(VanBanSearchModel searchModel)
        {
            ClearLastDataExport();
            XuLyDataJson(searchModel);
            // tạo file nén (toàn bộ file trong thư mục tạm)
            string fileZip = _exportFolderPath + string.Format(@"/ExportVanBan_{0}.zip", DateTime.Now.ToString("yyyyMMddHHmmss")); // /Contents/Export/export.zip
            ZipFile.CreateFromDirectory(HostingEnvironment.MapPath(_tempFolderPath), HostingEnvironment.MapPath(fileZip));
            var message = CreateMessage($"Đã export thành công.", EnumProcessType.NonFormat, EnumMsgIcon.Success);
            return Json(new { status = true, message, pathFile = fileZip });
        }

        void ClearLastDataExport()
        {
            // xóa dữ liệu export trước đó
            if (Directory.Exists(HostingEnvironment.MapPath(_exportFolderPath)))
            {
                new DirectoryInfo(HostingEnvironment.MapPath(_exportFolderPath)).Delete(true);  // {host}/Contents/Export
            }
            // tạo cây thư mục tạm
            Directory.CreateDirectory(HostingEnvironment.MapPath(_tempFolderPath)); // {host}/Contents/Export/Temp
        }

        /// <summary>
        /// Tạo cây nội dung cần export, sao chép các file liên quan qua thư mục tạm
        /// </summary>
        [NonAction]
        void XuLyDataJson(VanBanSearchModel searchModel)
        {
            var lstVanBan = _vanBanDB.ExportData(searchModel);
            string strListVBID = "";
            // lấy danh sách các VBID
            foreach (var vb in lstVanBan)
            {
                strListVBID += "," + vb.VBID.ToString();
            }
            // lấy danh sách lĩnh vực đã sử dụng trong các văn bản
            var lstVanBan_LinhVuc = _linhVucDB.ExportByVBID(strListVBID);
            // lấy danh sách tập tin đính kèm trong các văn bản
            var lstFileUpload = _fileUploadDB.ExportByVBID(strListVBID);
            // lấy danh sách danh mục mới nhất
            var lstLoaiVanBan = _loaiVanBanDB.ExportAll();
            var lstNoiBanHanh = _noiBanHanhDB.ExportAll();
            var lstLinhVuc = _linhVucDB.ExportAll();
            // cây dữ liệu tổng hợp
            var jsonTree = new VanBanTreeExportModel
            {
                LoaiVanBans = lstLoaiVanBan,
                NoiBanHanhs = lstNoiBanHanh,
                LinhVucs = lstLinhVuc,
                VanBans = lstVanBan,
                VanBan_LinhVucs = lstVanBan_LinhVuc,
                VanBan_FileUploads = lstFileUpload
            };
            // tạo chuỗi dữ liệu JSON
            string jsonData = JsonConvert.SerializeObject(jsonTree, Formatting.Indented);
            // tạo file
            string fileJson = HostingEnvironment.MapPath(_tempFolderPath + string.Format(@"/export_van_ban_{0}.json", DateTime.Now.ToString("yyyyMMddHHmmss")));    // {host}/Contents/Export/Temp/export.json
            // tạo cây thư mục theo url
            new FileInfo(fileJson).Directory.Create();
            using (var writer = new BinaryWriter(System.IO.File.OpenWrite(fileJson)))
            {
                byte[] byteArray = Encoding.UTF8.GetBytes(jsonData);
                writer.Write(byteArray);
                writer.Flush();
                writer.Close();
            }
        }


    }
}