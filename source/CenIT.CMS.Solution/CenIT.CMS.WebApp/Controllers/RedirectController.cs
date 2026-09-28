using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Models;
using TSFramework.Core.Utils;

namespace CenIT.CMS.WebApp.Controllers
{
    [AllowAnonymous]
    public class RedirectController : AppController
    {
        private readonly QTTBNewsCache _newCl;
        private readonly VbVanBanCache _vanBanCache;
        public RedirectController()
        {
            _newCl = new QTTBNewsCache();
            _vanBanCache = new VbVanBanCache();
        }

        string DomainName()
        {
            return HttpContext.Request.Url.Scheme + "://" + HttpContext.Request.Url.Host;
        }
        
        #region Menu ngang 

        public ActionResult ChuyenMuc(string cat_id)
        {
            return Redirect(DomainName() + "/chuyen-muc/" + cat_id);
        }

        #endregion

        #region Tin bài

        // "tin-chi-tiet/id/{id}/{title}" ->  tin-bai/{cate}/{title}-{id}
        public ActionResult ChiTietTinBai(int id, string title)
        {
            var model = _newCl.GetById(id);
            if (model != null)
            {
                string url = DomainName() + "/tin-bai/" + model.CatID + "/" + title + "-" + id;
                return Redirect(url);
            }
            return RedirectToAction("NotFound", "Error");
        }

        #endregion

        #region Văn bản 

        // van-ban-chi-tiet/id/{id} -> VanBan/Detail/{id} 
        public ActionResult ChiTietVB(int id)
        {
            var modelVanBan = _vanBanCache.GetById(id);
            if(modelVanBan != null)
            {
                return Redirect(DomainName() + "/VanBan/Detail/" + id);
            }
            return RedirectToAction("NotFound", "Error");
        }

        #endregion

        //#region Chuyên mục
        //// thong-tin-xay-dung-dang/categoryid/thong-tin-xay-dung-dang -> chuyen-muc/thong-tin-xay-dung-dang
        //public ActionResult ThongTinXayDungDang(string detail)
        //{
        //    if (detail == null)
        //    {
        //        return Redirect(DomainName() + "/chuyen-muc/thong-tin-xay-dung-dang");
        //        //return RedirectToAction("Index", "Category", new { cate = "thong-tin-xay-dung-dang" });
        //    }
        //    return RedirectToAction("NotFound", "Error");
        //}

        //// thong-tin-nghien-cuu/chi-dao-thuong-truc/categoryid/chi-dao-cua-thuong-truc ->  chuyen-muc/chi-dao-cua-thuong-truc
        //public ActionResult ChiDaoThuongTruc(string detail)
        //{
        //    if (detail == null)
        //    {
        //        return Redirect(DomainName() + "/chuyen-muc/chi-dao-cua-thuong-truc");
        //        //return RedirectToAction("Index", "Category", new { cate = "chi-dao-cua-thuong-truc" });
        //    }
        //    return RedirectToAction("NotFound", "Error");
        //}
        //#endregion

        public ActionResult Login(string RedirectRedirect)
        {
            return Redirect(DomainName() + "/Login");
        }
    }
}