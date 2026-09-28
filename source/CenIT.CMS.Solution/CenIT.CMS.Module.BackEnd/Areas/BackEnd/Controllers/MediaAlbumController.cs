using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Gallery;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class MediaAlbumController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("MediaAlbum_Title");
        private readonly string _albumFolderPath = ConfigurationManager.AppSettings["AppAlbumFolder_Path"];
        private readonly Media_AlbumCache _albumCache;

        public MediaAlbumController()
        {
            _albumCache = new Media_AlbumCache();
        }

        // GET: BackEnd/Album
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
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
            var data = _albumCache.Get(out total, dataSearch);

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
            var model = new Media_AlbumModel();
            return PartialView("_Add", model);
        }

        /// <summary>
        /// Validate hinh anh
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        string ValidateImgMess(string urlImg = null, HttpPostedFileBase file = null)
        {
            //url == null && file == null->loi null
            //url == null && file <> null->validate file
            //url <> null && file <> null->validate file
            //url <> null && file == null->ko check

            if (file != null)
            {
                if (file == null)
                {
                    return "Dữ liệu [Ảnh đại diện Album] bắt buộc nhập";
                }
                else
                {
                    string listExtension = ".jpeg,.png,.gif,.jpg";
                    if (!listExtension.Contains(Path.GetExtension(file.FileName).ToLower()))
                    {
                        return "Dữ liệu [Ảnh đại diện Album] không đúng định dạng";
                    }
                    else
                    {
                        return "";
                    }
                }
            }
            else
            {
                return urlImg == null ? "Dữ liệu [Ảnh đại diện Album] bắt buộc nhập" : "";
            }
        }

        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(Media_AlbumModel model)
        {
            string validateImgMess = ValidateImgMess(model.URL_Thumb, model.ThumbFileBase);
            if (!ModelState.IsValid || validateImgMess.Length > 0)
            {
                if (validateImgMess.Length > 0)
                {
                    ModelState.AddModelError("URL_Thumb", validateImgMess);
                }
                return PartialView("_mediaAlbum", model);
            }

            if (!ModelState.IsValid) return PartialView("_mediaAlbum", model);
            //Ma code album tao tu dong
            model.Album_Code = "Album_" + DateTime.Now.ToString("yyyyMMddHHmmss");

            //Thao tac xu ly save file
            if (model.ThumbFileBase != null)
            {
                model.Name_Thumb = model.Album_Code + $"{Path.GetExtension(model.ThumbFileBase.FileName)}";

                var absoluteAlbumFolderPath = HostingEnvironment.MapPath(_albumFolderPath);
                absoluteAlbumFolderPath = Path.Combine(absoluteAlbumFolderPath, model.Album_Code);

                if (!Directory.Exists(absoluteAlbumFolderPath)) Directory.CreateDirectory(absoluteAlbumFolderPath);
                //chuyen file vao thu muc 
                model.ThumbFileBase.SaveAs(Path.Combine(absoluteAlbumFolderPath, model.Name_Thumb));

                model.URL_Thumb = _albumFolderPath + "/" + model.Album_Code + "/" + model.Name_Thumb;
            }

            model.CreatedBy = User.UserName;

            //Luu thong tin album
            var albumID = _albumCache.Save(model);

            //Hien thi ket qua
            var response = CreateMessage($"{_funcName} [{model.Album_Name}]", EnumProcessType.Add, albumID > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _albumCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.Album_Name}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(Media_AlbumModel model)
        {
            var deleted = _albumCache.Delete(model);
            var absoluteAlbumFolderPath = HostingEnvironment.MapPath(_albumFolderPath);
            //absoluteAlbumFolderPath = Path.Combine(absoluteAlbumFolderPath, model.Album_Code);
            if (Directory.Exists(absoluteAlbumFolderPath) && deleted > 0)
            {
                DirectoryInfo yourRootDir = new DirectoryInfo(absoluteAlbumFolderPath);
                foreach (DirectoryInfo dir in yourRootDir.GetDirectories())
                {
                    if (dir.FullName.Contains(model.Album_Code))
                    {
                        DeleteDirectory(dir.FullName, false);
                    }
                }

            }

            string response;
            if (deleted == -2)
            {
                response = CreateMessage($"Có hình ảnh hoặc video đã được gắn trong album [{model.Album_Name}]", EnumProcessType.NonFormat, EnumMsgIcon.Error);
            }
            else
            {
                response = CreateMessage($"{_funcName} [{model.Album_Name}]", EnumProcessType.Delete,
                deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            }

            return Json(new { status = true, message = response });
        }


        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _albumCache.GetById(id);

            //Lay duoc url_thumb

            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(Media_AlbumModel model)
        {
            if (!ModelState.IsValid) return PartialView("_mediaAlbum", model);

            //Thao tac xu ly save file
            if (model.ThumbFileBase != null)
            {
                model.Name_Thumb = model.Album_Code + EString.RandomStringNumber(model.Album_Name.Length) + $"{Path.GetExtension(model.ThumbFileBase.FileName)}";

                var absoluteAlbumFolderPath = HostingEnvironment.MapPath(_albumFolderPath);
                absoluteAlbumFolderPath = Path.Combine(absoluteAlbumFolderPath, model.Album_Code);

                if (!Directory.Exists(absoluteAlbumFolderPath)) Directory.CreateDirectory(absoluteAlbumFolderPath);
                DirectoryInfo di = new DirectoryInfo(absoluteAlbumFolderPath);
                foreach (FileInfo file in di.EnumerateFiles())
                {
                    file.Delete();
                }
                //chuyen file vao thu muc 
                model.ThumbFileBase.SaveAs(Path.Combine(absoluteAlbumFolderPath, model.Name_Thumb));

                model.URL_Thumb = _albumFolderPath + "/" + model.Album_Code + "/" + model.Name_Thumb;
            }
            //Luu thong tin album
            var albumID = _albumCache.Save(model);

            var response = CreateMessage($"{_funcName} [{model.Album_Name}]", EnumProcessType.Edit, albumID > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        public static void DeleteDirectory(string directoryName, bool checkDirectiryExist)
        {
            if (Directory.Exists(directoryName))
                Directory.Delete(directoryName, true);
            else if (checkDirectiryExist)
                throw new SystemException("Directory you want to delete is not exist");
        }
    }
}