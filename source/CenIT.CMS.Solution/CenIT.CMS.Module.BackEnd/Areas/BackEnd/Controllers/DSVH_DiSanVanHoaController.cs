using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.TheLoaiTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using HtmlAgilityPack;
using ImageProcessor;
using Newtonsoft.Json;
using Syncfusion.DocIO.DLS;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Threading;
using System.Web.Hosting;
using System.Web;
using TSFramework.Core.Providers;
using TSFramework.Core.Utils;
using System.Net.Http;
using System.Drawing;
using TSFramework.Core.Members.Job;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System.Globalization;
using CenIT.CMS.Core.Helper;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class DSVH_DiSanVanHoaController : AppController
    {
        private readonly string _funcName = AppProcessor.Messagor.GetMessage("Title_DiSanVanHoa");
        private readonly int _newsShareFBWidth = int.Parse(ConfigurationManager.AppSettings["Image_ShareFB_Width"]);
        private readonly int _newsTinNoiBatWidth = int.Parse(ConfigurationManager.AppSettings["Image_TinNoiBat_Width"]);
        private readonly int _newsThumbWidth = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_Width"]);
        private readonly int _newsThumbQuality = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_Quality"]);
        private readonly int _newsThumbMaxSize = int.Parse(ConfigurationManager.AppSettings["Image_Thumb_MaxSize"]);
        private readonly string _extensionAudio = (ConfigurationManager.AppSettings["ExtensionAudio"] ?? ".mp4").ToLower();
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.ashx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "");
        private readonly string _newsFolderPath = ConfigurationManager.AppSettings["Image_Dsvh_Path"];
        private readonly string _newsFolderDocsPath = ConfigurationManager.AppSettings["Document_Dsvh_Path"];
        private readonly string _newsFolderRecordsPath = ConfigurationManager.AppSettings["Record_Dsvh_Path"];
        private readonly DSVH_DiSanVanHoaCache _dsvhCache;
        private readonly QTTBQuanLyTagCache _quanLyTagCache;
        private readonly QTTBChuyenMucCache _chuyenMucCache;
        private readonly TheLoaiTinBaiCache _theLoaiCache;
        private readonly QTTBMucLucCache _mucLucCache;
        private readonly SysUserCache _userCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly QTTBNewsRelatedCache _newsRelatedCache;
        private readonly NewsLog _saveLog;
        private readonly Cate_CapDiTichCache _cate_capDiTichCache;
        private readonly Cate_DiaBanCache _cate_daiaBanCache;
        private readonly Cate_LoaiHinhDiTichCache _cate_LoaiHinhDiTichCache;

        public DSVH_DiSanVanHoaController()
        {
            _dsvhCache = new DSVH_DiSanVanHoaCache();
            _chuyenMucCache = new QTTBChuyenMucCache();
            _quanLyTagCache = new QTTBQuanLyTagCache();
            _theLoaiCache = new TheLoaiTinBaiCache();
            _mucLucCache = new QTTBMucLucCache();
            _userCache = new SysUserCache();
            _sysConfigCache = new SysConfigCache();
            _newsRelatedCache = new QTTBNewsRelatedCache();
            _saveLog = new NewsLog();
            _cate_capDiTichCache = new Cate_CapDiTichCache();
            _cate_daiaBanCache = new Cate_DiaBanCache();
            _cate_LoaiHinhDiTichCache = new Cate_LoaiHinhDiTichCache();
        }

        #region Danh sách bài viết

        // GET: BackEnd/ManagerNews
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            var searchModel = new DSVH_DiSanVanHoaSearchModel
            {
                ListCapDiTichs = _cate_capDiTichCache.GetAll().Where(x => x.SuDung == true).ToList(),
                ListDiaBans = _cate_daiaBanCache.GetAll().Where(x => x.HienThi == true).ToList(),
                ListLoaiDiTichs = _cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList()
            };
            var currentUser = _userCache.GetByUserName(User.UserName);
            ViewBag.UserID = currentUser.UserId;
            return View(searchModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(DSVH_DiSanVanHoaSearchModel DSVH_DiSanVanHoaSearchModel)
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
            var data = _dsvhCache.Get(out total, dataSearch, DSVH_DiSanVanHoaSearchModel);
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        #endregion

        #region Xem trước bài viết trên Modal

        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Detail(int id)
        {
            var model = _dsvhCache.GetById(id);

            // lấy ds tag
            var listTagSendToView = new List<string>();
            if (model.Tags != "")
            {
                //var listTag = model.Tags.Split(',');  // now you have an array of 3 strings
                string[] listTag = model.Tags.Split(','); //xong ta có 1 mảng gồm 14 giá trị

                var allTag = _quanLyTagCache.GetAll();

                foreach (var tag in allTag)
                {
                    if (listTag.Contains(tag.Tags_ID.ToString()))
                    {
                        listTagSendToView.Add(tag.TagsName);
                    }
                }
            }
            model.SelectedTagIds = listTagSendToView;

            // lay ds muc luc
            model.ListMucLucs = _mucLucCache.GetMenuMucLucByUniqueKey(model.UniqueKey);

            if (!string.IsNullOrEmpty(model.LoaiDiSanVH_IDs))
            {
                var listLHDT = _cate_LoaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();
                var filterList = new List<Cate_LoaiHinhDiTichModel>();
                string[] listSpltLHDT = model.LoaiDiSanVH_IDs.Split(',');

                foreach (var lhdt in listLHDT)
                {
                    if (listSpltLHDT.Contains(lhdt.LoaiDiSanVH_ID.ToString()))
                    {
                        filterList.Add(lhdt);
                    }
                }

                model.ListLoaiDiTichs = filterList;
            }

            if (!string.IsNullOrEmpty(model.DiaBan_IDs))
            {
                var listDB = _cate_daiaBanCache.GetAll().Where(x => x.HienThi == true).ToList();
                var filterList = new List<Cate_DiaBanModel>();
                string[] listSpltDB = model.LoaiDiSanVH_IDs.Split(';');

                foreach (var db in listDB)
                {
                    if (listSpltDB.Contains(db.DiaBan_ID.ToString()))
                    {
                        filterList.Add(db);
                    }
                }

                model.ListDiaBans = filterList;
            }

            // kiem tra bai viet do co audio chua
            string hasRecord = "";
            var hostRercodsPath = HostingEnvironment.MapPath(_newsFolderRecordsPath);
            var fileRercod = Path.Combine(hostRercodsPath, model.UniqueKey + ".mp3");
            if (System.IO.File.Exists(fileRercod))
            {
                hasRecord = Path.Combine(_newsFolderRecordsPath, model.UniqueKey + ".mp3");
            }
            ViewBag.HasRecord = hasRecord;

            if (!String.IsNullOrEmpty(model.ImageUrl))
            {
                var pathNoiBat = model.ImageUrl.Replace(Path.GetFileName(model.ImageUrl), "400_" + Path.GetFileName(model.ImageUrl));
                if (System.IO.File.Exists(HostingEnvironment.MapPath(pathNoiBat)))
                {
                    model.ImageUrl = pathNoiBat;
                }
            }
            return PartialView("_Detail", model);
        }

        #endregion 

        #region Lưu bài viết

        [AjaxOnly]
        [HttpPost]
        [ValidateInput(false)]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Save(DSVH_DiSanVanHoaModel obj)
        {
            string response;
            //check cac du lieu bat buoc
            if (Validate(obj) == false)
            {
                if (obj.ID != 0) _saveLog.AddLog(obj.ID, 2, 0, User.UserName);
                response = CreateMessage($"{_funcName}", EnumProcessType.Add, EnumMsgIcon.Error);
                return Json(new { status = false, message = response });
            }

            obj.CreateID = User.UserId;

            if (string.IsNullOrEmpty(obj.UniqueKey))
            {
                // tao uniquekey cho nhung tin bai chua co 
                obj.UniqueKey = EString.RandomStringNumber(10) + DateTime.Now.ToUniversalTime().ToString("MMddyyyyhhmmssffftt");
            }

            // Lưu ảnh đại diện và ảnh chia sẻ FB, resize kích thưóc ảnh
            //if (obj.ImageFileBase != null) obj.ImageUrl = SaveNewsImage(obj.ImageFileBase, obj.ToiUuAnhDaiDien);
            if (obj.ImageFileBase != null)
            {
                obj.ImageUrl = SaveNewsImage(obj.ImageFileBase);
            }
            else
            {
                obj.ImageUrl = String.IsNullOrEmpty(obj.ImageUrl) ? "" : ToiUuAnhDaiDien(obj.ImageUrl);
            }
            if (obj.ImageFbFileBase != null)
            {
                obj.ImageFbUrl = SaveFaceImage(obj.ImageFbFileBase);
            }
            else
            {
                obj.ImageFbUrl = String.IsNullOrEmpty(obj.ImageFbUrl) ? "" : ToiUuAnhFace(obj.ImageFbUrl);
            }
            //obj.ImageUrl = ToiUuAnhDaiDien(obj.ImageUrl);
            //if (obj.ImageFileBase == null)
            //{
            //    if ((obj.ToiUuAnhDaiDien == true) && (!String.IsNullOrEmpty(obj.ImageUrl)))
            //    {
            //        obj.ImageUrl = ToiUuAnhDaiDien(obj.ImageUrl);
            //    }
            //}
            //if (obj.ToiUuAnhDaiDien)
            //{
            //    if (!string.IsNullOrEmpty(obj.ImageUrl)) obj.ImageUrl = Resize(obj.ImageUrl);
            //}
            //if (!string.IsNullOrEmpty(obj.ImageFbUrl)) obj.ImageFbUrl = Resize(obj.ImageFbUrl);
            // Luu file PDF
            if (obj.FileDinhKem != null && obj.FileDinhKem.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf" };
                var extension = Path.GetExtension(obj.FileDinhKem.FileName).ToLower();

                // Check đuôi file
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new
                    {
                        status = false,
                        message = "Chỉ cho phép upload file PDF"
                    }, JsonRequestBehavior.AllowGet);
                }

                var fileName = NormalizeFileNameHelper.NormalizeFileName(obj.FileDinhKem.FileName);

                // Lấy đường dẫn vật lý
                var absoluteFolderPath = HostingEnvironment.MapPath(_newsFolderPath);
                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // ===== XOÁ FILE CŨ (NẾU CÓ) =====
                if (!string.IsNullOrEmpty(obj.FileAttach))
                {
                    var oldFilePath = HostingEnvironment.MapPath(obj.FileAttach);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Lưu file
                var fullPath = Path.Combine(absoluteFolderPath, fileName);
                obj.FileDinhKem.SaveAs(fullPath);



                // Gán URL để lưu DB
                obj.FileAttach = $"{_newsFolderPath}/{fileName}";
            }
            // Chuyển đổi dữ liệu tags
            var lsTags = new List<TagsType>();
            if (obj.SelectedTagIds != null)
            {
                var tagsdata = obj.SelectedTagIds.Count;
                if (tagsdata > 0)
                {
                    foreach (string tagID in obj.SelectedTagIds)
                    {
                        TagsType tag = new TagsType
                        {
                            Tags_ID = int.Parse(tagID),
                            News_ID = int.Parse(tagID)
                        };
                        lsTags.Add(tag);
                    }
                }
            }
            var dtTags = ModelProvider.ToDataTable(lsTags);

            // tao muc luc
            TaoMucLuc(obj.Content, obj.UniqueKey);

            // nếu người có quyền duyệt nhấn lưu thì nó sẽ tự duyệt 
            obj.StatusType = AppProcessor.Author.IsAllow(User.UserName, "BackEnd", "DangTinKhongCanKiemDuyet", "Add") ? 1 : 0;

            // xử lý các ảnh kéo thả ở web ngoài (nếu có)
            if (!string.IsNullOrEmpty(obj.Content))
            {
                var keyImageInContent = _sysConfigCache.GetViaKey("w_image_in_content").ConfigValue;
                obj.Content = XuLyUrlAnh(obj.Content, keyImageInContent, null);
            }

            if (obj.AudioFileBaseTMDSVH != null)
            {
                DateTime now = DateTime.Now;
                string dateString = now.ToString("ddMMyyyyHHmmss", CultureInfo.InvariantCulture);
                // xóa video cũ
                if (System.IO.File.Exists(HostingEnvironment.MapPath(_newsFolderRecordsPath + "/" + dateString + "-" + obj.FileAudioTMDSVH)))
                {
                    try
                    {
                        System.IO.File.Delete(HostingEnvironment.MapPath(_newsFolderRecordsPath + "/" + dateString + "-" + obj.FileAudioTMDSVH));
                    }
                    catch (Exception ex)
                    {
                        string msgEx = ex.Message;
                    }
                }
                obj.FileAudioTMDSVH = dateString + "-" + obj.AudioFileBaseTMDSVH.FileName;
                obj.AudioFileBaseTMDSVH.SaveAs(HostingEnvironment.MapPath(_newsFolderRecordsPath + "/" + dateString + "-" + obj.AudioFileBaseTMDSVH.FileName));
                /*
                // code cũ
                // tạo các frame từ video
                this.CreateFrames(model.PathURL + "/" + model.FileName, _thumbNumber);
                // lấy frame đầu tiên làm ảnh đại diện
                model.ListFrame = this.LoadListFrame(model.PathURL);
                model.ThumbVideo = model.ListFrame.FirstOrDefault(fme => fme.FileName.StartsWith("fmeThumb_")).FileName;
                */
            }

            if (obj.AudioFileBaseTMDT != null)
            {
                // xóa video cũ
                if (System.IO.File.Exists(HostingEnvironment.MapPath(_newsFolderRecordsPath + "/" + obj.FileAudioTMDiTich)))
                {
                    try
                    {
                        System.IO.File.Delete(HostingEnvironment.MapPath(_newsFolderRecordsPath + "/" + obj.FileAudioTMDiTich));
                    }
                    catch (Exception ex)
                    {
                        string msgEx = ex.Message;
                    }
                }
                obj.FileAudioTMDiTich = obj.AudioFileBaseTMDT.FileName;
                obj.AudioFileBaseTMDT.SaveAs(HostingEnvironment.MapPath(_newsFolderRecordsPath + "/" + obj.FileAudioTMDiTich));
                /*
                // code cũ
                // tạo các frame từ video
                this.CreateFrames(model.PathURL + "/" + model.FileName, _thumbNumber);
                // lấy frame đầu tiên làm ảnh đại diện
                model.ListFrame = this.LoadListFrame(model.PathURL);
                model.ThumbVideo = model.ListFrame.FirstOrDefault(fme => fme.FileName.StartsWith("fmeThumb_")).FileName;
                */
            }

            var newsID = _dsvhCache.Save(obj, dtTags);
            var data = newsID;
            var dataHeadline = EString.ConvertToUnSign(obj.Headline.Replace(" ", "-"));
            var dataImg = obj.ImageUrl;
            var dataFbImg = obj.ImageFbUrl;
            var dataContent = obj.Content;
            if (newsID > obj.ID)     // them moi
            {
                _saveLog.AddLog(newsID, 1, data, User.UserName);
                response = CreateMessage($"{_funcName}", EnumProcessType.Add, EnumMsgIcon.Success);
                return Json(new { status = true, message = response, data, dataHeadline, dataImg, dataFbImg, dataContent });
            }
            if (newsID == obj.ID)   // cap nhat
            {
                _saveLog.AddLog(newsID, 2, data, User.UserName);
                response = CreateMessage($"{_funcName}", EnumProcessType.Edit, EnumMsgIcon.Success);
                return Json(new { status = true, message = response, data, dataHeadline, dataImg, dataFbImg, dataContent });
            }
            // loi
            _saveLog.AddLog(newsID, 2, data, User.UserName);
            response = CreateMessage($"Thao tác thất bại", EnumProcessType.NonFormat, EnumMsgIcon.Error);
            return Json(new { status = false, message = response, data, dataHeadline, dataImg, dataFbImg });
        }

        /// <summary>
        /// Kiểm tra dữ liệu đầu vào khi thêm/sửa tin bài 
        /// </summary>
        /// <param name="DSVH_DiSanVanHoaModel"></param>
        /// <returns></returns>
        bool Validate(DSVH_DiSanVanHoaModel model)
        {
            var fileExtensionTMDSVH = model.AudioFileBaseTMDSVH != null ?  (Path.GetExtension(model.AudioFileBaseTMDSVH.FileName) ?? "").ToLower() : "";
            var fileExtensionTMDT = model.AudioFileBaseTMDT != null ? (Path.GetExtension(model.AudioFileBaseTMDT.FileName) ?? "").ToLower() : "";
            if (string.IsNullOrEmpty(model.LoaiDiSanVH_IDs))
            {
                return false;
            }
            if (model.CapDiTich_ID == 0)
            {
                return false;
            }
            if (string.IsNullOrEmpty(model.DiaBan_IDs))
            {
                return false;
            }
            if (string.IsNullOrEmpty(model.Headline))
            {
                return false;
            }
            if (model.AudioFileBaseTMDSVH != null && model.IsSaveLocalTMDSVH && (string.IsNullOrEmpty(fileExtensionTMDSVH) || _extensionAudio.Contains(fileExtensionTMDSVH) == false || _extensionRejects.Contains(fileExtensionTMDSVH)))
            {
                return false;
            }

            if (model.AudioFileBaseTMDT != null && model.IsSaveLocalTMDT && (string.IsNullOrEmpty(fileExtensionTMDT) || _extensionAudio.Contains(fileExtensionTMDT) == false || _extensionRejects.Contains(fileExtensionTMDT)))
            {
                return false;
            }

            return true;
        }

        #region Optimize Hình đại diện và hình share trong Tạo Tin Bài

        /*
        /// <summary>
        /// Resize and save Return Src
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        string Resize(string path)
        {
            string pathImg = HostingEnvironment.MapPath(path);
            // trường hợp máy ko tìm thấy ảnh gốc thì ko resize nữa
            if (!System.IO.File.Exists(pathImg))
            {
                return path;
            }

            Image imgPhoto = Image.FromFile(pathImg);
            Bitmap bmp = new Bitmap(imgPhoto);
            // giảm kích thước ảnh thumb
            if (bmp.Width > _newsThumbWidth)
            {
                // RESIZE 
                var height = _newsThumbWidth * bmp.Height / bmp.Width;
                var size = new Size(_newsThumbWidth, height);
                bmp = new Bitmap(bmp, size);
                // SAVE 
                string tenFileMoi = Path.GetFileNameWithoutExtension(path) + "_thumb" + Path.GetExtension(path).ToLower();
                bmp.Save(HostingEnvironment.MapPath(tenFileMoi));
                // giải phóng dung lượng
                bmp.Dispose();
                imgPhoto.Dispose();
                return tenFileMoi;
            }
            else
            {
                // giải phóng dung lượng
                bmp.Dispose();
                imgPhoto.Dispose();
                return path;
            }
        }
        */

        #endregion

        #region Tạo mục lục theo thẻ h1 -> h5

        /// <summary>
        /// Tạo mục lục theo thẻ h1 -> h5
        /// </summary>
        /// <param name="html"></param>
        /// <param name="UniqueKey"></param>
        private void TaoMucLuc(string html, string uniqueKey)
        {
            // xóa mục mục
            _mucLucCache.Delete(new QTTBMucLucModel { UniqueKey = uniqueKey });

            // nếu tin bài có nội dung thì tạo Mục lục
            if (!string.IsNullOrEmpty(html))
            {
                var listNode = new List<string>();
                HtmlDocument htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(html);
                HtmlNodeCollection nodes = htmlDoc.DocumentNode.ChildNodes;
                foreach (HtmlNode node in nodes)
                {
                    if (node.Name.ToLower() == "h1" || node.Name.ToLower() == "h2" || node.Name.ToLower() == "h3" || node.Name.ToLower() == "h4" || node.Name.ToLower() == "h5")
                    {
                        listNode.Add(node.Name);
                        var ml = new QTTBMucLucModel
                        {
                            UniqueKey = uniqueKey,
                            MaMucLuc = node.Name,
                            TenMucLuc = HTMLDecoder(node.InnerText),
                            MucLuc_Cha_ID = 0
                        };
                        if (ml.TenMucLuc.Trim().Length > 0)
                        {
                            _mucLucCache.Save(ml);
                        }
                    }
                }
            }
        }

        #endregion

        #endregion


        #region Chức năng lấy tin bài

        List<string> DSTrangWebLayTinBai()
        {
            var strGetNewsOfWebsite = _sysConfigCache.GetViaKey("GetNewsOfWebsite").ConfigValue;
            var dsPhuongThuc = strGetNewsOfWebsite.Split(',');
            var returnList = new List<string>();
            foreach (var d in dsPhuongThuc)
            {
                returnList.Add(d.Trim());
            }
            return returnList;
        }

        /// <summary>
        /// Hiện popup lấy tin bài
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult LayTinBai()
        {
            var model = new QTTBLayTinBaiMdoel();
            model.PhuongThucLayTinBais = DSTrangWebLayTinBai();
            model.PhuongThucLayTinBai = DSTrangWebLayTinBai()[0];
            return PartialView("_LayTinBai", model);
        }

        /// <summary>
        /// Lấy tin bài
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult LayTinBai(QTTBLayTinBaiMdoel model)
        {
            string response;
            var data = new DSVH_DiSanVanHoaModel();
            if (model.PhuongThucLayTinBai != "w_") // --> lấy theo link nhập vào
            {
                try
                {
                    if (string.IsNullOrEmpty(model.urlTinBai))
                    {
                        response = CreateMessage("[Đường link] không được để trống", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                        return Json(new { status = false, message = response }, JsonRequestBehavior.AllowGet);
                    }
                    model.urlTinBai = model.urlTinBai.Trim();
                    data = LoadData(model.urlTinBai, model.PhuongThucLayTinBai);
                }
                catch
                {
                    response = CreateMessage("Không tìm thấy bài viết từ đường link", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    return Json(new { status = false, message = response }, JsonRequestBehavior.AllowGet);
                }
            }
            else // model.PhuongThucLayTinBai == "w_" --> lấy theo tập tin word
            {
                if (model.fileName == null)
                {
                    response = CreateMessage("[Tập tin Word] không được để trống", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    return Json(new { status = false, message = response }, JsonRequestBehavior.AllowGet);
                }
                if (Request.Files != null && Request.Files.Count > 0)
                {
                    HttpPostedFileBase file = Request.Files[0];
                    if (Path.GetExtension(file.FileName).ToLower() == ".doc" || Path.GetExtension(file.FileName).ToLower() == ".docx")
                    {
                        // lưu file vào /Contents/docs/news/
                        var tenFile = EString.RandomStringNumber(10) + $"_{file.FileName}";
                        var duongDan = HostingEnvironment.MapPath(_newsFolderDocsPath);
                        file.SaveAs(Path.Combine(duongDan, tenFile));

                        //var fullPath = duongDan + tenFile;
                        var fullPath = Server.MapPath(_newsFolderDocsPath + tenFile);
                        data = GetDataFromWord(fullPath);
                    }
                    else
                    {
                        // valid file
                        response = CreateMessage("[Tập tin Word] không đúng định dạng", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                        return Json(new { status = false, message = response }, JsonRequestBehavior.AllowGet);
                    }
                }
            }

            // kiểm tra
            if (string.IsNullOrEmpty(data.Headline) && string.IsNullOrEmpty(data.Content))
            {
                response = CreateMessage("Lấy dữ liệu thất bại, hãy kiểm tra lại cấu hình", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return Json(new { status = false, message = response }, JsonRequestBehavior.AllowGet);
            }
            response = CreateMessage("Lấy dữ liệu thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success);
            return Json(new { status = true, message = response, data }, JsonRequestBehavior.AllowGet);
        }

        #region Lấy tin bài - Xử lý nội dung từ Url

        /// <summary>
        /// Load trang web từ đường link trang báo khánh hòa
        /// </summary>
        /// <param name="Url"></param>
        /// <returns></returns>
        private string ConvertToHtml(string Url)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            WebRequest req = WebRequest.Create(Url);
            req.Method = "GET";

            string source;
            using (StreamReader reader = new StreamReader(req.GetResponse().GetResponseStream()))
            {
                source = reader.ReadToEnd();
            }
            return source;
        }

        /*
        private string ConvertToHtml2(string Url)
        {
            string htmlCode = "";
            try
            {
                using (WebClient client = new WebClient())
                {
                    htmlCode = client.DownloadString("http://somesite.com/default.html");
                }
                return htmlCode;
            }
            catch
            {
                return htmlCode;
            }
        }
        private string ConvertToHtml3(string Url)
        {
            string htmlCode = "";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream receiveStream = response.GetResponseStream();
                    StreamReader readStream = null;
                    if (String.IsNullOrWhiteSpace(response.CharacterSet))
                        readStream = new StreamReader(receiveStream);
                    else
                        readStream = new StreamReader(receiveStream,
                            Encoding.GetEncoding(response.CharacterSet));
                    htmlCode = readStream.ReadToEnd();
                    response.Close();
                    readStream.Close();
                }
                return htmlCode;
            }
            catch
            {
                return htmlCode;
            }
        }
        */

        /// <summary>
        /// Lấy dữ liệu trả về dạng DSVH_DiSanVanHoaModel từ chuỗi Html 
        /// </summary>
        /// <param name="htmlCode"></param>
        /// <returns></returns>
        private DSVH_DiSanVanHoaModel LoadData(string urlBaiViet, string phuongThucLayTinBai)
        {
            // chuyển đổi bài viết từ Url tin bài
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string domainString = getDomainFromUrl(urlBaiViet);
            var htmlCode = ConvertToHtml(urlBaiViet);
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlCode);

            var OutputModel = new DSVH_DiSanVanHoaModel();

            switch (phuongThucLayTinBai)
            {
                case "nhandan.vn":
                    OutputModel = LoadModelFromNhanDanVN(doc);
                    break;
                case "vietnamnet.vn":
                    OutputModel = LoadModelFromVietNamNetVn(doc);
                    break;
                case "tuyengiaokhanhhoa.vn":
                    OutputModel = LoadModelFromTuyenGiaoKhanhHoa(doc);
                    break;
                default:
                    // anh dai dien tin bai
                    try
                    {
                        string imageKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_image").ConfigValue;
                        //string image = doc.DocumentNode.SelectSingleNode("//meta[@property='og:image']").Attributes["content"].Value; // fix cứng nhưng cũng xài tốt
                        string image = doc.DocumentNode.SelectSingleNode(imageKey).Attributes["content"].Value;
                        image = Regex.Replace(image, @"\t|\n|\r", "");
                        image = IsValidUrl(image) ? image : domainString + image;   // nếu đường link ảnh chưa có domain thì gắn thêm vô để tải 
                        string absoluteAlbumFolderPath = CreateFolder();            // tạo thư mục chứa ảnh 
                        string urlAnh = FormatUrlImage(image);
                        string filename = Path.GetFileName(urlAnh);                  // tên file ảnh 
                        if (filename.Contains('%') || filename.Contains(' '))
                        {
                            filename = string.Format(@"{0}", Guid.NewGuid()) + Path.GetExtension(urlAnh);
                        }
                        string pathFile = absoluteAlbumFolderPath + "/" + filename;   // đường dẫn đầy đủ để lưu
                        WebClient downloader = new WebClient();
                        downloader.DownloadFile(urlAnh, pathFile);
                        OutputModel.ImageUrl = _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + filename;  // Output scr ảnh
                    }
                    catch
                    {
                        OutputModel.ImageUrl = "";
                    }

                    // noi dung tin bai
                    try
                    {
                        string contentKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_content").ConfigValue;
                        string content = doc.DocumentNode.SelectSingleNode(contentKey).InnerHtml;
                        // xu ly cac anh ben trong noi dung
                        string imageInContentKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_image_in_content").ConfigValue;
                        content = XuLyUrlNhieuAnh(content, imageInContentKey, urlBaiViet);
                        OutputModel.Content = HTMLDecoder(content);
                    }
                    catch
                    {
                        OutputModel.Content = "";
                    }
                    break;
            }

            // tieu de tin bai
            try
            {
                string headlineKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_headline").ConfigValue;
                string headline = doc.DocumentNode.SelectSingleNode(headlineKey).InnerText;
                OutputModel.Headline = HTMLDecoder(headline).Trim();
                //OutputModel.Headline = doc.DocumentNode.SelectSingleNode("//meta[@property='og:title']").Attributes["content"].Value;
                //OutputModel.Headline = doc.DocumentNode.SelectSingleNode("//head//title").InnerText;
            }
            catch
            {
                OutputModel.Headline = "";
                if (phuongThucLayTinBai == "nhandan.vn")
                {
                    try
                    {
                        string headlineKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_headline").ConfigValue;
                        string headline = doc.DocumentNode.SelectSingleNode("//h1[@class='article__title cms-title ']").InnerText;
                        OutputModel.Headline = HTMLDecoder(headline).Trim();
                    }
                    catch
                    {
                        OutputModel.Headline = "";
                    }
                }
            }

            // trich dan tin bai
            try
            {
                string descriptionKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_description").ConfigValue;
                string description = doc.DocumentNode.SelectSingleNode(descriptionKey).Attributes["content"].Value;
                OutputModel.Description = HTMLDecoder(description).Trim();
                //OutputModel.Description = doc.DocumentNode.SelectSingleNode("//meta[@property='og:description']").Attributes["content"].Value;
            }
            catch
            {
                OutputModel.Description = "";
            }

            OutputModel.Content = SetSizeImageInContent(OutputModel.Content);
            OutputModel.Content = XoaCacThanhPhanDuThua(OutputModel.Content, phuongThucLayTinBai);

            return OutputModel;
        }

        //private List<string> KeyDelete(string phuongThucLayTinBai)
        //{
        //    var listOut = new List<string>();
        //    try
        //    {
        //        string removeKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_remove").ConfigValue;
        //        var removeKeyArr = removeKey.Split(',');
        //        foreach(var key in removeKeyArr)
        //        {
        //            listOut.Add(key.Trim());
        //        }
        //    }
        //    catch
        //    {
        //    }
        //    return listOut;
        //}

        #endregion

        #region Lấy tin bài - Xử lý nội dung trong file Word

        /// <summary>
        /// Xử lý nội dung trong file Word và trả về dữ liệu dạng DSVH_DiSanVanHoaModel 
        /// </summary>
        /// <param name="pathFile"></param>
        /// <returns></returns>
        public DSVH_DiSanVanHoaModel GetDataFromWord(string pathFile)
        {
            var DSVH_DiSanVanHoaModel = new DSVH_DiSanVanHoaModel();
            // GetKey 
            var key_Content = _sysConfigCache.GetViaKey("w_content").ConfigValue;
            var key_Headline = _sysConfigCache.GetViaKey("w_headline").ConfigValue;
            var key_Imgae = _sysConfigCache.GetViaKey("w_imgae").ConfigValue;
            var key_ImgaeInContent = _sysConfigCache.GetViaKey("w_image_in_content").ConfigValue;
            var key_Description = _sysConfigCache.GetViaKey("w_description").ConfigValue;
            // -------------------------------------

            string htmlStringText = String.Empty;
            string imageUrl = "";
            var document = new WordDocument(pathFile);

            document.SaveOptions.HtmlExportCssStyleSheetType = CssStyleSheetType.Inline;
            MemoryStream ms = new MemoryStream();
            document.Save(ms, Syncfusion.DocIO.FormatType.Html);
            document.Close();
            ms.Position = 0;
            StreamReader reader = new StreamReader(ms);
            htmlStringText = reader.ReadToEnd();
            ms.Dispose();
            reader.Dispose();

            if (htmlStringText == "" || htmlStringText == null)
            {
                return DSVH_DiSanVanHoaModel;
            }

            // Lấy phần nội dung tin bài
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlStringText);

            // lấy các ảnh base64 từ file word
            int countImg = CountImage(doc.DocumentNode.SelectSingleNode(key_Content).InnerHtml);
            if (countImg > 0)
            {
                for (int i = 1; i <= countImg; i++)
                {
                    string keyImage = String.Format(key_ImgaeInContent, i);
                    var scrImageBase64 = doc.DocumentNode.SelectSingleNode(keyImage).Attributes["src"].Value;

                    string fileName = SaveImageFromBase64String(scrImageBase64);

                    // thay đổi đường dẫn ảnh
                    doc.DocumentNode.SelectSingleNode(keyImage).Attributes.Remove("src");
                    doc.DocumentNode.SelectSingleNode(keyImage).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                }
                // Lấy ảnh đầu tiên làm ảnh đại diện bài viết 
                imageUrl = doc.DocumentNode.SelectSingleNode(key_Imgae).Attributes["src"].Value;
            }

            string headline = "";
            try
            {   // lấy hàng đầu tiên sẽ thành tiêu đề bài viết
                headline = doc.DocumentNode.SelectSingleNode(key_Headline).InnerText;
                doc.DocumentNode.SelectSingleNode(key_Headline).Remove();
            }
            catch { headline = ""; }

            string description = "";
            try
            {   // lấy đoạn in đậm đầu tiên làm trích dẫn bài viết
                description = doc.DocumentNode.SelectSingleNode(key_Description).InnerText;
                //doc.DocumentNode.SelectSingleNode(key_Description).Remove();
                if (description.Length > 0)
                {
                    description = Lay150TuDauTien(description);
                }
            }
            catch { description = ""; }

            DSVH_DiSanVanHoaModel.Headline = headline;
            DSVH_DiSanVanHoaModel.Content = doc.DocumentNode.SelectSingleNode(key_Content).InnerHtml;
            DSVH_DiSanVanHoaModel.Description = description;
            DSVH_DiSanVanHoaModel.ImageUrl = imageUrl;

            return DSVH_DiSanVanHoaModel;
        }

        /// <summary>
        /// Lưu hình ảnh từ chuỗi Base64 và trả về tên file ảnh
        /// </summary>
        /// <param name="strm"></param>
        string SaveImageFromBase64String(string base64String)
        {
            string fileExtension = base64String.Split(';')[0].Split('/')[1];
            var myfilename = string.Format(@"{0}", Guid.NewGuid()) + '.' + fileExtension;
            string filepath = CreateFolder() + '/' + myfilename;

            //  Cắt đoạn data:image/{Extension};base64 , chỉ lấy đoạn chuỗi base64 
            base64String = fileExtension.Length == 4 ? base64String.Remove(0, 23) : base64String.Remove(0, 22);

            var bytess = Convert.FromBase64String(base64String);
            using (var imageFile = new FileStream(filepath, FileMode.Create))
            {
                imageFile.Write(bytess, 0, bytess.Length);
                imageFile.Flush();
            }
            return myfilename;
        }

        #endregion

        #region Xử lý hình ảnh trong nội dung bài viết 

        /// <summary>
        /// Xử lý các hình ảnh trong nội dung bài viết. (Lưu ảnh và thay đổi đường dẫn ảnh)
        /// </summary>
        /// <param name="htmlContent">nội dung tin bài dạng html</param>
        /// <param name="keyImage">key để lấy một thẻ ảnh có dạng xpath: (//img)[{0}] hoặc (//table[@class='image center']//tbody//tr//td//img)[{0}]</param>
        /// <param name="url">URL của bài viết gốc (nếu có)</param>
        string XuLyUrlAnh(string htmlContent, string keyImage, string url)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // đếm ảnh trong Nội dung tin bài
            int slAnh = CountImage(htmlContent);

            // tạo key 
            var imageInContentKey = keyImage;

            string absoluteAlbumFolderPath = CreateFolder();

            var docContent = new HtmlDocument();
            docContent.LoadHtml(htmlContent);

            try
            {
                for (int i = 1; i <= slAnh; i++)
                {
                    string key = String.Format(imageInContentKey, i);

                    //var urlAnh = docContent.DocumentNode.SelectSingleNode(key).Attributes["src"].Value;
                    var htmlNode = docContent.DocumentNode.SelectSingleNode(key);
                    if (htmlNode == null) continue; // bỏ qua nếu không tìm thấy mẫu

                    var urlAnh = htmlNode.Attributes["src"].Value;
                    urlAnh = FormatUrlImage(urlAnh); // loại bỏ các ký tự phía sau Phần mở rộng tập tin ảnh 

                    // kiem tra ảnh đó có đang ở dạng đường dẫn ko (dùng để check chức năng kéo thả ảnh từ web khác).
                    // Ví dụ: https://songcong.thainguyen.gov.vn/documents/712568/9402041/nt.jpg
                    if (IsValidUrl(urlAnh))
                    {
                        var fileName = Path.GetFileName(urlAnh);
                        if (fileName.Contains('%') || fileName.Contains(' '))
                        {
                            fileName = string.Format(@"{0}", Guid.NewGuid()) + Path.GetExtension(urlAnh);
                        }

                        var path = absoluteAlbumFolderPath + '/' + fileName;
                        //if (Path.GetExtension(fileName).ToLower() != ".webp")
                        //{
                        try
                        {
                            // save
                            WebClient client = new WebClient();
                            client.DownloadFile(urlAnh, path);

                            // Loại bỏ phần Alt ảnh do Báo KH có chứa thẻ <p></p>
                            try
                            {
                                var altString = docContent.DocumentNode.SelectSingleNode(key).Attributes["alt"].Value;
                                Regex tagRegex = new Regex(@"<[^>]+>");
                                bool hasTags = tagRegex.IsMatch(HTMLDecoder(altString));
                                if (hasTags)
                                {
                                    docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("alt");
                                }
                            }
                            catch { }
                            // Loại bỏ phần srcset 
                            try
                            {
                                docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("srcset");
                            }
                            catch { }
                            // Loại bỏ phần width đối với báo cand.com.vn
                            if (url.Contains("cand.com.vn"))
                            {
                                docContent = removeAttributes(docContent, "data-src,height,width", key);
                            }

                            // thay đổi đường dẫn ảnh
                            docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("src");
                            docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                            //docContent = FomatImage(docContent, key);
                        }
                        catch
                        {
                            // trường hợp có mấy ảnh có đườnng dẫn WebClient ko tải đc thì giữ nguyên src 
                            // VD ảnh này: https://www.gravatar.com/avatar/1d9cc9d8c582bb133ecaa89a40cb862d?rating=PG&size=160&default=robohash
                        }

                        //}
                        //else
                        //{
                        //    // bỏ qua các trường hợp ảnh có đuôi [.webp]
                        //    // VD ảnh này: https://special.nhandan.vn/t-kh-ng-chi-n-t-i-b-n-b/assets/XI2LdWd54w/anh-doc222-900x1252.webp
                        //}
                    }
                    else // Ví dụ: /documents/712568/9402041/nt.jpg
                    {
                        // nếu dữ liệu truyền vào có kèm biến url thì ghép nó vào scr ảnh và thực hiện tải ảnh (dùng để check chức năng lấy tin bài)
                        if (url != null)
                        {
                            var fileName = Path.GetFileName(urlAnh);
                            if (fileName.Contains('%') || fileName.Contains(' '))
                            {
                                fileName = string.Format(@"{0}", Guid.NewGuid()) + Path.GetExtension(urlAnh);
                            }

                            urlAnh = getDomainFromUrl(url) + urlAnh;
                            //var fileName = Path.GetFileName(urlAnh);
                            var path = absoluteAlbumFolderPath + '/' + fileName;
                            try
                            {
                                // save
                                WebClient client = new WebClient();
                                client.DownloadFile(urlAnh, path);

                                // thay đổi đường dẫn ảnh
                                docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("src");
                                docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                                //docContent = FomatImage(docContent, key);
                            }
                            catch
                            {
                                // trường hợp có mấy ảnh có đườnng dẫn WebClient ko tải đc thì giữ nguyên src 
                            }
                        }
                        // nếu ko có url truyền vào thì ảnh đó đã đựợc lưu rồi 
                        else
                        {
                            // move file từ thư mục gốc vào thư mục tháng hiện tại
                            var fileName = Path.GetFileName(urlAnh);
                            string urlGoc = _newsFolderPath + "/" + fileName;
                            if (urlGoc == urlAnh) // -> Ảnh chưa đưa vào folder tháng 
                            {
                                // đường dẫn tuyệt đối file gốc 
                                string sourceFileName = HostingEnvironment.MapPath(urlAnh);
                                // đường dẫn tuyệt đối file sau khi di chuyển
                                string destFileName = CreateFolder() + "/" + fileName;

                                // thay đổi thư mục
                                MoveFile(sourceFileName, destFileName);

                                // thay đổi đường dẫn ảnh
                                docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("src");
                                docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                                //docContent = FomatImage(docContent, key);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
            return docContent.DocumentNode.OuterHtml;
        }

        /// <summary>
        /// Xử lý nhiều hình ảnh trong nội dung html. (Lưu ảnh và thay đổi đường dẫn ảnh)
        /// </summary>
        /// <param name="htmlContent">nội dung tin bài dạng html</param>
        /// <param name="keyImage">key để lấy nhiều thẻ ảnh có dạng xpath: (//table[@class='image center']/tbody/tr/td/img)</param>
        /// <param name="url">URL của bài viết gốc (nếu có)</param>
        private string XuLyUrlNhieuAnh(string htmlContent, string keyImage, string url)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var docContent = new HtmlDocument();
                docContent.LoadHtml(htmlContent);
                // lấy ds các hình trong bài
                var imageNodes = docContent.DocumentNode.SelectNodes(keyImage);
                if (imageNodes == null || !imageNodes.Any())
                {
                    return htmlContent;
                }

                string albumFolderPath = CreateFolder();
                string newFolderPath = _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM");
                foreach (var htmlNode in imageNodes)
                {
                    string urlAnh = htmlNode.Attributes["src"]?.Value;
                    if (string.IsNullOrEmpty(urlAnh)) continue;
                    urlAnh = FormatUrlImage(urlAnh);
                    try
                    {
                        string fileName;
                        string newFilePath;
                        if (IsValidUrl(urlAnh)) // trường hợp ảnh là URL từ trang web khác
                        {
                            // thêm domain nếu là đường dẫn tương đối
                            if (url != null && !urlAnh.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            {
                                urlAnh = getDomainFromUrl(url) + urlAnh;
                            }
                            fileName = Path.GetFileName(urlAnh);
                            if (string.IsNullOrEmpty(fileName) || fileName.Contains('%') || fileName.Contains(' '))
                            {
                                fileName = Guid.NewGuid() + Path.GetExtension(urlAnh);
                            }

                            newFilePath = Path.Combine(albumFolderPath, fileName);
                            using (var client = new WebClient())
                            {
                                client.DownloadFile(urlAnh, newFilePath);
                            }
                        }
                        else // Trường hợp ảnh đã được upload lên server (đường dẫn tương đối)
                        {
                            fileName = Path.GetFileName(urlAnh);
                            string sourcePath = HostingEnvironment.MapPath(_newsFolderPath + "/" + fileName);

                            // Nếu đường dẫn gốc chưa có folder tháng
                            if (System.IO.File.Exists(sourcePath))
                            {
                                newFilePath = Path.Combine(albumFolderPath, fileName);
                                // Di chuyển file
                                MoveFile(sourcePath, newFilePath);
                            }
                            else
                            {
                                // Bỏ qua nếu file không tồn tại, có thể đã được xử lý trước đó
                                continue;
                            }
                        }

                        // Cập nhật thuộc tính src mới cho thẻ <img>
                        htmlNode.Attributes["src"]?.Remove();
                        htmlNode.SetAttributeValue("src", newFolderPath + "/" + fileName);

                        // Loại bỏ các thuộc tính không cần thiết một cách an toàn
                        htmlNode.Attributes["alt"]?.Remove();
                        htmlNode.Attributes["srcset"]?.Remove();
                        if (url?.Contains("cand.com.vn") == true)
                        {
                            htmlNode.Attributes["data-src"]?.Remove();
                            htmlNode.Attributes["height"]?.Remove();
                            htmlNode.Attributes["width"]?.Remove();
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        continue;
                    }
                }
                return docContent.DocumentNode.OuterHtml;
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                return htmlContent;
            }
        }

        /// <summary>
        /// Format các đường dẫn ảnh chức năng lấy tin bài từ web ngoài
        /// </summary>
        /// <param name="urlImage"></param>
        /// <returns></returns>
        string FormatUrlImage(string urlImage)
        {
            var GetImagesOfWebsite = _sysConfigCache.GetViaKey("GetImagesOfWebsite").ConfigValue;
            var dsExtension = GetImagesOfWebsite.Split(',');
            var listExtension = new List<string>(dsExtension);
            string urlImageToLower = urlImage.ToLower();
            foreach (string extension in listExtension)
            {
                if (urlImageToLower.Contains(extension))
                {
                    urlImage = urlImage.Substring(0, urlImageToLower.IndexOf(extension) + extension.Length);
                }
            }
            return urlImage;
        }

        #endregion

        #endregion

        #region Chức năng xóa tin bài

        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _dsvhCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_funcName}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_funcName} [{model.Headline}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(DSVH_DiSanVanHoaModel model)
        {
            var deleted = _dsvhCache.Delete(model);
            // xóa file đi kèm nếu có 
            if (deleted)
            {
                try
                {
                    // xóa file âm thanh
                    var pathReocrd = HostingEnvironment.MapPath(_newsFolderRecordsPath) + model.UniqueKey + ".mp3";
                    if (System.IO.File.Exists(pathReocrd)) System.IO.File.Delete(pathReocrd);
                    // xóa file thumb
                    var pathThumb = HostingEnvironment.MapPath(model.ImageUrl);
                    if (System.IO.File.Exists(pathThumb)) System.IO.File.Delete(pathThumb);
                    // xóa file ảnh nổi bật
                    var pathNoiBat = pathThumb.Replace(Path.GetFileName(pathThumb), "400_" + Path.GetFileName(pathThumb));
                    if (System.IO.File.Exists(pathNoiBat)) System.IO.File.Delete(pathNoiBat);
                    // xóa file fb
                    if (!string.IsNullOrWhiteSpace(model.ImageFbUrl))
                    {
                        var pathFace = HostingEnvironment.MapPath(model.ImageFbUrl);
                        if (System.IO.File.Exists(pathFace)) System.IO.File.Delete(pathFace);
                    }
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                }
            }
            var response = CreateMessage($"{_funcName} [{model.Headline}]", EnumProcessType.Delete,
                deleted ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion

        #region Tạo nội dung đọc tin

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult TaoAmThanh(DSVH_DiSanVanHoaModel newsModel)
        {
            string response;
            if (string.IsNullOrEmpty(newsModel.Content))
            {
                response = CreateMessage($"Bài viết chưa có nội dung", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return Json(new { status = false, message = response });
            }

            bool getSound = TextToSpeech(newsModel);
            if (getSound)
            {
                response = CreateMessage($"Đã tạo tập tin âm thanh thành công", EnumProcessType.NonFormat, EnumMsgIcon.Success);
                string soundPath = Path.Combine(_newsFolderRecordsPath, newsModel.UniqueKey + ".mp3");
                return Json(new { status = true, message = response, soundPath = soundPath });
            }
            else
            {
                response = CreateMessage($"Đã xảy ra lỗi trong quá trình xử lý", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                return Json(new { status = false, message = response });
            }
        }

        public bool TextToSpeech(DSVH_DiSanVanHoaModel model)
        {
            string textToSpeech = model.Content;
            string apiKey = _sysConfigCache.GetViaKey("tts-api-key").ConfigValue; // ApiKey TTS
            string speed = _sysConfigCache.GetViaKey("tts-speed").ConfigValue; // Tốc độ đọc
            string voice = _sysConfigCache.GetViaKey("tts-voice").ConfigValue; // Giọng đọc
            string postAsync = _sysConfigCache.GetViaKey("tts-postAsync").ConfigValue; // Đường dẫn FPT AI v5
            string timeWaiting = _sysConfigCache.GetViaKey("tts-timeWaiting").ConfigValue; // thời gian chờ tạo âm thanh 
            if (textToSpeech.Length > 0)
            {
                // decode HTML (có một vài bài bị lỗi ngôn ngữ nên phải decode)
                textToSpeech = HTMLDecoder(model.Content);
                // Xóa các thẻ html
                textToSpeech = RemoveTags(textToSpeech);
                // Xóa khoảng trắng thừa trong chuỗi
                Regex trimmer = new Regex(@"\s\s+");
                textToSpeech = trimmer.Replace(textToSpeech, " ");
            }
            else
            {
                textToSpeech = "";
            }

            // Gọi API TTS
            String result = Task.Run(async () =>
            {
                String payload = textToSpeech;
                // Lỗi tạo SSL/TLS secure channel
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("api-key", apiKey);
                client.DefaultRequestHeaders.Add("speed", speed);
                client.DefaultRequestHeaders.Add("voice", voice);
                var response = await
                client.PostAsync(postAsync, new StringContent(payload));
                return await response.Content.ReadAsStringAsync();
            }).GetAwaiter().GetResult();
            TextToSpeechModel modelTTS = JsonConvert.DeserializeObject<TextToSpeechModel>(result);
            model.FileAudioTMDSVH = modelTTS.async;


            // delay 10s để lấy link
            int milliseconds = Int16.Parse(timeWaiting);
            Thread.Sleep(milliseconds);

            var absoluteAlbumFolderPath = HostingEnvironment.MapPath(_newsFolderRecordsPath);
            string path = Path.Combine(absoluteAlbumFolderPath, model.UniqueKey + ".mp3");

            try
            {
                // Nếu file tồn tại thì xóa
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
                // tải file
                WebClient downloader = new WebClient();
                downloader.DownloadFile(model.FileAudioTMDSVH, path);
                return true; // tải đc thì true | ko đc thì false 
            }
            catch
            {
                return false; // tải đc thì true | ko đc thì false 
            }
        }

        /// <summary>
        /// Remove tags from a html string
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string RemoveTags(string value)
        {
            if (value != null)
            {
                value = CleanHtmlComments(value);
                value = CleanHtmlBehaviour(value);
                value = Regex.Replace(value, @"</[^>]+?>", " ");
                value = Regex.Replace(value, @"<[^>]+?>", "");
                value = value.Trim();
            }
            return value;
        }

        /// <summary>
        /// Replace the html commens (also html ifs of msword).
        /// </summary>
        public static string CleanHtmlComments(string value)
        {
            //Remove disallowed html tags.
            value = Regex.Replace(value, "<!--.+?-->", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

            return value;
        }

        /// <summary>
        /// Clean script and styles html tags and content
        /// </summary>
        /// <returns></returns>
        public static string CleanHtmlBehaviour(string value)
        {
            value = Regex.Replace(value, "(<style.+?</style>)|(<script.+?</script>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return value;
        }

        #endregion

        #region Các hàm dùng chung

        /// <summary>
        /// Lấy 150 từ trong đoạn văn
        /// </summary>
        /// <param name="doanVan"></param>
        /// <returns></returns>
        string Lay150TuDauTien(string doanVan)
        {
            string outPut = string.Empty;
            int SL = 150;
            string[] dsTu = doanVan.Split(' ');
            int CountDSTu = dsTu.Count();
            if (CountDSTu > SL)
            {
                for (int i = 0; i < SL; i++)
                {
                    outPut = outPut + dsTu[i] + " ";
                }
            }
            else
            {
                outPut = doanVan;
            }
            return outPut;
        }

        /// <summary>
        /// Decode chuỗi HTML về đúng định dạng
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        string HTMLDecoder(string content)
        {
            /*
                Ví dụ: Khánh Hòa phát động &quot;Tết trồng cây đời đời nhớ ơn Bác Hồ&quot; Xuân Quý Mão 2023 
                --->   Khánh Hòa phát động "Tết trồng cây đời đời nhớ ơn Bác Hồ" Xuân Quý Mão 2023
             */
            StringWriter myWriter = new StringWriter();
            HttpUtility.HtmlDecode(content, myWriter);
            return myWriter.ToString();
        }

        //public static Bitmap ConvertTo16bpp(Image imgPhoto)
        //{
        //    if (imgPhoto.Width > _newsThumbWidth)
        //    {
        //        // RESIZE 
        //        var height = _newsThumbWidth * imgPhoto.Height / imgPhoto.Width;
        //        var size = new Size(_newsThumbWidth, height);
        //        using (Bitmap bmp = new Bitmap(imgPhoto, size))
        //        {
        //            // SAVE
        //            bmp.Save(pathAbs);
        //        }
        //    }
        //    var bmp = new Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
        //    using (var gr = Graphics.FromImage(bmp))
        //    {
        //        gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height));
        //    }
        //    return bmp;
        //}

        /// <summary>
        /// Kiểm tra chuỗi có dạng Url ko?
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsValidUrl(string url)
        {
            if (url.Contains("https:") || url.Contains("http:"))
            {
                return true;
            }
            return false;
            //return Uri.IsWellFormedUriString(url, UriKind.Absolute);
        }

        /// <summary>
        /// Đếm ảnh trong đoạn Html
        /// </summary>
        /// <returns></returns>
        private static int CountImage(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return 0;
            }
            var text = @"<img[^>]*>";
            Regex rg = new Regex(text);
            MatchCollection matchedImage = rg.Matches(str);
            var sumImage = matchedImage.Count;
            return sumImage;
        }


        /// <summary>
        /// tạo thư mục lưu ảnh và trả về đường dẫn thư mục 
        /// </summary>
        /// <returns></returns>
        string CreateFolder()
        {
            // tạo thư mục theo tháng
            var albumCode = DateTime.Now.ToString("yyyyMM");
            var absoluteAlbumFolderPath = HostingEnvironment.MapPath(Path.Combine(_newsFolderPath, albumCode));
            // chưa có thì tạo
            if (!Directory.Exists(absoluteAlbumFolderPath)) Directory.CreateDirectory(absoluteAlbumFolderPath);
            return absoluteAlbumFolderPath;
        }

        /// <summary>
        /// Trả về Protocal + domain từ url truyền vào
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        string getDomainFromUrl(string url)
        {
            Uri myUri = new Uri(url);
            string output = myUri.GetLeftPart(UriPartial.Authority);
            return output;
        }

        /// <summary>
        /// Copy file từ sourceFileName đến destFileName
        /// </summary>
        /// <param name="sourceFileName">file import</param>
        /// <param name="destFileName">file trên host</param>
        void MoveFile(string sourceFileName, string destFileName)
        {
            // chép đè file mới qua
            System.IO.File.Copy(sourceFileName, destFileName, true);
            // xóa file cũ ở thư mục cũ
            System.IO.File.Delete(sourceFileName);
        }

        /// <summary>
        /// Hàm xóa các thuôc tính ko cần thiêt trong thẻ ảnh
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="strInp"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private HtmlDocument removeAttributes(HtmlDocument doc, string strInp, string key)
        {
            var arr = strInp.Split(',');
            foreach (var a in arr)
            {
                try
                {
                    doc.DocumentNode.SelectSingleNode(key).Attributes.Remove(a.Trim());
                }
                catch { }
            }
            return doc;
        }

        // xu ly cac anh lon hon
        private HtmlDocument FomatImage(HtmlDocument doc, string key)
        {
            try
            {
                string EditNewsSetCssImage = _sysConfigCache.GetViaKey("EditNewsSetCssImage").ConfigValue;
                if (!String.IsNullOrEmpty(EditNewsSetCssImage))
                {
                    var newDoc = removeAttributes(doc, "style,width,height", key);
                    newDoc.DocumentNode.SelectSingleNode(key).SetAttributeValue("style", EditNewsSetCssImage);
                    return newDoc;
                }
            }
            catch { }
            return doc;
        }

        string getAttributeFromElementByXPath(HtmlDocument doc, string key, string attr)
        {
            try
            {
                return doc.DocumentNode.SelectSingleNode(key).Attributes[attr].Value;
            }
            catch
            {
                return "";
            }
        }

        #endregion

        #region lấy tin bài từ nhandan.vn

        private DSVH_DiSanVanHoaModel LoadModelFromNhanDanVN(HtmlDocument doc)
        {
            var OutputModel = new DSVH_DiSanVanHoaModel();
            // Anh dai dien 
            try
            {
                string imageKey = _sysConfigCache.GetViaKey("nhandan.vn_image").ConfigValue;
                string image = doc.DocumentNode.SelectSingleNode(imageKey).Attributes["src"].Value;
                string absoluteAlbumFolderPath = CreateFolder();
                string urlAnh = FormatUrlImage(image);
                string filename = Path.GetFileName(urlAnh);                  // tên file ảnh 
                var pathFile = absoluteAlbumFolderPath + "/" + filename;   // đường dẫn đầy đủ để lưu
                WebClient downloader = new WebClient();
                downloader.DownloadFile(image, pathFile);
                OutputModel.ImageUrl = _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + filename;  // Output scr ảnh

            }
            catch
            {
                OutputModel.ImageUrl = "";
                try
                {
                    string imageKey = "(//img)[1]";
                    string image = doc.DocumentNode.SelectSingleNode(imageKey).Attributes["data-src"].Value;
                    string absoluteAlbumFolderPath = CreateFolder();
                    string urlAnh = FormatUrlImage(image);
                    string filename = Path.GetFileName(urlAnh);                  // tên file ảnh 
                    var pathFile = absoluteAlbumFolderPath + "/" + filename;   // đường dẫn đầy đủ để lưu
                    WebClient downloader = new WebClient();
                    downloader.DownloadFile(image, pathFile);
                    OutputModel.ImageUrl = _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + filename;  // Output scr ảnh
                }
                catch
                {
                    OutputModel.ImageUrl = "";
                }
            }
            // Content
            try
            {
                string contentKey = _sysConfigCache.GetViaKey("nhandan.vn_content").ConfigValue;
                string content = doc.DocumentNode.SelectSingleNode(contentKey).InnerHtml;

                // xu ly anh
                content = XuLyUrlAnhFromNhanDanVn(content);

                OutputModel.Content = HTMLDecoder(content);
            }
            catch
            {
                OutputModel.Content = "";
            }
            return OutputModel;
        }

        private string XuLyUrlAnhFromNhanDanVn(string htmlContent)
        {
            // tạo key 
            string imageInContentKey = _sysConfigCache.GetViaKey("nhandan.vn_image_in_content").ConfigValue;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // đếm ảnh trong Nội dung tin bài
            int slAnh = CountImage(htmlContent);

            // tao thu muc
            string absoluteAlbumFolderPath = CreateFolder();

            var docContent = new HtmlDocument();
            docContent.LoadHtml(htmlContent);

            for (int i = 1; i <= slAnh; i++)
            {
                string key = String.Format(imageInContentKey, i);

                var urlAnh = getAttributeFromElementByXPath(docContent, key, "data-src");
                if (string.IsNullOrEmpty(urlAnh))
                {
                    urlAnh = getAttributeFromElementByXPath(docContent, key, "src");
                }

                var fileName = Path.GetFileName(urlAnh);
                var path = absoluteAlbumFolderPath + '/' + fileName;
                try
                {
                    // save
                    WebClient client = new WebClient();
                    client.DownloadFile(urlAnh, path);
                    docContent = removeAttributes(docContent, "data-height,data-widtht,data-photo-original-src,data-photo-original-src,cms-photo-caption,data-src,src", key);

                    // thay đổi đường dẫn ảnh
                    docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                }
                catch
                {
                    // trường hợp có mấy ảnh có đườnng dẫn WebClient ko tải đc thì giữ nguyên src 
                }
            }
            return docContent.DocumentNode.OuterHtml;
        }

        #endregion

        #region lấy tin bài từ vietnamnet.vn

        private DSVH_DiSanVanHoaModel LoadModelFromVietNamNetVn(HtmlDocument doc)
        {
            var OutputModel = new DSVH_DiSanVanHoaModel();
            // Anh dai dien 
            try
            {
                string imageKey = _sysConfigCache.GetViaKey("vietnamnet.vn_image").ConfigValue;
                string image = doc.DocumentNode.SelectSingleNode(imageKey).Attributes["src"].Value;
                string absoluteAlbumFolderPath = CreateFolder();
                string filename = Path.GetFileName(image);                  // tên file ảnh 
                var pathFile = absoluteAlbumFolderPath + "/" + filename;   // đường dẫn đầy đủ để lưu
                WebClient downloader = new WebClient();
                downloader.DownloadFile(image, pathFile);
                OutputModel.ImageUrl = _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + filename;  // Output scr ảnh
            }
            catch
            {
                OutputModel.ImageUrl = "";
            }
            // Content
            try
            {
                string contentKey = _sysConfigCache.GetViaKey("vietnamnet.vn_content").ConfigValue;
                string content = doc.DocumentNode.SelectSingleNode(contentKey).InnerHtml;

                // xu ly anh
                content = XuLyUrlAnhFromVietNamNetVn(content);

                OutputModel.Content = HTMLDecoder(content);
            }
            catch
            {
                OutputModel.Content = "";
            }
            return OutputModel;
        }

        string XuLyUrlAnhFromVietNamNetVn(string htmlContent)
        {
            // tạo key 
            string imageInContentKey = _sysConfigCache.GetViaKey("vietnamnet.vn_image_in_content").ConfigValue;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // đếm ảnh trong Nội dung tin bài

            // tao thu muc
            string absoluteAlbumFolderPath = CreateFolder();

            var docContent = new HtmlDocument();
            docContent.LoadHtml(htmlContent);



            int slAnh = CountImage(htmlContent);
            for (int i = 1; i <= slAnh; i++)
            {
                string key = String.Format(imageInContentKey, i);
                var urlAnh = docContent.DocumentNode.SelectSingleNode(key).Attributes["src"].Value;
                urlAnh = FormatUrlImage(urlAnh);    // loại bỏ các ký tự phía sau Phần mở rộng tập tin ảnh 

                var fileName = Path.GetFileName(urlAnh);
                var path = absoluteAlbumFolderPath + '/' + fileName;
                try
                {
                    // save
                    WebClient client = new WebClient();
                    client.DownloadFile(urlAnh, path);
                    //try
                    //{
                    //    docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("data-thumb-src");
                    //}
                    //catch { }
                    //try
                    //{
                    //    docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("data-lg-id");
                    //}
                    //catch { }
                    //try
                    //{
                    //    docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("data-id");
                    //}
                    //catch { }
                    //try
                    //{
                    //    docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("style");
                    //}
                    //catch { }
                    docContent = removeAttributes(docContent, "data-thumb-src,data-lg-id,data-id", key);
                    //docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("style", "width:100%; height:auto;");

                    // thay đổi đường dẫn ảnh
                    docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("src");
                    docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                    //docContent = FomatImage(docContent, key);
                }
                catch
                {
                    // trường hợp có mấy ảnh có đườnng dẫn WebClient ko tải đc thì giữ nguyên src 
                }
            }
            return docContent.DocumentNode.OuterHtml;
        }

        #endregion

        #region lấy tin bài từ tuyengiaokhanhhoa.vn

        private DSVH_DiSanVanHoaModel LoadModelFromTuyenGiaoKhanhHoa(HtmlDocument doc)
        {
            var OutputModel = new DSVH_DiSanVanHoaModel();

            // Content
            try
            {
                string contentKey = _sysConfigCache.GetViaKey("tuyengiaokhanhhoa.vn_content").ConfigValue;
                string content = doc.DocumentNode.SelectSingleNode(contentKey).InnerHtml;

                // xu ly anh
                content = TuyenGiaoKhanhHoa(content);

                OutputModel.Content = HTMLDecoder(content);
            }
            catch
            {
                OutputModel.Content = "";
            }
            // Anh dai dien 
            try
            {
                //string imageKey = _sysConfigCache.GetViaKey(phuongThucLayTinBai + "_image").ConfigValue;
                string image = doc.DocumentNode.SelectSingleNode("//meta[@property='og:image']").Attributes["content"].Value;
                string absoluteAlbumFolderPath = CreateFolder();            // tạo thư mục chứa ảnh 
                string urlAnh = image;//FormatUrlImage(image);
                string filename = Path.GetFileName(urlAnh);                  // tên file ảnh 
                if (filename.Contains('%') || filename.Contains(' '))
                {
                    filename = string.Format(@"{0}", Guid.NewGuid()) + Path.GetExtension(urlAnh);
                }
                string pathFile = absoluteAlbumFolderPath + "/" + filename;   // đường dẫn đầy đủ để lưu
                WebClient downloader = new WebClient();
                downloader.DownloadFile(urlAnh, pathFile);
                OutputModel.ImageUrl = _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + filename;  // Output scr ảnh
            }
            catch
            {
                OutputModel.ImageUrl = "";
            }
            return OutputModel;
        }

        string TuyenGiaoKhanhHoa(string htmlContent)
        {
            // tạo key 
            string imageInContentKey = _sysConfigCache.GetViaKey("tuyengiaokhanhhoa.vn_image_in_content").ConfigValue;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // đếm ảnh trong Nội dung tin bài

            // tao thu muc
            string absoluteAlbumFolderPath = CreateFolder();

            var docContent = new HtmlDocument();
            var dsImgNotHasSrc = new List<int>();
            docContent.LoadHtml(htmlContent);

            int slAnh = CountImage(htmlContent);
            for (int i = 1; i <= slAnh; i++)
            {
                string key = String.Format(imageInContentKey, i);
                try
                {
                    var urlAnh = docContent.DocumentNode.SelectSingleNode(key).Attributes["src"].Value;
                    urlAnh = FormatUrlImage(urlAnh);    // loại bỏ các ký tự phía sau Phần mở rộng tập tin ảnh 

                    var fileName = Path.GetFileName(urlAnh);
                    var path = absoluteAlbumFolderPath + '/' + fileName;
                    try
                    {
                        // save
                        WebClient client = new WebClient();
                        client.DownloadFile(urlAnh, path);

                        docContent = removeAttributes(docContent, "data-thumb-src,data-lg-id,data-id", key);

                        // thay đổi đường dẫn ảnh
                        docContent.DocumentNode.SelectSingleNode(key).Attributes.Remove("src");
                        docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("src", _newsFolderPath + "/" + DateTime.Now.ToString("yyyyMM") + "/" + fileName);
                        //docContent = FomatImage(docContent, key);
                    }
                    catch
                    {
                    }
                }
                catch
                {
                    dsImgNotHasSrc.Add(i);
                }

                // xoa cac anh ko co src
                for (int j = 0; j < dsImgNotHasSrc.Count; j++)
                {
                    string keyRemove = String.Format(imageInContentKey, i);
                    docContent.DocumentNode.SelectSingleNode(keyRemove).Remove();
                }
            }
            return docContent.DocumentNode.OuterHtml;
        }

        #endregion

        private string XoaCacThanhPhanDuThua(string htmlcontent, string PhuongThucLayTinBai)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlcontent);

            switch (PhuongThucLayTinBai)
            {
                case "tuyengiaokhanhhoa.vn":
                    try { doc.DocumentNode.SelectSingleNode("//div[@class='article_comment mt-0 mb-0']").Remove(); }
                    catch { }
                    try { doc.DocumentNode.SelectSingleNode("//div[@class='adaptive']").Remove(); }
                    catch { }
                    try { doc.DocumentNode.SelectSingleNode("//ul[@class='authar-info hidden d-none hide']").Remove(); }
                    catch { }
                    try { doc.DocumentNode.SelectSingleNode("//div[@class='share-article']").Remove(); }
                    catch { }
                    try { doc.DocumentNode.SelectSingleNode("//div[@class='article__author']").Remove(); }
                    catch { }
                    try { doc.DocumentNode.SelectSingleNode("//div[@class='hide d-none content-speech']").Remove(); }
                    catch { }
                    try { doc.DocumentNode.SelectSingleNode("//div[@class='post-footer']").Remove(); }
                    catch { }
                    break;
                case "nhandan.vn":
                    try { doc.DocumentNode.SelectSingleNode("//article[@class='article__relate cms-relate']").Remove(); }
                    catch { }
                    break;
                case "ktv.org.vn":
                    try
                    {
                        doc.DocumentNode.SelectSingleNode("//h2").Remove();
                    }
                    catch { }
                    try
                    {
                        doc.DocumentNode.SelectSingleNode("//span[@class='time']").Remove();
                    }
                    catch { }
                    try
                    {
                        doc.DocumentNode.SelectSingleNode("//span[@class='post-views-label']").Remove();
                        doc.DocumentNode.SelectSingleNode("//span[@class='post-views-count']").Remove();
                    }
                    catch { }
                    break;
                case "dangcongsan.vn":
                    if (!string.IsNullOrEmpty(htmlcontent))
                    {
                        Regex rgtb2 = new Regex(@"<table[^>]*>");
                        MatchCollection matchedTagTable = rgtb2.Matches(htmlcontent);
                        var sumTagA = matchedTagTable.Count;
                        if (sumTagA > 0)
                        {
                            for (int i = 1; i <= sumTagA; i++)
                            {
                                try
                                {
                                    string key = String.Format("(//tr[@class='dbox-control'])[{0}]", i);
                                    doc.DocumentNode.SelectSingleNode(key).Remove();
                                }
                                catch { }
                            }
                        }
                    }
                    break;
                case "vietnamnet.vn":
                    try
                    {
                        doc.DocumentNode.SelectSingleNode("//div[@class='ck-cms-insert-neww-group vnn-template-noneditable']").Remove();
                    }
                    catch { }
                    break;
                case "cand.com.vn":
                    try
                    {
                        doc.DocumentNode.SelectSingleNode("//div[@class='contref simplebox thumbnail']").Remove();
                    }
                    catch { }
                    try
                    {
                        doc.DocumentNode.SelectSingleNode("//div[@class='contref simplebox vertical']").Remove();
                    }
                    catch { }
                    break;
                case "qdnd.vn":
                    if (!string.IsNullOrEmpty(htmlcontent))
                    {
                        Regex rgtb = new Regex(@"<table[^>]*>");
                        MatchCollection matchedTagTable = rgtb.Matches(htmlcontent);
                        var sumTagA = matchedTagTable.Count;
                        if (sumTagA > 0)
                        {
                            for (int i = 1; i <= sumTagA; i++)
                            {
                                try
                                {
                                    string key = String.Format("(//tr[@class='dbox-control'])[{0}]", i);
                                    doc.DocumentNode.SelectSingleNode(key).RemoveAllChildren();
                                }
                                catch { }
                            }
                        }
                    }
                    break;
                default:
                    // code block
                    break;
            }

            // xoa cac script ben trong content
            Regex rg = new Regex(@"<script[^>]*>");
            MatchCollection matchedTagscript = rg.Matches(htmlcontent);
            var sumTagScript = matchedTagscript.Count;
            if (sumTagScript > 0)
            {
                for (int i = 1; i <= sumTagScript; i++)
                {
                    try
                    {
                        string key = String.Format("(//script)[{0}]", i);
                        doc.DocumentNode.SelectSingleNode(key).Remove();
                    }
                    catch { }
                }
            }
            return doc.DocumentNode.OuterHtml;
        }

        #region Tối ưu ảnh đại diện, ảnh nổi bật và ảnh fb

        /// <summary>
        /// Lưu ảnh từ HttpPostedFileBase và trả về đường dẫn ảnh có dạng /Contents/{yyyyMM}/{tên file ảnh}
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        string SaveNewsImage(HttpPostedFileBase file)
        {
            try
            {
                string path = Path.Combine(_newsFolderPath, DateTime.Today.ToString("yyyyMM"), Path.GetFileName(file.FileName));
                string pathAbs = HostingEnvironment.MapPath(path);
                file.SaveAs(pathAbs);
                return ToiUuAnhDaiDien(path);
            }
            catch
            {
                return "";
            }
        }

        string SaveFaceImage(HttpPostedFileBase file)
        {
            try
            {
                string path = Path.Combine(_newsFolderPath, DateTime.Today.ToString("yyyyMM"), Path.GetFileName(file.FileName));
                string pathAbs = HostingEnvironment.MapPath(path);
                file.SaveAs(pathAbs);
                return ToiUuAnhFace(path);
            }
            catch
            {
                return "";
            }
        }

        /// tối ưu ảnh với đường dẫn tương đối //Contents/img/news/tenfile // Chí note: Hàm này dùng tạo ảnh thumb và ảnh fb
        /*
        private string ToiUuAnhDaiDien(string path, bool AnhDaiDien)
        {
            string ets = Path.GetExtension(path).ToLower();
            string fn = Path.GetFileName(path);
            int thumbWidth = _newsThumbWidth;
            if (!AnhDaiDien) // ảnh chia sẻ fb
            {
                thumbWidth = _newsShareFBWidth; // ảnh chia sẻ fb w=900
            }

            string pathImg = HostingEnvironment.MapPath(path);

            // trường hợp máy ko tìm thấy ảnh gốc thì ko resize nữa
            if (!System.IO.File.Exists(pathImg))
            {
                return path;
            }

            long fileSizeibBytes = GetFileSize(pathImg) / 1024; // KB
            if (fileSizeibBytes >= _newsThumbMaxSize)
            {
                Image imgPhoto = Image.FromFile(pathImg); cứ bị vượt dung lượng ???
                Bitmap bmp = new Bitmap(imgPhoto);
                int height = 0;
                int width = 0;

                if (bmp.Width > thumbWidth)
                {
                    // RESIZE 
                    height = thumbWidth * bmp.Height / bmp.Width;
                    width = thumbWidth;
                    var size = new Size(thumbWidth, height);
                    bmp = new Bitmap(bmp, size);
                }
                else
                {
                    height = bmp.Height;
                    width = bmp.Width;
                }
                string tenFileMoi = path.Replace(fn, Path.GetFileName(pathImg).Split('.')[0] + "_" + width + "x" + height + Path.GetExtension(path));
                string pathMoi = HostingEnvironment.MapPath(tenFileMoi);
                saveJpeg(pathMoi, bmp, _newsThumbQuality);
                if (AnhDaiDien)
                {
                    TaoAnhChoTinNoiBat(pathImg, tenFileMoi);
                }
                // giải phóng dung lượng
                bmp.Dispose();
                imgPhoto.Dispose();
                return tenFileMoi;
            }
            else
            {
                return path;
            }
        }
        */
        private string ToiUuAnhDaiDien(string path)
        {
            // Kiểm tra đường dẫn và kích thước file
            if (!System.IO.File.Exists(HostingEnvironment.MapPath(path))) return path;
            //long fileSizeInKB = new FileInfo(pathImg).Length / 1024;
            //if (fileSizeInKB < _newsThumbMaxSize) return path;

            try
            {
                string pathDaiDien = path.Replace(Path.GetExtension(path), $"_{_newsThumbWidth}{Path.GetExtension(path)}");
                string pathNoiBat = pathDaiDien.Replace(Path.GetFileName(pathDaiDien), "400_" + Path.GetFileName(pathDaiDien));
                // load ảnh, thay đổi kích thước và chất lượng
                using (var imageFactory = new ImageFactory())
                {
                    // tạo ảnh đại diện
                    imageFactory.Load(HostingEnvironment.MapPath(path))
                                .Resize(new Size(_newsThumbWidth, 0)) // chiều cao tự động
                                .Quality(_newsThumbQuality)
                                .Save(HostingEnvironment.MapPath(pathDaiDien));
                    // tạo ảnh nổi bật
                    imageFactory.Load(HostingEnvironment.MapPath(path))
                                .Resize(new Size(_newsTinNoiBatWidth, 0)) // chiều cao tự động
                                .Quality(100)
                                .Save(HostingEnvironment.MapPath(pathNoiBat));
                }

                try
                {
                    // xóa ảnh gốc
                    System.IO.File.Delete(HostingEnvironment.MapPath(path));
                }
                catch
                {
                }
                return pathDaiDien;
            }
            catch (Exception ex)
            {
                AppProcessor.Logger.Error(ex);
                return path;
            }
        }

        private string ToiUuAnhFace(string path)
        {
            string pathImg = HostingEnvironment.MapPath(path);
            if (!System.IO.File.Exists(pathImg)) return path;
            try
            {
                // tối ưu kích thước
                using (var imageFactory = new ImageFactory())
                {
                    // load ảnh, thay đổi kích thước và chất lượng
                    imageFactory.Load(pathImg)
                                .Resize(new Size(_newsShareFBWidth, 0)) // chiều cao tự động
                                .Quality(100)
                                .Save(pathImg);
                }
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }
            return path;
        }

        /// tạo ảnh chất lượng cao cho tin nổi bật (path: từ ảnh đại diện)
        /*void TaoAnhChoTinNoiBat(string pathFile, string pathAnhThumb)
        {
            string fn = Path.GetFileName(pathFile);
            Image imgPhoto = Image.FromFile(pathFile);
            Bitmap bmp = new Bitmap(imgPhoto);
            int height = 0;
            int width = 0;

            if (bmp.Width > _newsTinNoiBatWidth)
            {
                // RESIZE 
                height = _newsTinNoiBatWidth * bmp.Height / bmp.Width;
                width = _newsTinNoiBatWidth;
                var size = new Size(_newsTinNoiBatWidth, height);
                bmp = new Bitmap(bmp, size);
            }
            else
            {
                height = bmp.Height;
                width = bmp.Width;
            }
            string tenFileMoi = pathFile.Replace(fn, "400_" + Path.GetFileName(pathAnhThumb));
            //string pathMoi = HostingEnvironment.MapPath(tenFileMoi);
            int anhNoiBatQuality = _newsThumbQuality + 10; // chất lượng cao hơn ảnh bình thường 10%
            if (anhNoiBatQuality > 100) anhNoiBatQuality = 100; // tối đa 100%
            saveJpeg(tenFileMoi, bmp, anhNoiBatQuality);
            bmp.Dispose();
            imgPhoto.Dispose();
        }
        */
        /*
        private void TaoAnhChoTinNoiBat(string path)
        {
            string pathImg = HostingEnvironment.MapPath(path);
            if (!System.IO.File.Exists(pathImg)) return;
            try
            {
                // tạo tên file mới có kích thước nổi bật
                string pathNoiBat = pathImg.Replace(Path.GetFileName(path), "400_" + Path.GetFileName(path));
                // lưu lại ảnh đã thay đổi kích thước, chất lượng
                using (var imageFactory = new ImageFactory())
                {
                    imageFactory.Load(pathImg)
                                .Resize(new Size(_newsTinNoiBatWidth, 0)) // chiều cao tự động
                                .Quality(100)
                                .Save(pathNoiBat);
                }
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }
        }
        */

        #endregion

        /// Thay đổi kích thước ảnh trong noi dung tin bai khi ảnh to vượt khung màn hình
        /*string SetSizeImageInContent(string htmlContent)
        {
            string imageInContentKey = "(//img)[{0}]";
            string key = "";
            string src = "";

            try
            {
                int demAnh = CountImage(htmlContent);
                if (demAnh > 0)
                {
                    var docContent = new HtmlDocument();
                    docContent.LoadHtml(htmlContent);
                    for (int i = 1; i <= demAnh; i++)
                    {
                        try
                        {
                            key = String.Format(imageInContentKey, i);
                            src = docContent.DocumentNode.SelectSingleNode(key).Attributes["src"].Value;
                            Image imgPhoto = Image.FromFile(HostingEnvironment.MapPath(src));
                            if (imgPhoto.Width > 900) // chiều rộng ảnh hơn 900px thì thay đổi kích thước ảnh
                            {
                                // thay đoi kích thước ảnh
                                docContent = removeAttributes(docContent, "data-height,data-widtht,style,height,widtht", key);
                                // thay đôi style ảnh 
                                docContent.DocumentNode.SelectSingleNode(key).SetAttributeValue("style", "width:100%;height:auto;");
                            }
                            // ảnh nhỏ quá thì xóa luôn
                            if (imgPhoto.Width < 100)
                            {
                                docContent.DocumentNode.SelectSingleNode(key).Remove();
                                System.IO.File.Delete(HostingEnvironment.MapPath(src));
                            }
                            // ảnh < 3kb thì xóa lun 
                            //long fileSizeibBytes = GetFileSize(HostingEnvironment.MapPath(src)) / 1024; // KB
                            //if (fileSizeibBytes <= 3)
                            //{
                            //    docContent.DocumentNode.SelectSingleNode(key).Remove();
                            //    if (System.IO.File.Exists(HostingEnvironment.MapPath(src)))
                            //        System.IO.File.Delete(HostingEnvironment.MapPath(src));
                            //}
                            imgPhoto.Dispose();
                        }
                        catch { }
                    }
                    return docContent.DocumentNode.OuterHtml;
                }
            }
            catch { }
            return htmlContent;
        }
        */
        public string SetSizeImageInContent(string htmlContent)
        {
            var docContent = new HtmlDocument();
            docContent.LoadHtml(htmlContent);
            // Sử dụng SelectNodes để lấy tất cả các thẻ <img> một lần duy nhất
            var imageNodes = docContent.DocumentNode.SelectNodes("//img");
            if (imageNodes == null || imageNodes.Count == 0)
            {
                return htmlContent;
            }

            foreach (var imgNode in imageNodes)
            {
                try
                {
                    string src = imgNode.Attributes["src"]?.Value;
                    if (string.IsNullOrEmpty(src)) continue;

                    string pathImg = HostingEnvironment.MapPath(src);
                    if (!System.IO.File.Exists(pathImg)) continue;

                    /*
                    using (FileStream fs = new FileStream(pathImg, FileMode.Open, FileAccess.Read))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fs.CopyTo(ms);
                            ms.Position = 0;
                            using (Image imgPhoto = Image.FromStream(ms))
                            {
                                // Thay đổi kích thước ảnh nếu chiều rộng > 900px
                                if (imgPhoto.Width > 900)
                                {
                                    // Loại bỏ các thuộc tính không cần thiết
                                    imgNode.Attributes.Remove("data-height");
                                    imgNode.Attributes.Remove("data-widtht");
                                    imgNode.Attributes.Remove("height");
                                    imgNode.Attributes.Remove("width");
                                    imgNode.Attributes.Remove("style");
                                    // Thêm thuộc tính style mới
                                    imgNode.SetAttributeValue("style", "width:100%;height:auto;");
                                }
                                // Xóa ảnh nếu kích thước quá nhỏ
                                if (imgPhoto.Width < 100)
                                {
                                    imgNode.Remove();
                                    System.IO.File.Delete(pathImg);
                                }
                            }
                        }
                    }
                    */
                    using (var imageFactory = new ImageFactory())
                    {
                        imageFactory.Load(pathImg);
                        // xóa ảnh nếu kích thước quá nhỏ
                        if (imageFactory.Image.Width < 100)
                        {
                            imgNode.Remove();
                            System.IO.File.Delete(pathImg);
                        }
                        else if (imageFactory.Image.Width > _newsTinNoiBatWidth)
                        {
                            // html: loại bỏ các thuộc tính không cần thiết
                            imgNode.Attributes.Remove("data-height");
                            imgNode.Attributes.Remove("data-widtht");
                            imgNode.Attributes.Remove("height");
                            imgNode.Attributes.Remove("width");
                            imgNode.Attributes.Remove("style");
                            // html: tạo style mới với chiều rộng 100%
                            imgNode.SetAttributeValue("style", "width:100%;height:auto;");
                            // lưu file ảnh mới
                            imageFactory.Resize(new Size(_newsShareFBWidth, 0)) // chiều cao tự động
                                        .Save(pathImg);
                        }
                    }
                }
                catch (Exception ex)
                {
                    var retMsg = ex.Message;
                }
            }
            return docContent.DocumentNode.OuterHtml;
        }
    }
}