using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using ImageProcessor;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ImageManagerController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Picture");
        private readonly string _albumFolderPath = ConfigurationManager.AppSettings["AppAlbumFolder_Path"];
        private readonly int _newsShareFBWidth = int.Parse(ConfigurationManager.AppSettings["Image_ShareFB_Width"]);
        private readonly int _newsThumbQuality = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_Quality"]);
        private readonly Media_PictureCache _picCache;
        private readonly Media_AlbumCache _albumCache;

        public ImageManagerController()
        {
            _picCache = new Media_PictureCache();
            _albumCache = new Media_AlbumCache();
        }

        // GET: BackEnd/ImageManager
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            int total;
            var model = new Media_AlbumViewModel
            {
                Album_ID = 0,
                ListAlbum = _albumCache.Get(out total) // get droplist
            };
            return View(model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(Media_AlbumViewModel model)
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
            var data = _picCache.Get(model.Album_ID, out total, dataSearch);
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        #region thêm mới 

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new Media_PictureModel();
            int total;
            model.ListAlbum = _albumCache.Get(out total); // get droplist
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(Media_PictureModel model)
        {
            int total;
            model.ListAlbum = _albumCache.Get(out total); // get droplist
            // kiểm tra thư viện
            var album = _albumCache.GetById(model.Album_ID);
            if (album == null)
            {
                ModelState.AddModelError("Album_ID", $"[{AppProcessor.Messagor.GetMessage("MediaAlbum")}] không tồn tại");
                return PartialView("_Picture", model);
            }

            album.Album_Code = DateTime.Now.ToString("yyyyMM");
            // tạo đường dẫn thư mục
            string fileFolder = Path.Combine(_albumFolderPath, album.Album_Code);
            string fileFolderAbsolute = HostingEnvironment.MapPath(fileFolder);
            if (!Directory.Exists(fileFolderAbsolute)) Directory.CreateDirectory(fileFolderAbsolute);
            // kiểm tra định dạng (hack upload file by request object)
            if (Request.Files != null && Request.Files.Count > 0)
            {
                // đã có ít nhất một tập tin
                ModelState.Remove("FileName");
                ModelState.Remove("PathURL");
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    string uploadError; // [ATTT SEC-FILE-01] ly do cu the
                    if (!IsSafeUpload(file, model.UploadExtensions, out uploadError))
                    {
                        var lyDo = string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ !" : uploadError;
                        ModelState.AddModelError("FileName", file.FileName + ": " + lyDo);
                    }
                }
            }
            // valid
            if (!ModelState.IsValid)
            {
                return PartialView("_Picture", model);
            }

            var ret = 0;
            if (Request.Files != null && Request.Files.Count > 0)
            {
                // tạo bảng hình ảnh và lưu tập tin lên server
                var tbPicture = new DataTable();
                tbPicture.Columns.Add("Album_ID");
                tbPicture.Columns.Add("URLPath");
                tbPicture.Columns.Add("NameFile");
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    model.PathURL = OptimizeImage(file);
                    model.FileName = Path.GetFileName(model.PathURL);
                    var dr = tbPicture.NewRow();
                    dr["Album_ID"] = model.Album_ID;
                    dr["URLPath"] = model.PathURL;
                    dr["NameFile"] = model.FileName;
                    tbPicture.Rows.Add(dr);
                }
                // lưu nhiều hình ảnh khi thêm mới
                ret = _picCache.SaveList(tbPicture, model.TitlePicture, User.UserName);
            }
            var response = CreateMessage($"{_funcName}", EnumProcessType.Add, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = ret, message = response });
        }

        #endregion

        #region edit 

        [NonAction]
        private string CreateFileName(string filename)
        {
            string ext = Path.GetExtension(filename);
            filename = Path.GetFileNameWithoutExtension(filename);
            filename = DateTime.Now.ToString("yyyyMM") + "_" + EString.RandomNumber(4) + "_" + filename;
            return filename + ext;
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _picCache.GetById(id);
            if (model == null) return Json(new { status = true, message = CreateMessage($"{_funcName}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            int total;
            model.ListAlbum = _albumCache.Get(out total); // get droplist
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(Media_PictureModel model)
        {
            int total;
            model.ListAlbum = _albumCache.Get(out total); // get droplist
            var album = _albumCache.GetById(model.Album_ID);
            if (album == null)
            {
                ModelState.AddModelError("Album_ID", $"[{AppProcessor.Messagor.GetMessage("MediaAlbum")}] không tồn tại");
                return PartialView("_Picture", model);
            }
            // tạo đường dẫn thư mục
            var urls = model.PathURL.Split('/');
            album.Album_Code = urls[urls.Length - 1];
            string fileFolder = Path.Combine(_albumFolderPath, album.Album_Code);
            string fileFolderAbsolute = HostingEnvironment.MapPath(fileFolder);
            if (!Directory.Exists(fileFolderAbsolute)) Directory.CreateDirectory(fileFolderAbsolute);
            // valid
            if (!ModelState.IsValid)
            {
                return PartialView("_Picture", model);
            }

            var ret = 0;
            // nếu thay đổi tập tin mới
            if (Request.Files != null && Request.Files.Count > 0)
            {
                // xóa tập tin cũ trên server
                string filePathAbsolute = HostingEnvironment.MapPath(model.PathURL);
                if (System.IO.File.Exists(filePathAbsolute))
                {
                    System.IO.File.Delete(filePathAbsolute);
                }
                // lưu tập tin mới lên server
                HttpPostedFileBase file = Request.Files[0];
                string uploadError; // [ATTT SEC-FILE-01] ly do cu the
                if (!IsSafeUpload(file, model.UploadExtensions, out uploadError))
                {
                    ModelState.AddModelError("FileName",
                        string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ !" : uploadError);
                    return PartialView("_Picture", model);
                }
                //string fname = CreateFileName(file.FileName);
                //file.SaveAs(Path.Combine(fileFolderAbsolute, fname));
                //model.FileName = fname;
                model.PathURL = OptimizeImage(file);
                model.FileName = Path.GetFileName(model.PathURL);
            }
            // lưu chỉ một hình ảnh khi cập nhật
            model.UpdatedBy = User.UserName;
            ret = _picCache.Update(model);
            var response = CreateMessage($"{_funcName} [{model.FileName}]", EnumProcessType.Edit, (ret > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error));
            return Json(new { status = ret, message = response });
        }

        #endregion

        #region xóa 

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _picCache.GetById(id);
            if (model == null) return Json(new { status = true, message = CreateMessage($"{_funcName} [{model.FileName}] ", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"), $"{_funcName} [{model.FileName}] ");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Media_PictureModel model)
        {
            var deleted = _picCache.Delete(model);
            // xóa tập tin cũ trên server
            string filePathAbsolute = HostingEnvironment.MapPath(model.PathURL);
            if (deleted && System.IO.File.Exists(filePathAbsolute))
            {
                System.IO.File.Delete(filePathAbsolute);
            }
            var response = CreateMessage($"{_funcName} [{model.FileName}] ", EnumProcessType.Delete, deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = deleted, message = response });
        }

        #endregion

        /// <summary>
        /// Lưu hình đại diện và tối ưu dung lượng
        /// </summary>
        /// <param name="file">tập tin upload</param>
        /// <param name="fileName"></param>
        /// <returns>tên file</returns>
        string OptimizeImage(HttpPostedFileBase file)
        {
            string fileName = CreateFileName(file.FileName);
            string pathFile = Path.Combine(_albumFolderPath, DateTime.Now.ToString("yyyyMM"), Path.GetFileName(fileName));
            string pathImg = HostingEnvironment.MapPath(pathFile);
            file.SaveAs(pathImg);
            try
            {
                // chất luong x2 ảnh tin bài 
                int chatLuongAnh = _newsThumbQuality * 2;
                chatLuongAnh = (chatLuongAnh > 100 ? 100 : chatLuongAnh);
                /*
                Image imgPhoto = Image.FromStream(file.InputStream);
                int width = imgPhoto.Width;
                int height = imgPhoto.Height;
                if (width > _newsShareFBWidth)
                {
                    width = _newsShareFBWidth;
                    height = Convert.ToInt16(1.00 * _newsShareFBWidth * height / width);
                }
                EImage.Resize(pathImg, width, height, chatLuongAnh);
                */
                using (var imageFactory = new ImageFactory())
                {
                    imageFactory.Load(pathImg)
                                .Resize(new Size(_newsShareFBWidth, 0)) // chiều cao tự động
                                .Quality(chatLuongAnh)
                                .Save(pathImg);
                }
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }
            return pathFile;
        }
    }
}