using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models.Xmls;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Serialization;
using TSFramework.App.Attributes;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ConfigSkinController : AppController
    {
        private readonly string _headSlideImageFolderPath = ConfigurationManager.AppSettings["HeadSlideImageFolderPath"];
        private readonly string _headSlideShowConfigPath = ConfigurationManager.AppSettings["HeadSlideShowConfigPath"];
        private readonly string _templateConfigPath = ConfigurationManager.AppSettings["TemplateConfigPath"];
        private readonly string _configSkinTilte = AppProcessor.Messagor.GetMessage("ConfigSkin_Title");
        private readonly string _slideTilte = AppProcessor.Messagor.GetMessage("HeadSlide_Title");
        private readonly string _bannerCssConfigPath = ConfigurationManager.AppSettings["BannerCssConfigPath"]; // [/Configs/Modules/BackEnd/ConfigSkin/BannerCss.xml]
        private readonly string _bannerCssFolderPath = (ConfigurationManager.AppSettings["BannerCssFolderPath"] ?? "/Contents/BannerCss");
        private readonly string _extensionAnh = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg").ToLower();
        private readonly string _extensionCss = (ConfigurationManager.AppSettings["ExtensionBannerCss"] ?? ".css");
        private readonly string _extensionRejects = (ConfigurationManager.AppSettings["CONFIG_FILE_EXTENSION_REJECT"] ?? ".php,.php3,.php4,.php5,.php7,.phtml,.pht,.phar,.phps,.phpt,.pgif,.asp,.aspx,.cer,.asa,.jsp,.jspx,.jsw,.jsv,.jspf,.wss,.do,.actions,.pl,.pm,.cgi,.lib,.cfm,.cfml,.cfc,.dbm,.js,.node").ToLower().Replace(" ", "");

        // GET: BackEnd/ConfigSkin
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            return View();
        }

        #region Head SlideShow

        //[AjaxOnly]
        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult SlideShow()
        {
            var model = HeadSlideShow_ReadXmlConfig() ?? new SlideShowModel();
            return PartialView("_SlideShow", model);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteSlide(string img = null)
        {
            if (!System.IO.File.Exists(HostingEnvironment.MapPath(img ?? "")))
                return Json(new
                {
                    status = true,
                    message = CreateMessage(_slideTilte, EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"), "<b>Hình ảnh SlideShow</b>");

            return PartialView("_DeleteSlide", img);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult ConfirmDelSlide(string img = null)
        {
            var isSuccess = UpdateHeadSlideShowConfig(img);
            var response = CreateMessage(_slideTilte, EnumProcessType.Delete, isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);

            return Json(new { status = true, message = response });
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddSlide()
        {
            var model = new SlideShowModel();
            return PartialView("_AddSlide", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddSlide(SlideShowModel model)
        {
            if (Request.Files != null && Request.Files.Count > 0)
            {
                var absoluteFolderPath = HostingEnvironment.MapPath(_headSlideImageFolderPath);
                if (string.IsNullOrEmpty(absoluteFolderPath))
                {
                    // lỗi thiếu cấu hình thư mục
                    return Json(new { status = true, message = CreateMessage($"Thiếu cấu hình thư mục !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                }

                if (Directory.Exists(absoluteFolderPath) == false)
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                // đọc dữ liệu XML hiện có
                model = HeadSlideShow_ReadXmlConfig();
                // lưu tập tin lên server
                foreach (string obj in Request.Files)
                {
                    HttpPostedFileBase file = Request.Files[obj] as HttpPostedFileBase;
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileExtension = (Path.GetExtension(file.FileName) ?? "").ToLower();
                        // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                        if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                            && _extensionAnh.Contains(fileExtension) == true)
                        {
                            // đổi tên tập tin
                            var fileNameNew = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                            var relativeImgPath = Path.Combine(_headSlideImageFolderPath, fileNameNew);
                            // lưu tập tin
                            file.SaveAs(Path.Combine(absoluteFolderPath, fileNameNew));
                            // bổ sung dữ liệu vào XML
                            model.ListSlides.Add(new SlideModel
                            {
                                FileName = fileNameNew,
                                Image = relativeImgPath
                            });
                        }
                        else
                        {
                            // lỗi tập tin không hợp lệ !
                            return Json(new { status = true, message = CreateMessage($"Tập tin không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                        }
                    }
                }
                /*
                // code cũ
                for (int idx = 0; idx <= Request.Files.Count - 1; idx++)
                {
                    HttpPostedFileBase imgFile = Request.Files[idx];
                    var imgNewName = $"{Guid.NewGuid()}{Path.GetExtension(imgFile.FileName)}";
                    var relativeImgPath = $"{Path.Combine(_headSlideImageFolderPath, imgNewName)}";
                    imgFile.SaveAs($"{Path.Combine(absoluteFolderPath, imgNewName)}");
                    model.ListSlides.Add(new SlideModel
                    {
                        FileName = imgFile.FileName,
                        Image = relativeImgPath
                    });
                }
                */

                // lưu dữ liệu XML vào [TopSlide.xml]
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                using (var stringwriter = new StringWriter())
                {
                    var serializer = new XmlSerializer(typeof(SlideShowModel));
                    serializer.Serialize(stringwriter, model, ns);
                    var dataHtml = stringwriter.ToString();
                    var isSuccess = SaveXmlConfig(dataHtml, _headSlideShowConfigPath);
                    if (isSuccess)
                    {
                        var resMsg = CreateMessage($"{_slideTilte}", EnumProcessType.Add, EnumMsgIcon.Success);
                        return Json(new { status = true, message = resMsg });
                    }
                }
            }
            var response = CreateMessage($"{_slideTilte}", EnumProcessType.Add, EnumMsgIcon.Error);
            return Json(new { status = true, message = response });

            /*
            if (Request.Files != null && Request.Files.Count > 0)
            {
                var absoluteFolderPath = HostingEnvironment.MapPath(_headSlideImageFolderPath);
                if (string.IsNullOrEmpty(absoluteFolderPath))
                    return Json(new
                    {
                        status = true,
                        message = CreateMessage($"{_headSlideImageFolderPath}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                    });
                if (!string.IsNullOrEmpty(absoluteFolderPath) && !Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                model = HeadSlideShow_ReadXmlConfig();

                for (int idx = 0; idx <= Request.Files.Count - 1; idx++)
                {
                    HttpPostedFileBase imgFile = Request.Files[idx];
                    var imgNewName = $"{Guid.NewGuid()}{Path.GetExtension(imgFile.FileName)}";
                    var relativeImgPath = $"{Path.Combine(_headSlideImageFolderPath, imgNewName)}";

                    imgFile.SaveAs($"{Path.Combine(absoluteFolderPath, imgNewName)}");

                    model.ListSlides.Add(new SlideModel
                    {
                        FileName = imgFile.FileName,
                        Image = relativeImgPath
                    });
                }

                #region Save Data To File Xml

                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");

                using (var stringwriter = new StringWriter())
                {
                    var serializer = new XmlSerializer(typeof(SlideShowModel));
                    serializer.Serialize(stringwriter, model, ns);
                    var dataHtml = stringwriter.ToString();
                    var isSuccess = SaveXmlConfig(dataHtml, _headSlideShowConfigPath);
                    if (isSuccess)
                    {
                        var resMsg = CreateMessage($"{_slideTilte}", EnumProcessType.Add, EnumMsgIcon.Success);
                        return Json(new { status = true, message = resMsg });
                    }
                }

                #endregion
            }

            var response = CreateMessage($"{_slideTilte}", EnumProcessType.Add, EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
            */
        }

        #endregion

        #region Main Skin

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult MainSkin()
        {
            var model = ReadXmlConfig<TemplateModel>(_templateConfigPath) ?? new TemplateModel();

            return PartialView("_MainSkin", new TemplateViewModel { ColorCode = model.MainColor });
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ConfigTemplate(TemplateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_ConfigTemplate", model);
            }

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");

            using (var stringwriter = new StringWriter())
            {
                var templateModel = new TemplateModel
                {
                    MainColor = model.ColorCode
                };
                var serializer = new XmlSerializer(typeof(TemplateModel));
                serializer.Serialize(stringwriter, templateModel, ns);
                var dataXml = stringwriter.ToString();
                var isSuccess = SaveXmlConfig(dataXml, _templateConfigPath);
                if (isSuccess)
                {
                    var resMsg = CreateMessage($"{_configSkinTilte}", EnumProcessType.Edit, EnumMsgIcon.Success);
                    return Json(new { status = true, message = resMsg });
                }
            }

            var response = CreateMessage($"{_configSkinTilte}", EnumProcessType.Edit, EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

        #endregion

        #region Banner CSS

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult BannerCss()
        {
            var model = BannerCss_ReadXmlConfig() ?? new BannerCssViewModel();
            return PartialView("_BannerCss", model);
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult AddBannerCss()
        {
            var model = new BannerCssViewModel();
            return PartialView("_AddBannerCss", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult AddBannerCss(BannerCssViewModel model)
        {
            // kiểm tra phải có ít nhất 1 tập tin
            if (Request.Files == null || Request.Files.Count == 0)
            {
                ModelState.AddModelError("UploadValid", "[Tập tin] bắt buộc nhập");
            }
            else
            {
                ModelState.Remove("UploadValid");
            }
            // valid
            if (!ModelState.IsValid) return PartialView("_BannerCssInfo", model);

            // xử lý tập tin
            if (Request.Files != null && Request.Files.Count > 0)
            {
                var absoluteFolderPath = HostingEnvironment.MapPath(_bannerCssFolderPath);
                if (string.IsNullOrEmpty(absoluteFolderPath))
                {
                    // lỗi thiếu cấu hình thư mục
                    return Json(new { status = true, message = CreateMessage($"Thiếu cấu hình thư mục !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                }
                // tạo thư mục chứa tập tin css
                if (Directory.Exists(absoluteFolderPath) == false)
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }
                // đọc dữ liệu XML hiện có
                model = BannerCss_ReadXmlConfig() ?? new BannerCssViewModel();
                // lưu tập tin lên server
                foreach (string obj in Request.Files)
                {
                    HttpPostedFileBase file = Request.Files[obj] as HttpPostedFileBase;
                    if (file != null && file.ContentLength > 0)
                    {
                        // kiểm tra tập tin hợp lệ (WhiteList, BlackList)
                        var fileExtension = (Path.GetExtension(file.FileName) ?? "").ToLower();
                        if (string.IsNullOrEmpty(fileExtension) == false && _extensionRejects.Contains(fileExtension) == false
                            && _extensionCss.Contains(fileExtension) == true)
                        {
                            // loại bỏ ký tự nhạy cảm
                            var fileName = this.TextSanitized(Path.GetFileNameWithoutExtension(file.FileName)) + fileExtension; // $" a@b_minhtri~  invaid f ile name.. txt" // TEST_CODE
                            // lưu tập tin
                            file.SaveAs(Path.Combine(absoluteFolderPath, fileName));
                            // bổ sung dữ liệu vào XML
                            var item = new BannerCssModel
                            {
                                FileName = fileName,
                                Apply = false
                            };
                            if (!model.ListBannerCss.Exists(o => o.FileName == item.FileName))
                            {
                                model.ListBannerCss.Add(item);
                            }
                        }
                        else
                        {
                            // lỗi tập tin không hợp lệ !
                            return Json(new { status = true, message = CreateMessage($"Tập tin không hợp lệ !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                        }
                    }
                }
                /*
                // code cũ
                for (int idx = 0; idx < Request.Files.Count; idx++)
                {
                    HttpPostedFileBase file = Request.Files[idx];
                    var absoluteFile = Path.Combine(absoluteFolderPath, file.FileName);
                    file.SaveAs(absoluteFile);
                    // bổ sung vào ds dữ liệu
                    var item = new BannerCssModel { FileName = file.FileName, Apply = false };
                    if (!model.ListBannerCss.Exists(o => o.FileName == item.FileName))
                    {
                        model.ListBannerCss.Add(item);
                    }
                }
                */

                // lưu dữ liệu XML vào [BannerCss.xml]
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                using (var stringwriter = new StringWriter())
                {
                    var serializer = new XmlSerializer(typeof(BannerCssViewModel));
                    serializer.Serialize(stringwriter, model, ns);
                    var dataHtml = stringwriter.ToString();
                    var isSuccess = SaveXmlConfig(dataHtml, _bannerCssConfigPath);
                    if (!isSuccess)
                    {
                        return Json(new { status = false, message = CreateMessage("Cập nhật dữ liệu thất bại !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
                    }
                }
            }
            var message = CreateMessage("Tập tin upload thành công.", EnumProcessType.NonFormat, EnumMsgIcon.Success);
            return Json(new { status = true, message });

            /*
            // kiểm tra phải có ít nhất 1 tập tin
            if (Request.Files == null || Request.Files.Count == 0)
            {
                ModelState.AddModelError("UploadValid", "[Tập tin] bắt buộc nhập");
            }
            else
            {
                ModelState.Remove("UploadValid");
            }
            // valid
            if (!ModelState.IsValid) return PartialView("_BannerCssInfo", model);

            // lưu
            if (Request.Files != null && Request.Files.Count > 0)
            {
                // tạo thư mục chứa file css
                var absoluteFolderPath = HostingEnvironment.MapPath(_bannerCssFolderPath);
                if (string.IsNullOrEmpty(absoluteFolderPath))
                {
                    var msg = CreateMessage("Thiếu thiết lập thư mục chứa tập tin !", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    return Json(new { status = false, message = msg });
                }
                if (!string.IsNullOrEmpty(absoluteFolderPath) && !Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }
                // đọc dữ liệu hiện có
                model = BannerCss_ReadXmlConfig() ?? new BannerCssViewModel();
                // lưu file lên server
                for (int idx = 0; idx < Request.Files.Count; idx++)
                {
                    HttpPostedFileBase file = Request.Files[idx];
                    var absoluteFile = Path.Combine(absoluteFolderPath, file.FileName);
                    file.SaveAs(absoluteFile);
                    // bổ sung vào ds dữ liệu
                    var item = new BannerCssModel { FileName = file.FileName, Apply = false };
                    if (!model.ListBannerCss.Exists(o => o.FileName == item.FileName))
                    {
                        model.ListBannerCss.Add(item);
                    }
                }
                // lưu dữ liệu vào XML [BannerCss.xml]
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                using (var stringwriter = new StringWriter())
                {
                    var serializer = new XmlSerializer(typeof(BannerCssViewModel));
                    serializer.Serialize(stringwriter, model, ns);
                    var dataHtml = stringwriter.ToString();
                    var isSuccess = SaveXmlConfig(dataHtml, _bannerCssConfigPath);
                    if (!isSuccess)
                    {
                        var resMsg = CreateMessage($"Cập nhật dữ liệu thất bại !", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                        return Json(new { status = false, message = resMsg });
                    }
                }
            }
            var message = CreateMessage("Tập tin upload thành công.", EnumProcessType.NonFormat, EnumMsgIcon.Success);
            return Json(new { status = true, message });
            */
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult RemoveBannerCss(string filename = "")
        {
            //var absoluteFolderPath = HostingEnvironment.MapPath(_bannerCssFolderPath);
            //var absoluteFile = Path.Combine(absoluteFolderPath, filename);
            //if (!System.IO.File.Exists(absoluteFile))
            //{
            //    return Json(new { status = true, message = CreateMessage($"Tập tin không tồn tại !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });
            //}
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"), filename);
            return PartialView("_DeleteBannerCss", filename);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult DeleteBannerCss(string filename = "")
        {
            var isSuccess = BannerCss_DeleteByFilename(filename);
            var response = CreateMessage($"tập tin {filename}", EnumProcessType.Delete, isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = isSuccess, message = response });
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult ApplyBannerCss(string filename = "")
        {
            var absoluteFolderPath = HostingEnvironment.MapPath(_bannerCssFolderPath);
            var absoluteFile = Path.Combine(absoluteFolderPath, filename);
            if (!System.IO.File.Exists(absoluteFile))
                return Json(new { status = true, message = CreateMessage($"Tập tin không tồn tại !", EnumProcessType.NonFormat, EnumMsgIcon.Error) });

            ViewBag.ConfirmMessage = $"Bạn có chắc muốn chọn áp dụng [{filename}] không ?";
            return PartialView("_ApplyBannerCss", filename);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult UpdateBannerCss(string filename = "")
        {
            var isSuccess = BannerCss_UpdateApplyByFilename(filename);
            var response = CreateMessage($"tập tin {filename}", EnumProcessType.Edit, isSuccess ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = isSuccess, message = response });
        }

        #endregion

        #region Extend Function

        private SlideShowModel HeadSlideShow_ReadXmlConfig()
        {
            var xmlConfigPath = HostingEnvironment.MapPath(_headSlideShowConfigPath);
            if (System.IO.File.Exists(xmlConfigPath) && !string.IsNullOrEmpty(xmlConfigPath))
            {
                using (var reader = XmlReader.Create(xmlConfigPath))
                {
                    var serializer = new XmlSerializer(typeof(SlideShowModel));
                    var slideXml = (SlideShowModel)serializer.Deserialize(reader);
                    if (slideXml == null || slideXml.ListSlides.Count == 0) return null;
                    return slideXml;
                }
            }

            return null;
        }

        private T ReadXmlConfig<T>(string configPath)
        {
            var xmlConfigPath = HostingEnvironment.MapPath(configPath);
            if (System.IO.File.Exists(xmlConfigPath) && !string.IsNullOrEmpty(xmlConfigPath))
            {
                using (var reader = XmlReader.Create(xmlConfigPath))
                {
                    var serializer = new XmlSerializer(typeof(T));
                    var objXml = (T)serializer.Deserialize(reader);
                    if (objXml == null) return default(T);
                    return objXml;
                }
            }

            return default(T);
        }

        /// <summary>
        /// Update Config Xml
        /// </summary>
        /// <param name="data">Data In SlideShowModel</param>
        /// <param name="iTypeAction">1: Edit | 0: Delete</param>
        private bool UpdateHeadSlideShowConfig(string data, int iTypeAction = 0)
        {
            var xmlConfigPath = HostingEnvironment.MapPath(_headSlideShowConfigPath);
            if (string.IsNullOrEmpty(xmlConfigPath)) return false;

            XmlDocument doc = new XmlDocument(); doc.XmlResolver = null;
            doc.Load(xmlConfigPath);

            // get a list of nodes - in this case, I'm selecting all <AID> nodes under
            // the <GroupAIDs> node - change to suit your needs
            XmlNodeList lstSlides = doc.SelectNodes($"/slides/slide[@img='{data}']");
            if (lstSlides?.Count > 0)
            {
                //loop through all slides
                foreach (XmlNode slide in lstSlides)
                {
                    // grab the "id" attribute
                    XmlAttribute imgAttr = slide.Attributes?["img"];

                    // check if that attribute even exists...
                    if (imgAttr != null)
                    {
                        if (iTypeAction == 1) // Update Data
                        {
                            // if yes - read its current value
                            string currentValue = imgAttr.Value;

                            // here, you can now decide what to do - for demo purposes,
                            // I just set the ID value to a fixed value if it was empty before
                            if (string.IsNullOrEmpty(currentValue))
                            {
                                imgAttr.Value = data;
                                break;
                            }
                        }
                        else if (iTypeAction == 0) // Delete Data
                        {
                            slide.ParentNode?.RemoveChild(slide);
                            var absoluteImg = HostingEnvironment.MapPath(data ?? "");
                            if (System.IO.File.Exists(absoluteImg) && !string.IsNullOrEmpty(absoluteImg))
                            {
                                System.IO.File.Delete(absoluteImg);
                            }

                            break;
                        }
                    }
                }
                doc.Save(xmlConfigPath);
            }

            return true;
        }

        /*
        private bool UpdateXmlConfig(string nodePath, string attrName, string newValue, int iTypeAction = 0)
        {
            var xmlConfigPath = HostingEnvironment.MapPath(_fileConfigPath);
            if (string.IsNullOrEmpty(xmlConfigPath)) return false;

            XmlDocument doc = new XmlDocument(); doc.XmlResolver = null;
            doc.Load(xmlConfigPath);

            // get a list of nodes - in this case, I'm selecting all <AID> nodes under the <GroupAIDs> node - change to suit your needs
            XmlNodeList lstNodes = doc.SelectNodes(nodePath);
            if (lstNodes?.Count > 0)
            {
                //loop through all nodes
                foreach (XmlNode node in lstNodes)
                {
                    // grab the "id" attribute
                    XmlAttribute nodeAttr = node.Attributes?[attrName];
                    // check if that attribute even exists...
                    if (nodeAttr != null)
                    {
                        if (iTypeAction == 1) // Update Data
                        {
                            // if yes - read its current value
                            string currentValue = nodeAttr.Value;

                            // here, you can now decide what to do - for demo purposes, I just set the ID value to a fixed value if it was empty before
                            if (string.IsNullOrEmpty(currentValue))
                            {
                                nodeAttr.Value = newValue;
                                break;
                            }
                        }
                        else if (iTypeAction == 0) // Delete Data
                        {
                            node.ParentNode?.RemoveChild(node);
                            break;
                        }
                    }
                }
                doc.Save(xmlConfigPath);
            }

            return true;
        }
        */

        private bool SaveXmlConfig(string dataXml, string xmlFilePath)
        {
            var xmlConfigPath = HostingEnvironment.MapPath(xmlFilePath);
            if (string.IsNullOrEmpty(xmlConfigPath)) return false;

            XmlDocument doc = new XmlDocument(); doc.XmlResolver = null;
            doc.LoadXml(dataXml);
            doc.Save(xmlConfigPath);

            return true;
        }

        /// <summary>
        /// Lấy dữ liệu từ xml
        /// </summary>
        private BannerCssViewModel BannerCss_ReadXmlConfig()
        {
            var xmlConfigPath = HostingEnvironment.MapPath(_bannerCssConfigPath);
            if (!string.IsNullOrEmpty(xmlConfigPath) && System.IO.File.Exists(xmlConfigPath))
            {
                using (var reader = XmlReader.Create(xmlConfigPath))
                {
                    var serializer = new XmlSerializer(typeof(BannerCssViewModel));
                    var dataXml = (BannerCssViewModel)serializer.Deserialize(reader);
                    if (dataXml == null || dataXml.ListBannerCss.Count == 0) return null;
                    return dataXml;
                }
            }
            return null;
        }

        /// <summary>
        /// Xóa Banner CSS theo filename (bao gồm cả file vật lý)
        /// </summary>
        private bool BannerCss_DeleteByFilename(string key)
        {
            var xmlConfigPath = HostingEnvironment.MapPath(_bannerCssConfigPath);
            if (string.IsNullOrEmpty(xmlConfigPath)) return false;
            XmlDocument doc = new XmlDocument(); doc.XmlResolver = null;
            doc.Load(xmlConfigPath);
            // tìm node bằng filename
            XmlNodeList lstNodes = doc.SelectNodes($"/CssBanners/CssFile[@filename='{key}']");
            if (lstNodes?.Count > 0)
            {
                //loop through all nodes
                foreach (XmlNode node in lstNodes)
                {
                    node.ParentNode?.RemoveChild(node);
                    // xóa file vật lý
                    var absoluteFolderPath = HostingEnvironment.MapPath(_bannerCssFolderPath);
                    var absoluteFile = Path.Combine(absoluteFolderPath, key);
                    if (!string.IsNullOrEmpty(absoluteFile) && System.IO.File.Exists(absoluteFile))
                    {
                        System.IO.File.Delete(absoluteFile);
                    }
                    break;
                }
                doc.Save(xmlConfigPath);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Sửa Banner CSS theo filename: cập nhật cột Apply mới
        /// </summary>
        private bool BannerCss_UpdateApplyByFilename(string key)
        {
            var xmlConfigPath = HostingEnvironment.MapPath(_bannerCssConfigPath);
            if (string.IsNullOrEmpty(xmlConfigPath)) return false;
            XmlDocument doc = new XmlDocument(); doc.XmlResolver = null;
            doc.Load(xmlConfigPath);
            // tìm các cột Apply cũ có giá trị [true] sửa thành [false]
            XmlNodeList lstNodes = doc.SelectNodes($"/CssBanners/CssFile[@apply='true']");
            if (lstNodes?.Count > 0)
            {
                foreach (XmlNode node in lstNodes)
                {
                    XmlAttribute nodeAttr = node.Attributes?["apply"];
                    if (nodeAttr != null)
                    {
                        nodeAttr.Value = "false";
                    }
                }
            }
            // tìm cột Apply mới sửa thành [true]
            XmlNode nodeUpdate = doc.SelectSingleNode($"/CssBanners/CssFile[@filename='{key}']");
            if (nodeUpdate != null)
            {
                XmlAttribute attr = nodeUpdate.Attributes?["apply"];
                if (attr != null)
                {
                    attr.Value = "true";
                }
                else
                {
                    return false;
                }
                doc.Save(xmlConfigPath);
                return true;
            }
            return false;
        }

        #endregion
    }
}