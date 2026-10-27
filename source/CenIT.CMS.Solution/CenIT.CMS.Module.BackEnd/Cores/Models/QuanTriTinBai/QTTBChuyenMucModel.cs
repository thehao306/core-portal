using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBChuyenMucModel : BaseModel
    {
        public QTTBChuyenMucModel()
        {
            ListArticles = new List<QTTBNewsModel>();
            LstPortals = new List<SelectListItem>();
        }

        [CustomRequired]
        [CustomDisplayName("QuanTriTinBai_CatID")]
        public string CatID { get; set; }
        [CustomRequired]
        [CustomDisplayName("QuanTriTinBai_CatName")]
        public string CatName { get; set; }
        public string CatView { get; set; }
        public List<QTTBDanhSachCategoryModel> LstParentID = new List<QTTBDanhSachCategoryModel>();
        public List<SelectListItem> LstPortals { get; set; }
        public string ParentID { get; set; }
        public string Description { get; set; }
        public int OrderNumber { get; set; }
        public int DesktopListID { get; set; }
        public int DesktopViewID { get; set; }
        public int NewsID { get; set; }
        public int PortalID { get; set; }
        public string PortalCode { get; set; }
        public string PortalName { get; set; }
        public int TotalNews { get; set; }
        public string CategoryCode { get; set; }
        public bool PublicRss { get; set; }
        public bool Visible { get; set; }
        public int CatLevel { get; set; } // cấp chuyên mục (đa cấp)
        public List<QTTBNewsModel> ListArticles { get; set; }
        public List<QTTBChuyenMucModel> ListCatRecur { get; set; } = new List<QTTBChuyenMucModel>(); // ds chuyên mục đa cấp

        // link đến ds bài viết của chuyên mục
        private string _CatNewsLink = "";
        public string CatNewsLink
        {
            get
            {
                if (_CatNewsLink == null || _CatNewsLink.Trim() == "")
                {
                    _CatNewsLink = "/chuyen-muc/" + this.CatID;
                }
                return _CatNewsLink;
            }
            set
            {
                _CatNewsLink = value;
            }
        }
    }
}
