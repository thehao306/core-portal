using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System.IO;
using System.Linq;
using CenIT.CMS.Core.Helper;
using System.Web.Hosting;
using System.Configuration;
using TSFramework.App.Processors;
using CaptchaMvc.HtmlHelpers;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;
using Newtonsoft.Json;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class DangKyThamQuanController : AppController
    {
        private readonly DSVH_DangKyThamQuanCache _dktqCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly LCT_NgayKhoaDangKyCache _lctqCache;
        private readonly string _fileDangKyThamQuanFolderPath = ConfigurationManager.AppSettings["AppFileDangKyThamQuanFolder_Path"] ?? "/Contents/files/DangKyThamQuan";
        private readonly string _DangKyThamQuanTitle = AppProcessor.Messagor.GetMessage("DangKyThamQuan_Title");


        public DangKyThamQuanController()
        {
            PageKey = "dang-ky-tham-quan";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("CB64D58A-49E1-4267-866A-C284926143E9"),
                Guid.Parse("6DCA1718-4691-4ED8-8FCA-14D939F459F0")
            };
            _dktqCache = new DSVH_DangKyThamQuanCache();
            _sysConfigCache = new SysConfigCache();
            _lctqCache = new LCT_NgayKhoaDangKyCache();
        }

        #region Load tin tài chính
        public ActionResult Index(string cate = null)
        {
            //var search = new BaseSearchModel
            //{
            //    Search = null,
            //    Order = "4",
            //    OrderDir = "DESC",
            //    StartIndex = 0,
            //    PageSize = 10
            //};

            //int total;
            //var listNews = _dktqCache.Get(out total, culture, search);
            var model = new DSVH_DangKyThamQuanModel();
            // Lay DS dia diem tham quan tu SysConfig
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;

            if (!string.IsNullOrEmpty(config))
            {
                model.diaDiemThamQuanModels = JsonConvert
                    .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }
            return View("Index", model);
        }

        //[AjaxOnly]
        [HttpPost]
        //[ActionType(Type = EnumActionType.Add)]
        //[ValidateInput(false)]
        public ActionResult Add(DSVH_DangKyThamQuanModel model)
        {
            if (model.diaDiemThamQuanModels == null)
            {
                model.diaDiemThamQuanModels = new List<DiaDiemThamQuanModel>();
            }
            // Lay DS dia diem tham quan tu SysConfig
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;

            if (!string.IsNullOrEmpty(config))
            {
                model.diaDiemThamQuanModels = JsonConvert
                    .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }

            if (model.FileCongVan == null)
            {
                ModelState.AddModelError("UrlCongVan", "File công văn không được để trống");
            }
            if (!ModelState.IsValid)
            {
                return PartialView("_DangKyThamQuan", model);
            }
            if (!this.IsCaptchaValid(Lang.T("captcha_invalid")))
            {
                ModelState.AddModelError(
                    "CaptchaInputText",
                    Lang.T("captcha_invalid")
                );
                return PartialView("_DangKyThamQuan", model);
            }

            if (model.FileCongVan != null && model.FileCongVan.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf" };
                var extension = Path.GetExtension(model.FileCongVan.FileName).ToLower();

                // Check đuôi file
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new
                    {
                        status = false,
                        message = "Chỉ cho phép upload file PDF"
                    }, JsonRequestBehavior.AllowGet);
                }

                var fileName = NormalizeFileNameHelper.NormalizeFileName(model.FileCongVan.FileName);

                // Lấy đường dẫn vật lý
                var absoluteFolderPath = HostingEnvironment.MapPath(_fileDangKyThamQuanFolderPath);
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // Lưu file
                var fullPath = Path.Combine(absoluteFolderPath, fileName);
                model.FileCongVan.SaveAs(fullPath);

                // Gán URL để lưu DB
                model.UrlCongVan = $"{_fileDangKyThamQuanFolderPath}/{fileName}"; 
            }
    
                string response;

            var result = _dktqCache.Save(model, model.TenNguoiLienHe);

            if (result == 0)
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
            {
                if (!string.IsNullOrEmpty(model.DiemThamQuanIDs)
                && model.diaDiemThamQuanModels != null)
                {
                    var ids = model.DiemThamQuanIDs.Split(';');

                    var names = new List<string>();

                    foreach (var d in ids)
                    {
                        int idDiaDiem;

                        if (int.TryParse(d, out idDiaDiem))
                        {
                            var item = model.diaDiemThamQuanModels
                                .FirstOrDefault(x => x.ID == idDiaDiem);

                            if (item != null)
                                names.Add(item.Ten);
                        }
                    }

                    model.DiaDiemThamQuanTexts = string.Join(", ", names);
                }

                model.title = "Đăng ký tham quan";
                            model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                            // lấy mail quản trị viên
                            var mailSupport = _sysConfigCache.GetViaKey("Email_Support");
                            var mailCredential = ConfigurationManager.AppSettings["Email_UserCredential"];
                            string mailTo = (mailSupport != null ? mailSupport.ConfigValue : mailCredential?.ToString());
                            var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                                HostingEnvironment.MapPath(@"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateDangKyThamQuan.cshtml"), model);

                            AppProcessor.Mailer.PushEmail(new List<MailModel> {
                                new MailModel
                                {
                                    Subject = "Đăng ký tham quan",
                                    To = new List<string> { mailTo },
                                    Body = mailBodyHtml,
                                    IsBodyHtml = true,
                                    DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                                    DicImgs = new Dictionary<string, byte[]>
                                    {
                                        //{
                                        //    "LogoVNPT", System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_VNPT_Path"])}")
                                        //},
                                        {
                                            "LogoApp", System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                                            //new WebClient().DownloadData(ConfigurationManager.AppSettings["Logo_App_Path"])
                                        }
                                    }
                                }
            });
                response = CreateMessage($"{_DangKyThamQuanTitle} [{model.TenTruong}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            }    
                
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult GetSoLuongDaDangKy(DateTime NgayDangKy)
        {
            var dataNgayKhoa = _lctqCache.GetByNgay(NgayDangKy);
            List<int> blockedIds = new List<int>();

            if (dataNgayKhoa != null)
            {
                if (string.IsNullOrWhiteSpace(dataNgayKhoa.DiaDiemBiKhoaIDs))
                {
                    return Json(new { status = false, message = "Ngày này đã bị khóa toàn bộ, không thể đăng ký." }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    blockedIds = dataNgayKhoa.DiaDiemBiKhoaIDs
                                             .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(x => Convert.ToInt32(x.Trim()))
                                             .ToList();
                    var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;
                    List<DiaDiemThamQuanModel> diaDiemThamQuans = new List<DiaDiemThamQuanModel>();
                    if (!string.IsNullOrEmpty(config))
                    {
                        diaDiemThamQuans = JsonConvert
                            .DeserializeObject<List<DiaDiemThamQuanModel>>(config);
                    }
                    if (blockedIds.Count == diaDiemThamQuans.Count)
                    {
                        return Json(new { status = false, message = "Ngày này đã bị khóa toàn bộ, không thể đăng ký." }, JsonRequestBehavior.AllowGet);
                    }
                }
            }

            var data = _dktqCache.GetSoLuongDaDangKy(NgayDangKy);

            return Json(new { status = true, data = data, blockedIds = blockedIds }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        ///  Lấy danh sách đặt lịch
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetDSByMonthAndYear(int month, int year)
        {

            var data = _dktqCache.GetDSByMonthAndYear(month, year);

            var dataNgayKhoa = _lctqCache.GetByMonthAndYear(month, year);

            var result = Json(
                new { data, dataNgayKhoa },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        ///  Lấy chi tiết danh sách đặt lịch
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Detail(int id)
        {
            var data = _dktqCache.GetById(id);
            if (data == null)
                return Json(new { status = false });

            var config = new SysConfigCache()
                .GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")
                ?.ConfigValue;

            if (!string.IsNullOrEmpty(config))
            {
                data.diaDiemThamQuanModels =
                    JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config)
                    ?? new List<DiaDiemThamQuanModel>();
            }

            if (!string.IsNullOrEmpty(data.DiemThamQuanIDs)
                && data.diaDiemThamQuanModels != null)
            {
                var ids = data.DiemThamQuanIDs.Split(';');

                var names = new List<string>();

                foreach (var d in ids)
                {
                    int idDiaDiem;

                    if (int.TryParse(d, out idDiaDiem))
                    {
                        var item = data.diaDiemThamQuanModels
                            .FirstOrDefault(x => x.ID == idDiaDiem);

                        if (item != null)
                            names.Add(item.Ten);
                    }
                }

                data.DiaDiemThamQuanTexts = string.Join(", ", names);
            }

            return PartialView("_Detail", data);
        }
        /// <summary>
        /// Sinh captcha
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult RefreshCaptcha()
        {
            //this.GenerateCaptchaValue(2);
            return PartialView("_CaptchaPartial");
        }
        #endregion
    }
}
