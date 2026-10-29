using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader
{
    public class MenuHeaderModel : BaseModel
    {
        public MenuHeaderModel()
        {
            ListMenus = new List<SelectListItem>();
        }

        public int Menu_ID { get; set; }

        [CustomDisplayName("HeadMenu_Icon")]
        public string Icon { get; set; } = "fas fa-heart";

        [CustomRequired]
        [CustomDisplayName("HeadMenu_Name")]
        public string NameMenu { get; set; }
        public string NameView { get; set; }

        public List<MenuHeaderGetAllModel> LstParentID = new List<MenuHeaderGetAllModel>();

        public List<SelectListItem> ListMenus { get; set; }

        [CustomDisplayName("HeadMenu_Parent")]
        public int? ParentID { get; set; } = 0;

        [CustomRequired]
        [CustomDisplayName("HeadMenu_StatusShow")]
        public int? IsShowIcon { get; set; } = 3;

        [CustomDisplayName("HeadMenu_Url")]
        public string LinkURL { get; set; }

        [CustomDisplayName("HeadMenu_Position")]
        public double? Position { get; set; } = 1.0;

        [CustomRequired]
        [CustomDisplayName("HeadMenu_UseFor")]
        public string UseFor { get; set; }

        //Danh sach chuyen muc
        public List<QTTBChuyenMucModel> chuyenMucs = new List<QTTBChuyenMucModel>();

        //Chuyen muc
        public string catid { get; set; } = "";

        //Trang
        public List<SysPageModel> sysPages { get; set; } = new List<SysPageModel>();
        public string PageKey { get; set; } = "";

        //Nơi ban hành văn bản
        public List<VbNoiBanHanhModel> noiBanHanhVBs { get; set; } = new List<VbNoiBanHanhModel>();
        public int? NoiBanHanh_ID { get; set; } = 0;

        [CustomDisplayName("HeadMenu_LanguageKey")]
        public string LanguageKey { get; set; } = "vi-VN";

        [CustomDisplayName("HeadMenu_PortalId")]
        public int? PortalId { get; set; } = 0;
    }
}