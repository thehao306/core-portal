using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanLyBanner;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class BannerController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Banner_Title");
        private readonly string _bannerFolderPath = ConfigurationManager.AppSettings["AppBannerFolder_Path"]; // /Contents/imgs/banner
        private readonly string _bannerSetWidth = ConfigurationManager.AppSettings["BannerSaveWidth"] ?? "800"; 
        private readonly string _bannerSetQuality = ConfigurationManager.AppSettings["BannerSaveQuality"] ?? "80";
        private readonly TU_BannerCache _bannerCache;
        public BannerController()
        {
            _bannerCache = new TU_BannerCache();
        }

        // GET: BackEnd/Banner
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View(new TU_BannerModel { LanguageKey = "" });
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(TU_BannerModel model)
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
            var data = _bannerCache.Get(out total, model,dataSearch);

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
            var model = new TU_BannerModel();
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(TU_BannerModel model)
        {
            if (!ModelState.IsValid) return PartialView("_Banner", model);
            if (model.ImageFileBase == null)
            {
                ModelState.AddModelError("URL_Image", "Bạn chưa chọn ảnh Banner");
                return PartialView("_Banner", model);
            }
            string uploadError; // [ATTT SEC-FILE-01] lay ly do cu the de bao cho nguoi dung
            if (!IsSafeUpload(model.ImageFileBase, model.UploadExtensions, out uploadError))
            {
                ModelState.AddModelError("URL_Image",
                    string.IsNullOrEmpty(uploadError) ? "Tập tin không hợp lệ !" : uploadError);
                return PartialView("_Banner", model);
            }

            model.UserName = User.UserName;
            var bannerCode = "Banner_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            //Thao tac xu ly save file
            if (model.ImageFileBase != null)
            {
                model.Name_Image = bannerCode + $"{Path.GetExtension(model.ImageFileBase.FileName)}";
                var absoluteAvatarFolderPath = HostingEnvironment.MapPath(_bannerFolderPath);
                absoluteAvatarFolderPath = Path.Combine(absoluteAvatarFolderPath, bannerCode);
                if (!Directory.Exists(absoluteAvatarFolderPath)) Directory.CreateDirectory(absoluteAvatarFolderPath);
                //chuyen file vao thu muc
                model.ImageFileBase.SaveAs(Path.Combine(absoluteAvatarFolderPath, model.Name_Image));
                model.URL_Image = _bannerFolderPath + "/" + bannerCode + "/" + model.Name_Image;
                //model.URL_Image = OptimizeBanner(model.ImageFileBase);
                //model.Name_Image = Path.GetFileName(model.URL_Image);
            }

            var id = _bannerCache.Save(model);
            var response = CreateMessage($"Banner [{model.DescriptionBanner}]", EnumProcessType.Add, id > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }


        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _bannerCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>Banner [{model.DescriptionBanner}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(TU_BannerModel model)
        {
            var deleted = _bannerCache.Delete(model);
            var response = CreateMessage($"Banner [{model.DescriptionBanner}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _bannerCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });

            return PartialView("_Edit", model);
        }
        /// <summary>
        /// Validate hinh anh
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        string ValidateImgMess(string urlImg = null, HttpPostedFileBase file = null)
        {
            if (file != null)
            {
                if (file == null)
                {
                    return "Dữ liệu [Ảnh Banner] bắt buộc nhập";
                }
                else
                {
                    string listExtension = ".jpeg,.png,.gif,.jpg";
                    if (!listExtension.Contains(Path.GetExtension(file.FileName).ToLower()))
                    {
                        return "Dữ liệu [Ảnh Banner] không đúng định dạng";
                    }
                    else
                    {
                        return "";
                    }
                }
            }
            else
            {
                return urlImg == null ? "Dữ liệu [Ảnh Banner] bắt buộc nhập" : "";
            }
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(TU_BannerModel model)
        {
            string validateImgae = ValidateImgMess(model.URL_Image, model.ImageFileBase);
            if (!ModelState.IsValid || validateImgae.Length > 0)
            {
                if (validateImgae.Length > 0)
                {
                    ModelState.AddModelError("URL_Image", validateImgae);
                }
                return PartialView("_Banner", model);
            }
            //if (!ModelState.IsValid || model.ImageFileBase != null)
            //{
            //    if (model.ImageFileBase != null)
            //    {
            //        if (model.UploadExtensions.Contains(System.IO.Path.GetExtension(model.ImageFileBase.FileName).ToLower()) == false)
            //        {
            //            ModelState.AddModelError("URL_Image", "Tập tin không hợp lệ !");
            //            //return PartialView("_Banner", model);
            //        }
            //    }
            //    return PartialView("_Banner", model);
            //}

            model.UserName = User.UserName;
            var bannerCode = "Banner_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            //Thao tac xu ly save file
            if (model.ImageFileBase != null)
            {
                model.Name_Image = bannerCode + $"{Path.GetExtension(model.ImageFileBase.FileName)}";
                var absoluteAvatarFolderPath = HostingEnvironment.MapPath(_bannerFolderPath);
                absoluteAvatarFolderPath = Path.Combine(absoluteAvatarFolderPath, bannerCode);
                if (!Directory.Exists(absoluteAvatarFolderPath)) Directory.CreateDirectory(absoluteAvatarFolderPath);
                //chuyen file vao thu muc 
                model.ImageFileBase.SaveAs(Path.Combine(absoluteAvatarFolderPath, model.Name_Image));
                model.URL_Image = _bannerFolderPath + "/" + bannerCode + "/" + model.Name_Image;
                //model.URL_Image = OptimizeBanner(model.ImageFileBase);
                //model.Name_Image = Path.GetFileName(model.URL_Image);
            }
            var loaiVanBanId = _bannerCache.Save(model);

            var response = CreateMessage($"Banner [{model.DescriptionBanner}]", EnumProcessType.Edit, loaiVanBanId > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        /*
        /// <summary>
        /// Lưu hình đại diện và tối ưu dung lượng
        /// </summary>
        /// <param name="file">tập tin upload</param>
        /// <param name="pathURL">thư mục chứa</param>
        /// <returns>tên file</returns>
        [NonAction]
        string OptimizeBanner(HttpPostedFileBase file)
        {
            int defWidth = Int16.Parse(_bannerSetWidth);
            int defQuality = Int16.Parse(_bannerSetQuality);
            // tao ten file
            var bannerCode = "Banner_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string fileName = bannerCode + $"{Path.GetExtension(file.FileName)}";

            // tao thu muc moi neu chua co
            var absoluteAvatarFolderPath = HostingEnvironment.MapPath(_bannerFolderPath);
            absoluteAvatarFolderPath = Path.Combine(absoluteAvatarFolderPath, bannerCode);
            if (!Directory.Exists(absoluteAvatarFolderPath)) Directory.CreateDirectory(absoluteAvatarFolderPath);

            string imageUrl = _bannerFolderPath + "/" + bannerCode + "/" + fileName; //Path.Combine(_bannerFolderPath, bannerCode, fileName); 
            string absPath = HostingEnvironment.MapPath(imageUrl);
            file.SaveAs(absPath);
            try
            {
                if (GetFileSize(absPath) / 1024 > 100) // anh hon 50KB thi resize
                {
                    Image imgPhoto = Image.FromStream(file.InputStream);
                    int width = imgPhoto.Width;
                    int height = imgPhoto.Height;
                    if (width > defWidth)
                    {
                        width = defWidth;
                        height = Convert.ToInt16(1.00 * defWidth * height / width);
                    }
                    // tối ưu và chép đè
                    clsImageResize.Resize(absPath, width, height, defQuality); // chất lượng ảnh thumb = 80%
                }
            }
            catch
            {
                // giữ nguyên file cũ
            }
            return imageUrl;
        }


        long GetFileSize(string FilePath)
        {
            if (System.IO.File.Exists(FilePath))
            {
                return new FileInfo(FilePath).Length;
            }
            return 0;
        }
        */
    }
}