using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using Newtonsoft.Json;
using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ExportVideoController : AppController
    {
        private readonly string _exportFolderPath = @"/Contents/Export";
        private readonly string _tempFolderPath = @"/Contents/Export/Temp";
        private readonly Media_AlbumBiz _albumBiz = new Media_AlbumBiz();
        private readonly QlMVideoBiz _videoBiz = new QlMVideoBiz();

        // GET: BackEnd/ExportVideo
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            var searchModel = new ExportVideoSearchModel();
            return View(searchModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetExport(ExportVideoSearchModel searchModel)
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
            var data = _videoBiz.GetExport(out total, dataSearch, searchModel);
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        #region export-data 

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ExportData(ExportVideoSearchModel searchModel)
        {
            ClearLastDataExport();
            XuLyDataJson(searchModel);
            // tạo file nén (toàn bộ file trong thư mục tạm)
            string fileZip = _exportFolderPath + string.Format(@"/ExportVideo_{0}.zip", DateTime.Now.ToString("yyyyMMddHHmmss")); // /Contents/Export/export.zip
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
        void XuLyDataJson(ExportVideoSearchModel searchModel)
        {
            var lstVideo = _videoBiz.ExportData(searchModel);
            foreach (var item in lstVideo)
            {
                if (item.IsSaveLocal) // không sao chép video online
                {
                    SaoChepTapTin(item.PathURL + @"/" + item.FileName);
                }
                SaoChepTapTin(item.PathURL + @"/" + item.ThumbVideo);
            }
            // lấy danh sách danh mục mới nhất
            var lstAlbum = _albumBiz.ExportAll();
            foreach (var item in lstAlbum)
            {
                SaoChepTapTin(item.URL_Thumb);
            }
            // cây dữ liệu tổng hợp
            var jsonTree = new VideoTreeExportModel
            {
                Albums = lstAlbum,
                Videos = lstVideo,
            };
            // chuỗi dữ liệu
            string jsonData = JsonConvert.SerializeObject(jsonTree, Formatting.Indented);
            // tạo url
            string fileJson = HostingEnvironment.MapPath(_tempFolderPath + string.Format(@"/export_video_{0}.json", DateTime.Now.ToString("yyyyMMddHHmmss")));    // {host}/Contents/Export/Temp/export.json
            // tạo cây thư mục theo url
            new FileInfo(fileJson).Directory.Create();
            // tạo file json
            using (var writer = new BinaryWriter(System.IO.File.OpenWrite(fileJson)))
            {
                byte[] byteArray = Encoding.UTF8.GetBytes(jsonData);
                writer.Write(byteArray);
                writer.Flush();
                writer.Close();
            }
        }

        /// <summary>
        /// Sao chép file qua thư mục tạm, chỉ lấy các file trong thư mục [Contents]
        /// </summary>
        [NonAction]
        void SaoChepTapTin(string duongDan)
        {
            if (!string.IsNullOrEmpty(duongDan) && duongDan.Contains("Contents"))
            {
                duongDan = duongDan.Trim();
                if ((duongDan.StartsWith(@"/") || duongDan.StartsWith(@"\")) == false)
                {
                    duongDan = "/" + duongDan;
                }
                // chuyển ảnh qua temp (với đường dẫn bất kỳ)
                string fileGoc = HostingEnvironment.MapPath(duongDan);                      // {host}/Contents/imgs/albums/yyyyMM/abc.png
                string fileTam = HostingEnvironment.MapPath(_tempFolderPath + duongDan);    // {host}/Contents/Export/Temp/Contents/imgs/albums/yyyyMM/abc.png
                if (System.IO.File.Exists(fileGoc))
                {
                    // tạo cây thư mục theo url và sao chép
                    new FileInfo(fileTam).Directory.Create();
                    System.IO.File.Copy(fileGoc, fileTam, true);
                }
            }
        }

        #endregion

    }
}