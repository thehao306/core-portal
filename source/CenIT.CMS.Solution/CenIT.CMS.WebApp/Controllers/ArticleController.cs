using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.WebApp.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class ArticleController : AppController
    {
        private readonly string _newsRecordsPath = ConfigurationManager.AppSettings["Record_News_Path"]; // /Contents/records/
        private readonly QTTBChuyenMucCache _cateCl;
        private readonly QTTBNewsCache _newCl;
        private readonly QTTBNewsBiz _newBL;
        private readonly QTTBNewsRelatedCache _newsRelatedCache;
        private readonly QTTBQuanLyTagCache _tagCl;
        private readonly QTTBMucLucCache _muclucCl;
        private readonly DSVH_DiSanVanHoaCache _dsvhCache;
        private readonly Cate_TinTaiChinhCache _tinTaiChinhCache;
        private readonly SysConfigCache _sysConfigCache;
        private readonly Cate_LoaiHinhDiTichCache _loaiHinhDiTichCache;
        private readonly Cate_DiaBanCache _daiaBanCache;

        public ArticleController()
        {
            PageKey = "tin-bai";
            DefaultPanels = new List<Guid?>
            {
                Guid.Parse("54DB1732-83E9-4EC3-9AC1-8D60778C39FC"),
                Guid.Parse("DABB7C56-E362-4473-B32A-ACD17DB8F39F")
            };
            _cateCl = new QTTBChuyenMucCache();
            _newCl = new QTTBNewsCache();
            _newsRelatedCache = new QTTBNewsRelatedCache();
            _tagCl = new QTTBQuanLyTagCache();
            _muclucCl = new QTTBMucLucCache();
            _sysConfigCache = new SysConfigCache();
            _newBL = new QTTBNewsBiz();
            _dsvhCache = new DSVH_DiSanVanHoaCache();
            _tinTaiChinhCache = new Cate_TinTaiChinhCache();
            _loaiHinhDiTichCache = new Cate_LoaiHinhDiTichCache();
            _daiaBanCache = new Cate_DiaBanCache();
        }

        #region Chi tiết tin bài

        public ActionResult Index(string cate = null, string article = null)
        {
            var sArticleInfo = EString.GetValueFromStringBaseOnTemplate("(.*?)", article)?[0];
            var sptInfos = sArticleInfo.Split('-');
            var articleId = int.Parse(sptInfos[sptInfos.Length - 1]);
            ArticleModel articleModel = null;
            /* // bỏ phần xử lý articleType
            string articleType = "tinbai";
            if (cate == "disanvanhoa")
            {
                articleModel = _dsvhCache.GetViewArticleById(articleId, culture);
                articleType = "disanvanhoa";
                var lhdsId = string.Empty;
                var dbId = string.Empty;

                if (!string.IsNullOrEmpty(articleModel.LoaiDiSanVH_IDs))
                {
                    var listLHDSVH = _loaiHinhDiTichCache.GetAll().Where(x => x.SuDung == true).ToList();

                    var idListLHDSVH = articleModel.LoaiDiSanVH_IDs
                        .Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => int.Parse(x.Trim()))
                        .ToList();

                    if (idListLHDSVH != null && idListLHDSVH.Count > 0)
                    {
                        lhdsId = idListLHDSVH.FirstOrDefault().ToString();
                    }

                    string tenLoaiDiSanVH = string.Join(", ",
                        listLHDSVH
                            .Where(x => idListLHDSVH.Contains(x.LoaiDiSanVH_ID))
                            .Select(x => x.TenLoaiDiSanVH));

                    articleModel.TenLoaiDiSanVH = tenLoaiDiSanVH;
                }

                if (!string.IsNullOrEmpty(articleModel.DiaBan_IDs))
                {
                    var listDB = _daiaBanCache.GetAll().Where(x => x.HienThi == true).ToList();

                    var idListDB = articleModel.DiaBan_IDs
                        .Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => int.Parse(x.Trim()))
                        .ToList();

                    if (idListDB != null && idListDB.Count > 0)
                    {
                        dbId = idListDB.FirstOrDefault().ToString();
                    }

                    string tenDiaBan = string.Join(", ",
                        listDB
                            .Where(x => idListDB.Contains(x.DiaBan_ID))
                            .Select(x => x.TenDiaBan));

                    articleModel.TenDiaBan = tenDiaBan;
                }

                articleModel.BreadCumUrl = "/" + culture + "/di-san-van-hoa/danh-sach?" + $"db={articleModel.DiaBan_ID}&cdt={articleModel.CapDiTich_ID}&ldt={lhdsId}&tk=";


            }
            else if (cate == "tintaichinh")
            {
                articleModel = _tinTaiChinhCache.GetViewById(articleId, culture);
                articleType = "tintaichinh";
            }
            else
            {
                articleModel = _newCl.GetViewById(articleId, culture);
                articleType = "tinbai";
            }
            */
            articleModel = _newCl.GetViewById(articleId, culture);

            if (articleModel == null)
            {
                return View(articleModel);
            }

            if (articleModel.StatusType != 1 || articleModel.ScheduleDate > DateTime.Now)
            {
                return RedirectToAction("NotFound", "Error");
            }

            if (articleModel.Infographic)
            {
                return RedirectToAction("Index", "Infographic", new { id = article });
            }

            articleModel.CatName = _cateCl.GetById(articleModel.CatID)?.CatName;
            // add 1 view
            var add1View = new QTTBNewsModel();
            add1View.ID = articleModel.ID;
            _newCl.UpdateTotalView(add1View);
            articleModel.CatTitle = cate;
            // ds tin lien quan
            int iTotal;
            articleModel.ListRelatedArticles = _newsRelatedCache.Get(out iTotal, new QTTBNewsRelatedSearchModel { NewsID = articleId });
            //articleModel.ListTinCuHons = _newCl.GetRelatedNews(articleId, articleType, 10, culture); // top tin di sản
            articleModel.ListTinCuHons = _newsRelatedCache.DS10TinCungChuyenMuc(articleModel.ID); // top 10 tin mới và cũ
            articleModel.ListMucLucs = _muclucCl.GetMenuMucLucByUniqueKey(articleModel.UniqueKey);
            var dsTagHienThi = new List<QTTBQuanLyTagModel>();
            if (articleModel.Tags != "")
            {
                string[] dsTags = articleModel.Tags.Split(',');
                var allTags = _tagCl.GetAll();
                foreach (var tag in allTags)
                {
                    if (dsTags.Contains(tag.Tags_ID.ToString()))
                    {
                        var tagAdd = new QTTBQuanLyTagModel
                        {
                            TagsName = tag.TagsName,
                            Tags_ID = tag.Tags_ID
                        };
                        dsTagHienThi.Add(tagAdd);
                    }
                }
            }
            articleModel.ListTags = dsTagHienThi;
            articleModel.DiemTrungBinh = articleModel.SoLuotDanhGia == 0 ? 0 : (float)articleModel.TongDiem / (float)articleModel.SoLuotDanhGia;
            ViewBag.Title = articleModel.Headline;

            // lấy ds chuyên mục đệ quy
            articleModel.ListChuyenMucs = _cateCl.GetRecurByID(articleModel.CatID);

            string anhDaiDien;

            if (articleModel.ImageFbUrl.Length == 0)
            {
                if (articleModel.ImageUrl.Length == 0)
                {
                    anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
                }
                else
                {
                    anhDaiDien = articleModel.ImageUrl;
                }
            }
            else
            {
                anhDaiDien = articleModel.ImageFbUrl;
            }

            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Article_PageType").ConfigValue;
            TempData["PageTitle"] = articleModel.Headline;
            TempData["Description"] = articleModel.Description;
            TempData["Keywords"] = articleModel.KeyWords;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;

            // kiem tra bai viet do co audio chua
            string hasRecord = "";
            var hostRercodsPath = HostingEnvironment.MapPath(@"/Contents/records");
            var fileRercod = Path.Combine(hostRercodsPath, articleModel.UniqueKey + ".mp3");
            if (System.IO.File.Exists(fileRercod))
            {
                hasRecord = Path.Combine(_newsRecordsPath, articleModel.UniqueKey + ".mp3");
            }
            ViewBag.HasRecord = hasRecord;
            return View(articleModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="article">pattern: [^0-9a-zA-Z]+-{articleId}</param>
        /// <returns></returns>
        public ActionResult Detail(string article)
        {
            var sArticleInfo = EString.GetValueFromStringBaseOnTemplate("(.*?)", article)?[0];
            var sptInfos = sArticleInfo.Split('-');
            var articleId = int.Parse(sptInfos[sptInfos.Length - 1]);
            var articleModel = _newCl.GetById(articleId);

            // add 1 view
            _newCl.UpdateTotalView(articleModel);

            // ds tin lien quan
            int iTotal;
            articleModel.ListRelatedArticles = _newsRelatedCache.Get(out iTotal, new QTTBNewsRelatedSearchModel { NewsID = articleId });
            articleModel.ListTinCuHons = _newsRelatedCache.DS10TinCungChuyenMuc(articleModel.ID); // top 10 tin mới và cũ
            articleModel.ListMucLucs = _muclucCl.GetMenuMucLucByUniqueKey(articleModel.UniqueKey);
            var dsTagHienThi = new List<QTTBQuanLyTagModel>();
            if (articleModel.Tags != "")
            {
                string[] dsTags = articleModel.Tags.Split(',');
                var allTags = _tagCl.GetAll();
                foreach (var tag in allTags)
                {
                    if (dsTags.Contains(tag.Tags_ID.ToString()))
                    {
                        var tagAdd = new QTTBQuanLyTagModel
                        {
                            TagsName = tag.TagsName,
                            Tags_ID = tag.Tags_ID
                        };
                        dsTagHienThi.Add(tagAdd);
                    }
                }
            }
            articleModel.ListTags = dsTagHienThi;
            articleModel.DiemTrungBinh = articleModel.SoLuotDanhGia == 0 ? 0 : (float)articleModel.TongDiem / (float)articleModel.SoLuotDanhGia;
            #region Infor Meta
            string anhDaiDien;
            if (articleModel.ImageFbUrl.Length == 0)
            {
                if (articleModel.ImageUrl.Length == 0)
                {
                    anhDaiDien = _sysConfigCache.GetViaKey("meta_image_default").ConfigValue;
                }
                else
                {
                    anhDaiDien = articleModel.ImageUrl;
                }
            }
            else
            {
                anhDaiDien = articleModel.ImageFbUrl;
            }

            TempData["PageType"] = _sysConfigCache.GetViaKey("meta_Article_PageType").ConfigValue;
            TempData["PageTitle"] = articleModel.Headline;
            TempData["Description"] = articleModel.Description;
            TempData["Keywords"] = articleModel.KeyWords;
            TempData["Url"] = Request.Url.AbsoluteUri;
            TempData["SiteName"] = Request.Url.Host;
            TempData["Image"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageSecureUrl"] = $"{Request.Url.GetLeftPart(System.UriPartial.Authority)}{anhDaiDien}";
            TempData["ImageHeight"] = _sysConfigCache.GetViaKey("meta_ImageHeight").ConfigValue;
            TempData["ImageWidth"] = _sysConfigCache.GetViaKey("meta_ImageWidth").ConfigValue;
            TempData["Copyright"] = _sysConfigCache.GetViaKey("meta_Copyright").ConfigValue;
            TempData["FaceboolAppId"] = _sysConfigCache.GetViaKey("meta_FB_AppID").ConfigValue;
            #endregion
            return PartialView("_Detail", articleModel);
        }

        #endregion

        #region Đánh giá bài viết
        /// <summary>
        /// Đánh giá bài viết
        /// </summary>
        /// <param name="model"></param>
        /// <param name="DiemDanhGia"></param>
        /// <returns></returns>
        public ActionResult DanhGia(int ID, int diemDanhGia)
        {
            if (GetValueOfCookie(ID.ToString()) == "")
            {
                SetCookie(ID.ToString(), diemDanhGia.ToString());
                _newCl.DanhGia(ID, diemDanhGia);

                var data = _newBL.GetById(ID);
                data.DiemTrungBinh = (float)data.TongDiem / (float)data.SoLuotDanhGia;
                return Json(new { status = true, DiemTrungBinh = data.DiemTrungBinh });
            }
            return Json(new { status = false });
        }

        // Set Cookie
        public void SetCookie(string name, string value)
        {
            HttpCookie cookie = new HttpCookie(name);
            cookie.Value = value;
            Response.Cookies.Add(cookie);
        }

        // Get Cookie
        string GetValueOfCookie(string name)
        {
            string value = "";
            HttpCookie reqCookies = Request.Cookies[name];
            if (reqCookies != null)
            {
                value = reqCookies.Value;
            }
            return value;
        }
        #endregion

        #region In bài viết
        /// <summary>
        /// Format bản in tin bài theo template PrintArticle
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public ActionResult PrintHtml(int ID)
        {
            var modelPrint = new PrintArticleModel();
            modelPrint.TinBai = _newCl.GetById(ID);
            modelPrint.host = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            //modelPrint.TinBai.DetailLink = modelPrint.host + modelPrint.TinBai.DetailLink;
            string htmlNews = RenderViewToString(ControllerContext, "PrintArticle", modelPrint);
            return Json(new { status = true, htmlNews = htmlNews });
        }
        #endregion
    }
}
