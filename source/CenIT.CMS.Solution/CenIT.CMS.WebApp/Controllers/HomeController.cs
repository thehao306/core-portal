using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.WebApp.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.BaseApps;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class HomeController : AppController
    {
        private readonly SysPageCache _pageCl;
        private readonly SysPagePanelCache _panelCl;
        private readonly SysPagePanelControlCache _controlCl;
        //private readonly QTTBDangKyNhanTinCache _qttbdangkynhantinCl;
        private readonly SysRegisterNewsCache _sysRegisterNewsCache;
        private readonly SysConfigCache _sysConfigCache;

        //Set đường dẫn cho file shortcut
        private readonly string _albumFolderPath = ConfigurationManager.AppSettings["AppAlbumFolder_Path"];

        public HomeController()
        {
            _pageCl = new SysPageCache();
            _panelCl = new SysPagePanelCache();
            _controlCl = new SysPagePanelControlCache();
            //_qttbdangkynhantinCl = new QTTBDangKyNhanTinCache();
            _sysRegisterNewsCache = new SysRegisterNewsCache();
            _sysConfigCache = new SysConfigCache();
        }

        [HttpGet]
        public ActionResult Index(string id = "trang-chu")
        {
            var culture = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            // var culture = CultureHelper.GetCultureFromUrl();
            SysPageModel pageModel = _pageCl?.GetByKey(id) ?? _pageCl?.GetHomePage() ?? new SysPageModel
            {
                PageId = Guid.Empty,
                PageKey = id,
                PageName = "Cổng Thông Tin Điện Tử Trung Tâm",
                ListPanels = new List<SysPagePanelModel>(),
                ControlsViaPanel = new Dictionary<Guid?, List<SysPagePanelControlModel>>()
            };
            ViewBag.Title = $"{pageModel?.PageName ?? "Cổng Thông Tin Điện Tử"}";
            pageModel.ListPanels = _panelCl?.GetViaPage(pageModel.PageId) ?? new List<SysPagePanelModel>();
            if (pageModel.ControlsViaPanel == null)
            {
                pageModel.ControlsViaPanel = new Dictionary<Guid?, List<SysPagePanelControlModel>>();
            }

            pageModel.ListPanels.ForEach(p =>
            {
                var controls = _controlCl?.GetViaPanel(pageModel.PageId, p.PanelId) ?? new List<SysPagePanelControlModel>();
                if (controls.Count > 0)
                {
                    if (pageModel.ControlsViaPanel.ContainsKey(p.PanelId))
                    {
                        pageModel.ControlsViaPanel[p.PanelId] = controls;
                    }
                    else
                    {
                        pageModel.ControlsViaPanel.Add(p.PanelId, controls);
                    }
                }
            });

            ViewBag.Controls = LstControls;

            #region Infor Meta
            var anhDaiDien = _sysConfigCache?.GetViaKey("meta_image_default")?.ConfigValue ?? "";
            TempData["PageType"] = _sysConfigCache?.GetViaKey("meta_Home_PageType")?.ConfigValue ?? "website";
            TempData["PageTitle"] = _sysConfigCache?.GetViaKey("meta_Home_PageTitle")?.ConfigValue ?? "Cổng Thông Tin Điện Tử";
            TempData["Description"] = _sysConfigCache?.GetViaKey("meta_Home_Description")?.ConfigValue ?? "";
            TempData["Keywords"] = _sysConfigCache?.GetViaKey("meta_Home_Keywords")?.ConfigValue ?? "";
            TempData["Url"] = Request.Url?.AbsoluteUri ?? "";
            TempData["SiteName"] = Request.Url?.Host ?? "";
            TempData["Image"] = $"{Request.Url?.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url?.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache?.GetViaKey("meta_ImageHeight")?.ConfigValue ?? "630";
            TempData["ImageWidth"] = _sysConfigCache?.GetViaKey("meta_ImageWidth")?.ConfigValue ?? "1200";
            TempData["Copyright"] = _sysConfigCache?.GetViaKey("meta_Copyright")?.ConfigValue ?? "";
            TempData["FaceboolAppId"] = _sysConfigCache?.GetViaKey("meta_FB_AppID")?.ConfigValue ?? "";
            #endregion

            return View(pageModel);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult RenderModule(string widgetId)
        {
            var listModulesHtml = new List<PanelModuleHtmlModel>();
            if (MappingModuleWidget.Count == 0) InitModulePanel();
            if (!MappingModuleWidget.ContainsKey(widgetId)) return Json(null, JsonRequestBehavior.AllowGet);
            string moduleName = null;
            var listModules = MappingModuleWidget[widgetId];
            foreach (var module in listModules)
            {
                Assembly asm;
                try
                {
                    moduleName = module?.ModuleName;
                    asm = module?.AssemblyName != null ? Assembly.Load(module.AssemblyName) : null;
                }
                catch
                {
                    asm = null;
                }

                string dataModuleHtml;
                if (asm == null || string.IsNullOrEmpty(module.MainController))
                {
                    dataModuleHtml = string.Empty;
                }
                else
                {
                    var moduleController = ControllerBuilder.Current.GetControllerFactory()
                        .CreateController(ControllerContext.RequestContext, module.MainController) as BaseController;
                    if (moduleController == null)
                    {
                        dataModuleHtml = string.Empty;
                    }
                    else
                    {
                        moduleController.ControllerContext =
                            new ControllerContext(Request.RequestContext, moduleController);
                        dataModuleHtml = RenderPartialToString(moduleController, $@"~/Views/{module.ModuleView}",
                            null, ViewData, TempData);
                        //dataModuleHtml = RenderPartialToString(moduleController, $@"~/Views/{moduleName}/_View.cshtml",
                        //    null, ViewData, TempData);
                    }
                }

                listModulesHtml.Add(new PanelModuleHtmlModel
                {
                    ModuleHtml = dataModuleHtml,
                    ModuleName = moduleName,
                    ModuleId = module.ModuleId,
                    OrderBy = module.OrderBy
                });
            }

            return Json(listModulesHtml, JsonRequestBehavior.AllowGet);
        }

        #region ĐĂNG KÝ NHẬN TIN

        /// <summary>
        /// Hiển thị form thêm đăng ký nhận tin
        /// </summary>
        /// <returns></returns>
        [AjaxOnly]
        [HttpGet]
        public ActionResult AddRegister()
        {
            var model = new RegisterNewsModel();
            return PartialView("_RegisterNews", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(RegisterNewsModel model)
        {
            string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
            Regex regex = new Regex(strRegex);

            if (string.IsNullOrWhiteSpace(model.EmailRegister) || !regex.IsMatch(model.EmailRegister))
            {
                ModelState.AddModelError("EmailRegister", "Email không hợp lệ");
                return PartialView("_RegisterNewsView", model);
            }

            if (!ModelState.IsValid)
            {
                return PartialView("_RegisterNewsView", model);
            }

            // var saved = _qttbdangkynhantinCl.Save(model.EmailRegister);
            var saved = _sysRegisterNewsCache.Save(new SysRegisterNewsModel { Email = model.EmailRegister });
            if (saved > 0)
            {
                //gửi mail thông báo đăng ký thành công
                model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                model.LinkCancel = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "") + "/Home/CancelRegister/" + model.EmailRegister;
                var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(HostingEnvironment.MapPath(@"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateRegisterForNews.cshtml"), model);

                AppProcessor.Mailer.PushEmail(new List<MailModel>
                {
                    new MailModel
                    {
                        Subject = $"{AppProcessor.Messagor.GetMessage("MailSubject_RegisterNews_Message")}",
                        To = new List<string> { model.EmailRegister },
                        Body = mailBodyHtml,
                        IsBodyHtml = true,
                        DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                        DicImgs = new Dictionary<string, byte[]>
                        {
                            {
                                "LogoApp",
                                System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                            }
                        }
                    }
                });
            }
            else if (saved == -2)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"Email [{model.EmailRegister}]", EnumProcessType.DataExisted, EnumMsgIcon.Error)
                });
            }

            var response = CreateMessage($"Email [{model.EmailRegister}]", EnumProcessType.Add, saved > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = (saved > 0), message = response });
        }

        /// <summary>
        /// Hủy đăng ký nhận tin (nút trên web-form)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(RegisterNewsModel model)
        {
            string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
            Regex regex = new Regex(strRegex);
            if (string.IsNullOrWhiteSpace(model.EmailRegister) || !regex.IsMatch(model.EmailRegister))
            {
                ModelState.AddModelError("EmailRegister", "Email không hợp lệ");
                return PartialView("_RegisterNewsView", model);
            }

            //var deleted = _qttbdangkynhantinCl.Delete(model.EmailRegister);
            var deleted = _sysRegisterNewsCache.DeleteByEmail(model.EmailRegister);
            if (deleted > 0)
            {
                //gửi mail thông báo hủy thành công
                model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                    HostingEnvironment.MapPath(@"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateCancelRegisterNews.cshtml"), model);

                AppProcessor.Mailer.PushEmail(new List<MailModel>
                {
                    new MailModel
                    {
                        Subject =$"{AppProcessor.Messagor.GetMessage("MailSubject_CancelRegisterNews_Message")}",
                        To = new List<string>
                        {
                            model.EmailRegister
                        },
                        Body = mailBodyHtml,
                        IsBodyHtml = true,
                        DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                        DicImgs = new Dictionary<string, byte[]>
                        {
                            {
                                "LogoApp",
                                System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                            }
                        }
                    }
                });
            }
            else if (deleted == -2)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"Email [{model.EmailRegister}]", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            var response = CreateMessage($"Email [{model.EmailRegister}]", EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = (deleted > 0), message = response });
        }

        /// <summary>
        /// Hủy đăng ký nhận tin (link hủy trong nội dung email)
        /// </summary>
        /// <param name="id">email cần xóa</param>
        /// <returns></returns>
        public ActionResult CancelRegister(string id)
        {
            try
            {
                string strRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
                Regex regex = new Regex(strRegex);
                string mail = (id ?? "").Trim();
                if (string.IsNullOrWhiteSpace(mail) || !regex.IsMatch(mail))
                {
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                //var deleted = _qttbdangkynhantinCl.Delete(mail);
                var deleted = _sysRegisterNewsCache.DeleteByEmail(mail);
                if (deleted > 0)
                {
                    RegisterNewsModel model = new RegisterNewsModel();
                    model.EmailRegister = id;
                    // gửi email thông báo hủy thành công
                    model.HostUrl = Request.Url.AbsoluteUri.Replace(Request.Url.PathAndQuery, "");
                    var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                        HostingEnvironment.MapPath(@"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateCancelRegisterNews.cshtml"), model);

                    AppProcessor.Mailer.PushEmail(new List<MailModel>
                    {
                        new MailModel
                        {
                            Subject =$"{AppProcessor.Messagor.GetMessage("MailSubject_CancelRegisterNews_Message")}",
                            To = new List<string>
                            {
                                model.EmailRegister
                            },
                            Body = mailBodyHtml,
                            IsBodyHtml = true,
                            DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                            DicImgs = new Dictionary<string, byte[]>
                            {
                                {
                                    "LogoApp",
                                    System.IO.File.ReadAllBytes($"{Server.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                                }
                            }
                        }
                    });
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }

        #endregion

        //// Tạo shortcut
        public FileResult urlShortcutToDesktop()
        {
            string rawHost = Request.Url != null ? Request.Url.Host : "portal.gov.vn";
            string safeHost = Regex.Replace(rawHost ?? "portal.gov.vn", @"[^a-zA-Z0-9\.\-]", "");
            if (string.IsNullOrWhiteSpace(safeHost)) safeHost = "portal.gov.vn";
            string fileName = safeHost + ".url";
            string shortcutContent = "[InternetShortcut]\r\nURL=https://" + safeHost + "/\r\n";
            byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(shortcutContent);
            return File(byteArray, "application/octet-stream", fileName);
        }
    }
}