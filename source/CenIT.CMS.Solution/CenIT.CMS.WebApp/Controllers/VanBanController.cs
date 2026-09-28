using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using System.Text.RegularExpressions;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class VanBanController : AppController
    {
        private readonly VbVanBanCache _vanBanCache;
        private readonly VbFileUploadCache _vanBanFileCache;
        private readonly VbLinhVucCache _vanbanLinhVucCache;
        private readonly VbNoiBanHanhCache _noiBanHanhCache;
        private readonly SysConfigCache _sysConfigCache;

        public VanBanController()
        {
            PageKey = "van-ban";
            DefaultPanels = new List<Guid?> {
                Guid.Parse("C096157B-B43B-41DC-9B43-17235367A4B1"),
                Guid.Parse("74409A7E-E53A-4235-8C28-11D626857D03")
            };

            _vanBanCache = new VbVanBanCache();
            _vanBanFileCache = new VbFileUploadCache();
            _vanbanLinhVucCache = new VbLinhVucCache();
            _noiBanHanhCache = new VbNoiBanHanhCache();
            _sysConfigCache = new SysConfigCache();
        }

        public ActionResult Index(string id)
        {
            var culture1 = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            var currentCultrue = culture;
            VanBanSearchModel vanBanSearchModel = new VanBanSearchModel();
            if (!string.IsNullOrEmpty(id) && EValid.IsNumberic(id))
            {
                vanBanSearchModel.NoiBanHanhID = int.Parse(id);
            }
            string cm = Request.QueryString["cm"];
            if (!string.IsNullOrEmpty(cm) && EValid.IsNumberic(cm))
            {
                vanBanSearchModel.ChuyenMucID = int.Parse(cm);
            }
            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_VanBan_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_VanBan_PageTitle").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_VanBan_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_VanBan_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return View(vanBanSearchModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get(VanBanSearchModel vanBanSearchModel)
        {
            var culture1 = RouteData.Values["culture"]?.ToString() ?? "vi-vn";
            var search = vanBanSearchModel.TuKhoa;
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = "1",
                OrderDir = "DESC",
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _vanBanCache.Get(out total, dataSearch, vanBanSearchModel, culture);
            foreach (var item in data)
            {
                item.ListFileUploads = _vanBanFileCache.GetByVBID(item.VBID);
            }
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        public FileResult Download(int id)
        {
            var data = _vanBanFileCache.GetById(id);
            if (data != null)
            {
                _vanBanCache.AddDownload(id);
            }
            byte[] fileBytes = data?.NoiDung;
            var fileName = data?.Ten;
            return File(fileBytes, data?.KieuFile, fileName);
        }

        public ActionResult Detail(int id)
        {
            var detailVanBan = new VbDetailVanBanMoiModel();
            int sizeVanBanKhac = int.Parse(ConfigurationManager.AppSettings["NumberOfOtherDocument"] ?? "10") + 1; // sẽ trừ đi 1
            // lấy danh sách top văn bản khác mới nhất theo ngày phát hành
            var dataSearch = new BaseSearchModel
            {
                Search = null,
                Order = "0", // ngày phát hành
                OrderDir = "DESC",
                StartIndex = 0,
                PageSize = sizeVanBanKhac
            };
            int total;
            var data = _vanBanCache.Get(out total, dataSearch, new VanBanSearchModel(),culture);
            if (data != null)
            {
                // loại bỏ văn bản hiện tại
                List<VbVanBanModel> firstTopItems = data.Where(x => x.VBID != id).OrderByDescending(x => x.NgayPhatHanh).Take(sizeVanBanKhac - 1).ToList();
                foreach (var item in firstTopItems)
                {
                    item.ListFileUploads = _vanBanFileCache.GetByVBID(item.VBID);
                }
                detailVanBan.ListVanBan = firstTopItems;
            }

            #region Infor meta
            var anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_VanBan_PageType").ConfigValue;
            TempData["PageTitle"] = _sysConfigCache.GetViaKey("meta_VanBan_PageTitle").ConfigValue;
            TempData["Description"] = _sysConfigCache.GetViaKey("meta_VanBan_Description").ConfigValue;
            TempData["Keywords"] = _sysConfigCache.GetViaKey("meta_VanBan_Keywords").ConfigValue;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion

            var model = _vanBanCache.GetById(id);
            if (model != null)
            {
                model.ListFileUploads = _vanBanFileCache.GetByVBID(id);
                for (int i = 0; i < model.ListFileUploads.Count; i++)
                {
                    var f = _vanBanFileCache.GetById(model.ListFileUploads[i].FileID);
                    if (f.KieuFile.Contains("application/pdf") && f.NoiDung != null)
                    {
                        ViewBag.ImageData += "data:application/pdf;base64," + Convert.ToBase64String(f.NoiDung, 0, f.NoiDung.Length) + "|";
                    }
                }
                ViewBag.Base64Length = ConfigurationManager.AppSettings["FilePdf_Base64"];
                model.ListNoiBanHanhs = _noiBanHanhCache.GetAll();
                detailVanBan.Detail = model;
                // edit meta
                TempData["PageTitle"] = model.TieuDeSub;
                TempData["Description"] = model.TieuDe;
                TempData["Keywords"] = model.SoKyHieu + ", " + model.TenLinhVucs;
                // tăng lượt xem
                _vanBanCache.AddView(id);
            }
            detailVanBan.Detail.TomTat = RemoveTags(detailVanBan.Detail.TomTat);
            return View("Detail", detailVanBan);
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

        public ActionResult TimKiem(string id = null)
        {
            string url = HttpContext.Request.Url.AbsoluteUri;
            var qs = HttpUtility.ParseQueryString(url);
            string tl = qs.Get("tl");
            string bh = qs.Get("bh");
            string n = qs.Get("n");
            string lv = qs.Get("lv");
            string q = qs.Get("q");
            string cm = qs.Get("cm");

            int loaiVanBanID = 0, noiBanHanhID = 0, nam = 0, linhVucID = 0, chuyenMucID = 0;
            if (!string.IsNullOrEmpty(tl) && EValid.IsNumberic(tl)) int.TryParse(tl, out loaiVanBanID);
            if (!string.IsNullOrEmpty(bh) && EValid.IsNumberic(bh)) int.TryParse(bh, out noiBanHanhID);
            if (!string.IsNullOrEmpty(n) && EValid.IsNumberic(n)) int.TryParse(n, out nam);
            if (!string.IsNullOrEmpty(lv) && EValid.IsNumberic(lv)) int.TryParse(lv, out linhVucID);
            if (!string.IsNullOrEmpty(cm) && EValid.IsNumberic(cm)) int.TryParse(cm, out chuyenMucID);

            VanBanSearchModel vanBanSearchModel = new VanBanSearchModel
            {
                LoaiVanBanID = loaiVanBanID,
                NoiBanHanhID = noiBanHanhID,
                Nam = nam,
                LinhVucID = linhVucID,
                ChuyenMucID = chuyenMucID,
                TuKhoa = q
            };

            return View("Index", vanBanSearchModel);
        }
    }
}