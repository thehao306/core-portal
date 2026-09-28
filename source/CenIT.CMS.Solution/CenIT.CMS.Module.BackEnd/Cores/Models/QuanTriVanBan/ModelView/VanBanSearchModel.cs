using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView
{
    public class VanBanSearchModel : BaseModel
    {
        public int Nam { get; set; }
        public int LoaiVanBanID { get; set; }
        public int NoiBanHanhID { get; set; }
        public int LinhVucID { get; set; }
        public int ChuyenMucID { get; set; }
        public string TuKhoa { get; set; }
        public DateTime? DateStart { get; set; } = DateTime.Today;
        public DateTime? DateEnd { get; set; } = DateTime.Today;

        public List<VbNamPhatHanhModel> ListNamPhatHanhs { get; set; }
        public List<VbLoaiVanBanModel> ListLoaiVanBans { get; set; }
        public List<VbNoiBanHanhModel> ListNoiBanHanhs { get; set; }
        public List<VbLinhVucModel> ListLinhVucs { get; set; }
        public List<VbChuyenMucModel> ListChuyenMucs { get; set; }

        public string LanguageKey { get; set; }

        public List<SelectListItem> lstNgonNgu { get; set; } = new List<SelectListItem>()
        {
             new SelectListItem
            {
                Text = "Tiếng Việt",
                Value = "vi-vn"
            },
                new SelectListItem
            {
                Text = "Tiếng Anh",
                Value = "en-us"
            }
        };

        public string JsonData { get; set; }
    }
}