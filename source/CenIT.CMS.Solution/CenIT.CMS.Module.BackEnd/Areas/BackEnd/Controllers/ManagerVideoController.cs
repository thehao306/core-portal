using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyMedia;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using ImageProcessor;
using System;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
//using MediaToolkit.Model;
//using MediaToolkit;
//using MediaToolkit.Options;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ManagerVideoController : AppController
    {
        private readonly Media_AlbumCache _albumCache;
        private readonly QLMVideoCache _videoCache;
        //private readonly QlMVideoBiz _videoBiz;
        private readonly string _videoTitle = AppProcessor.Messagor.GetMessage("Video_Title");
        private readonly string _albumFolderPath = (ConfigurationManager.AppSettings["AppAlbumFolder_Path"] ?? "/Contents/imgs/albums");
        private readonly string _extensionAnh = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg").ToLower();
        private readonly string _extensionVideo = (ConfigurationManager.AppSettings["ExtensionVideo"] ?? ".mp4").ToLower();
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.ashx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "");
        private readonly int _thumbWidth = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_Width"] ?? "600");
        private readonly int _thumbQuality = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_Quality"] ?? "24");
        private readonly int _thumbNumber = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_Number"] ?? "5");

        public ManagerVideoController()
        {
            _videoCache = new QLMVideoCache();
            //_videoBiz = new QlMVideoBiz();
            _albumCache = new Media_AlbumCache();
        }

        // GET: BackEnd/ManagerVideo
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
            var data = _videoCache.Get(out total, dataSearch, model.Album_ID);

            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        #region edit

        /// <summary>
        /// Chỉnh sửa thông tin Video
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _videoCache.GetById(id);
            if (model == null) return Json(new { status = false, message = CreateMessage($"{_videoTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            /*
            // code cũ
            // lấy các frame đang có trong cùng thư mục (bổ sung thêm hình thumb hiện tại nếu có)
            model.ListFrame = this.LoadListFrame(model.PathURL, Path.GetFileName(model.ThumbVideo));
            */
            model.List_Album = _albumCache.GetAllAlbums();
            model.ThumbVideo = model.ThumbVideo.Contains(model.PathURL) ? model.ThumbVideo : model.PathURL + "/" + model.ThumbVideo;  // ảnh đại diện 
            if (model.IsSaveLocal == false) // URL 
            {
                model.DuongDanVideo = model.FileName;
            }
            else  // FILE
            {
                model.DuongDanVideo = "";
            }
            return PartialView("_Edit", model);
        }

        /// <summary>
        /// Xử lý lưu thông tin Video sau khi chỉnh sửa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(QLMVideoModel model)
        {
            #region validate

            model.PathURL = this.CreateVideoDirectory(model.PathURL);
            bool isValid = true;
            if (model.Album_ID == 0)
            {
                isValid = false;
                ModelState.Remove("Album_ID");
                ModelState.AddModelError("Album_ID", "[Album] bắt buộc nhập");
            }
            if (string.IsNullOrEmpty(model.TitleVideo))
            {
                isValid = false;
                ModelState.AddModelError("TitleVideo", "[Tiêu đề] bắt buộc nhập");
            }

            if (model.IsSaveLocal == true)
            {
                // nếu có thay đổi video mới
                if (model.VideoFileBase != null)
                {
                    model.FileName = model.VideoFileBase.FileName;
                    // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                    var fileExtension = (Path.GetExtension(model.VideoFileBase.FileName) ?? "").ToLower();
                    if (string.IsNullOrEmpty(fileExtension) || _extensionVideo.Contains(fileExtension) == false || _extensionRejects.Contains(fileExtension))
                    {
                        isValid = false;
                        ModelState.AddModelError("FileName", "[Tập tin] không hợp lệ");
                    }
                }
                else if (string.IsNullOrEmpty(model.FileName))
                {
                    isValid = false;
                    ModelState.AddModelError("FileName", "[Tập tin] bắt buộc nhập");
                }
            }
            else
            {
                if (string.IsNullOrEmpty(model.DuongDanVideo))
                {
                    isValid = false;
                    ModelState.AddModelError("DuongDanVideo", "[Đường dẫn] bắt buộc nhập");
                }
                else if (IsValidUrl(model.DuongDanVideo) == false)
                {
                    isValid = false;
                    ModelState.AddModelError("DuongDanVideo", "[Đường dẫn] không hợp lệ");
                }
            }

            // hình đại diện
            // khi dùng link-video: bắt buộc nhập;
            // khi dùng file-video: bắt buộc nhập;
            /*
            // code cũ
            // khi dùng file-video: nếu người dùng không upload thì tự động lấy frame đầu tiên làm mặc định
            if (model.ImageFileBase != null)
            {
                if (_extensionAnh.ToLower().Contains(Path.GetExtension(model.ImageFileBase.FileName).ToLower()) == false)
                {
                    isValid = false;
                    ModelState.AddModelError("Image", "[Hình đại diện] không hợp lệ");
                }
            }
            else if (string.IsNullOrEmpty(model.ThumbVideo) && model.IsSaveLocal == false)
            {
                isValid = false;
                ModelState.AddModelError("Image", "[Hình đại diện] bắt buộc nhập");
            }
            */
            // lưu ảnh đại diện (2024: buộc có ảnh đại diện)
            if (model.ImageFileBase != null)
            {
                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                var fileExtension = (Path.GetExtension(model.ImageFileBase.FileName) ?? "").ToLower();
                if (string.IsNullOrEmpty(fileExtension) || _extensionAnh.Contains(fileExtension) == false || _extensionRejects.Contains(fileExtension))
                {
                    isValid = false;
                    ModelState.AddModelError("ThumbVideo", "[Hình đại diện] không hợp lệ");
                }
                model.ThumbVideo = this.OptimizeThumbVideo(model.ImageFileBase, model.PathURL);
            }

            if (string.IsNullOrEmpty(model.ThumbVideo))
            {
                isValid = false;
                ModelState.AddModelError("ThumbVideo", "[Hình đại diện] bắt buộc nhập");
            }

            if (isValid == false)
            {
                model.List_Album = _albumCache.GetAllAlbums();
                return PartialView("_Video", model);
            }

            #endregion

            if (model.IsSaveLocal) // save file-video
            {
                if (model.VideoFileBase != null)
                {
                    // xóa video cũ
                    if (System.IO.File.Exists(HostingEnvironment.MapPath(model.PathURL + "/" + model.FileName)))
                    {
                        try
                        {
                            System.IO.File.Delete(HostingEnvironment.MapPath(model.PathURL + "/" + model.FileName));
                        }
                        catch (Exception ex)
                        {
                            string msgEx = ex.Message;
                        }
                    }
                    model.FileName = model.VideoFileBase.FileName;
                    model.VideoFileBase.SaveAs(HostingEnvironment.MapPath(model.PathURL + "/" + model.FileName));
                    /*
                    // code cũ
                    // tạo các frame từ video
                    this.CreateFrames(model.PathURL + "/" + model.FileName, _thumbNumber);
                    // lấy frame đầu tiên làm ảnh đại diện
                    model.ListFrame = this.LoadListFrame(model.PathURL);
                    model.ThumbVideo = model.ListFrame.FirstOrDefault(fme => fme.FileName.StartsWith("fmeThumb_")).FileName;
                    */
                }
            }
            else // save link-video
            {
                model.FileName = model.DuongDanVideo;
            }

            /*
            // code cũ
            // lưu ảnh đại diện
            if (model.ImageFileBase != null)
            {
                // upload mới
                model.ThumbVideo = OptimizeThumbVideo(model.ImageFileBase, model.PathURL);
            }
            else
            {
                // chọn từ danh sách
                model.ThumbVideo = Path.GetFileName(model.ThumbVideo);
            }            
            // lấy các frame đang có trong cùng thư mục
            model.ListFrame = this.LoadListFrame(model.PathURL);
            */

            var id = _videoCache.Save(model, User.UserName);
            var response = CreateMessage($"Video [{model.TitleVideo}]", EnumProcessType.Edit, id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion

        #region add

        /// <summary>
        /// Thêm Video mới
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new QLMVideoModel();
            model.IsSaveLocal = false;
            model.List_Album = _albumCache.GetAllAlbums();
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Xử lý lưu thông tin Video sau khi thêm mới
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(QLMVideoModel model)
        {
            #region validate

            model.PathURL = this.CreateVideoDirectory();
            bool isValid = true;
            if (model.Album_ID == 0)
            {
                isValid = false;
                ModelState.Remove("Album_ID");
                ModelState.AddModelError("Album_ID", "[Album] bắt buộc nhập");
            }
            if (string.IsNullOrEmpty(model.TitleVideo))
            {
                isValid = false;
                ModelState.AddModelError("TitleVideo", "[Tiêu đề] bắt buộc nhập");
            }

            if (model.IsSaveLocal == true)
            {
                if (string.IsNullOrEmpty(model.FileName) || model.VideoFileBase == null)
                {
                    isValid = false;
                    ModelState.AddModelError("FileName", "[Tập tin] bắt buộc nhập");
                }
                else
                {
                    // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                    var fileExtension = (Path.GetExtension(model.VideoFileBase.FileName) ?? "").ToLower();
                    if (string.IsNullOrEmpty(fileExtension) || _extensionVideo.Contains(fileExtension) == false || _extensionRejects.Contains(fileExtension))
                    {
                        isValid = false;
                        ModelState.AddModelError("FileName", "[Tập tin] không hợp lệ");
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(model.DuongDanVideo))
                {
                    isValid = false;
                    ModelState.AddModelError("DuongDanVideo", "[Đường dẫn] bắt buộc nhập");
                }
                else if (IsValidUrl(model.DuongDanVideo) == false)
                {
                    isValid = false;
                    ModelState.AddModelError("DuongDanVideo", "[Đường dẫn] không hợp lệ");
                }
            }

            // hình đại diện
            // khi dùng link-video: bắt buộc nhập;
            // khi dùng file-video: bắt buộc nhập;
            /*
            // code cũ
            // khi dùng file-video: nếu người dùng không upload thì tự động lấy frame đầu tiên làm mặc định
            if (model.ImageFileBase != null)
            {
                if (_extensionAnh.ToLower().Contains(Path.GetExtension(model.ImageFileBase.FileName).ToLower()) == false)
                {
                    isValid = false;
                    ModelState.AddModelError("Image", "[Hình đại diện] không hợp lệ");
                }
            }
            else if (string.IsNullOrEmpty(model.ThumbVideo) && model.IsSaveLocal == false)
            {
                isValid = false;
                ModelState.AddModelError("Image", "[Hình đại diện] bắt buộc nhập");
            }
            */
            if (model.ImageFileBase != null)
            {
                // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                var fileExtension = (Path.GetExtension(model.ImageFileBase.FileName) ?? "").ToLower();
                if (string.IsNullOrEmpty(fileExtension) || _extensionAnh.Contains(fileExtension) == false || _extensionRejects.Contains(fileExtension))
                {
                    isValid = false;
                    ModelState.AddModelError("ThumbVideo", "[Hình đại diện] không hợp lệ");
                }
                model.ThumbVideo = this.OptimizeThumbVideo(model.ImageFileBase, model.PathURL);
            }

            if (string.IsNullOrEmpty(model.ThumbVideo))
            {
                isValid = false;
                ModelState.AddModelError("ThumbVideo", "[Hình đại diện] bắt buộc nhập");
            }

            if (isValid == false)
            {
                model.List_Album = _albumCache.GetAllAlbums();
                return PartialView("_Video", model);
            }

            #endregion

            if (model.IsSaveLocal) // save file-video
            {
                if (model.VideoFileBase != null)
                {
                    model.FileName = model.VideoFileBase.FileName;
                    model.VideoFileBase.SaveAs(HostingEnvironment.MapPath(model.PathURL + "/" + model.FileName));
                    /*
                    // tạo các frame từ video
                    this.CreateFrames(model.PathURL + "/" + model.FileName, _thumbNumber);
                    // lấy frame đầu tiên làm ảnh đại diện
                    model.ListFrame = this.LoadListFrame(model.PathURL);
                    model.ThumbVideo = model.ListFrame.FirstOrDefault(fme => fme.FileName.StartsWith("fmeThumb_")).FileName;
                    */
                }
            }
            else // save link-video
            {
                model.FileName = model.DuongDanVideo;
                /*
                // code cũ
                // lưu ảnh đại diện
                if (model.ImageFileBase != null)
                {
                    model.ThumbVideo = this.OptimizeThumbVideo(model.ImageFileBase, model.PathURL);
                }
                */
            }

            /*
            // code cũ
            // lấy các frame đang có trong cùng thư mục
            model.ListFrame = this.LoadListFrame(model.PathURL);
            */

            var id = _videoCache.Save(model, User.UserName);
            var response = CreateMessage($"Video [{model.TitleVideo}]", EnumProcessType.Add, id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion

        #region delete

        /// <summary>
        /// Xóa Video
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _videoCache.GetById(id);
            if (model == null) return Json(new { status = true, message = CreateMessage("Video", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"), $"<b>Video [{model.TitleVideo}]</b>");
            return PartialView("_Delete", model);
        }

        /// <summary>
        /// Xử lý xóa Video khi nhấn nút xóa
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(QLMVideoModel model)
        {
            var deleted = _videoCache.Delete(model);
            if (deleted)
            {
                var absoluteAlbumFolderPath = HostingEnvironment.MapPath(model.PathURL);
                if (Directory.Exists(absoluteAlbumFolderPath))
                {
                    Directory.Delete(absoluteAlbumFolderPath, true);
                }
            }
            var response = CreateMessage($"Video [{model.TitleVideo}]", EnumProcessType.Delete, deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = deleted, message = response });
        }

        /// <summary>
        /// kiểm tra chuỗi có dạng Url chuẩn không ?
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsValidUrl(string url)
        {
            return Uri.IsWellFormedUriString(url, UriKind.Absolute);
        }

        #endregion

        #region Non-Action

        /*
        /// <summary>
        /// lấy các frame đang có trong thư mục
        /// </summary>
        /// <param name="pathDir">thư mục chứa hình (path tương đối)</param>
        /// <param name="includeThumb">tên hình cần bổ sung thêm</param>
        /// <returns></returns>
        [NonAction]
        private List<QLMVideoFrameModel> LoadListFrame(string pathDir, string includeThumb = "")
        {
            var lstFrame = new List<QLMVideoFrameModel>();
            var absoluteFolderPath = HostingEnvironment.MapPath(pathDir);
            if (Directory.Exists(absoluteFolderPath))
            {
                try
                {
                    //var lstFile = System.IO.Directory.EnumerateFiles(absoluteFolderPath, "*.*", SearchOption.TopDirectoryOnly).Where(s => s.EndsWith(".mp3") || s.EndsWith(".jpg"));
                    var lstFile = System.IO.Directory.EnumerateFiles(absoluteFolderPath, "*.*", SearchOption.TopDirectoryOnly).Where(f => _extensionAnh.Contains(Path.GetExtension(f).ToLower()));
                    //var lstFile = System.IO.Directory.EnumerateFiles(absoluteFolderPath, "fmeThumb_*.jpg", SearchOption.TopDirectoryOnly);
                    foreach (var filePath in lstFile)
                    {
                        lstFrame.Add(new QLMVideoFrameModel()
                        {
                            LinkFrame = pathDir + "/" + Path.GetFileName(filePath),     // chỉ lấy path tương đối
                            PathURL = pathDir,
                            FileName = Path.GetFileName(filePath),
                            TitleFrame = Path.GetFileName(filePath)
                        });
                    }
                    // bổ sung thêm hình
                    string lnk = pathDir + "/" + includeThumb;
                    if (includeThumb.Trim() != "" && !lstFrame.Exists(f => f.LinkFrame == lnk))
                    {
                        lstFrame.Add(new QLMVideoFrameModel()
                        {
                            LinkFrame = lnk,
                            PathURL = pathDir,
                            FileName = includeThumb,
                            TitleFrame = includeThumb
                        });
                    }
                }
                catch (Exception ex)
                {
                    string exm = ex.Message;
                }
            }
            return lstFrame;
        }
        */

        /*
        /// <summary>
        /// tạo các frame từ video
        /// </summary>
        /// <param name="fileVideo">path file video</param>
        /// <param name="fileNumber">số lượng file cần tạo</param>
        /// <returns></returns>
        [NonAction]
        private int CreateFrames(string fileVideo, int fileNumber = 5)
        {
            var absoluteFile = HostingEnvironment.MapPath(fileVideo);
            var absoluteFolder = absoluteFile.Replace(Path.GetFileName(fileVideo), "");
            if (!System.IO.File.Exists(absoluteFile)) return -1;
            var inputFile = new MediaFile { Filename = absoluteFile };
            using (var engine = new Engine(HostingEnvironment.MapPath("~/Contents/ffmpeg.exe"))) // TEST
            {
                try
                {
                    // tìm và xóa frame cũ
                    var lstFileOld = System.IO.Directory.EnumerateFiles(absoluteFolder, $"fmeThumb_*.jpg", SearchOption.TopDirectoryOnly);
                    foreach (string fileOld in lstFileOld)
                    {
                        if (System.IO.File.Exists(fileOld)) System.IO.File.Delete(fileOld);
                    }
                    // tạo frame ở các thời điểm khác nhau...
                    engine.GetMetadata(inputFile);
                    int videoTime = inputFile.Metadata.Duration.Seconds;
                    for (int i = 0; i < fileNumber; i++)
                    {
                        int width = 600;
                        int height = 400;
                        // optimize size
                        var arrSize = inputFile.Metadata.VideoData.FrameSize.Split('x');
                        if (arrSize != null && arrSize.Length > 0)
                        {
                            width = int.Parse(arrSize[0]);
                            height = int.Parse(arrSize[1]);
                            if (width > _thumbWidth)
                            {
                                width = _thumbWidth;
                                height = Convert.ToInt16(2.00 / 3 * _thumbWidth);
                            }
                        }
                        var absThumbName = absoluteFolder + $"fmeThumb_{1 + i}_{Path.GetRandomFileName().Substring(0, 5)}.jpg";
                        var outputFile = new MediaFile { Filename = absThumbName };
                        var options = new ConversionOptions
                        {
                            Seek = TimeSpan.FromSeconds((1 + i * videoTime / fileNumber)),
                            CustomWidth = width,
                            CustomHeight = height
                        };
                        engine.GetThumbnail(inputFile, outputFile, options);
                    }
                }
                catch (Exception ex)
                {
                    string exm = ex.Message;
                    return -1;
                }
            }
            return fileNumber;
        }
        */

        /// <summary>
        /// tạo thư mục chứa bộ video & các thumbnail có dạng [yyyyMM]_video_[chuỗi ngẫu nhiên]
        /// </summary>
        /// <param name="path">đường dẫn nếu có (path tương đối)</param>
        /// <returns>path (tương đối)</returns>
        [NonAction]
        private string CreateVideoDirectory(string path = null)
        {
            // nếu chưa có đường dẫn thì tạo mới
            if (string.IsNullOrEmpty(path))
            {
                path = _albumFolderPath + "/" + DateTime.Today.ToString("yyyyMM");  // thư mục theo quy định
                path += "/" + DateTime.Now.ToString("yyyyMMddHHmmss");              // thư mục riêng của video & thumb
            }
            var absPath = HostingEnvironment.MapPath(path);
            // nếu chưa có thư mục thì tạo mới
            if (!Directory.Exists(absPath)) Directory.CreateDirectory(absPath);
            return path;
        }

        /// <summary>
        /// tạo tên tập tin ngẫu nhiên có dạng [tên file]_[chuỗi ngẫu nhiên]
        /// </summary>
        /// <param name="pathFile">đường dẫn hoặc tên tập tin</param>
        /// <returns>tên tập tin có chuỗi ngẫu nhiên</returns>
        [NonAction]
        private string CreateFileName(string pathFile)
        {
            // nếu chưa có 
            if (string.IsNullOrEmpty(pathFile)) pathFile = "thumb.jpg";
            return Path.GetFileName(pathFile).Replace(".", "_" + Path.GetRandomFileName().Substring(0, 5) + ".");
        }

        /// <summary>
        /// Lưu hình đại diện và tối ưu dung lượng
        /// </summary>
        /// <param name="file">tập tin upload</param>
        /// <param name="pathURL">thư mục chứa</param>
        /// <returns>tên file</returns>
        [NonAction]
        string OptimizeThumbVideo(HttpPostedFileBase file, string pathURL)
        {
            var fileName = this.CreateFileName(file.FileName);
            try
            {
                string pathImg = HostingEnvironment.MapPath(pathURL + "/" + fileName);
                file.SaveAs(pathImg);
                /*
                Image imgPhoto = Image.FromStream(file.InputStream);
                int width = imgPhoto.Width;
                int height = imgPhoto.Height;
                if (width > _thumbWidth)
                {
                    width = _thumbWidth;
                    height = Convert.ToInt16(1.00 * _thumbWidth * height / width);
                }
                // tối ưu và chép đè
                EImage.Resize(absPath, width, height, _thumbQuality);
                */
                // lưu lại ảnh đã thay đổi kích thước, chất lượng
                using (var imageFactory = new ImageFactory())
                {
                    imageFactory.Load(pathImg)
                                .Resize(new Size(_thumbWidth, 0)) // chiều cao tự động
                                .Quality(_thumbQuality)
                                .Save(pathImg);
                }
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }
            return fileName;
        }

        #endregion
    }
}