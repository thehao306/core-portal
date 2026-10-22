using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class DocumentModuleConfigModel
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string Title { get; set; } = "Văn Bản Chỉ Đạo Điều Hành";
        public int PageSize { get; set; } = 5;
        public string ViewTemplate { get; set; } = "NewestList"; // NewestList, TabsByOrg, SearchFilter
        public int? LoaiVanBanId { get; set; }

        public List<VbVanBanModel> ListDocuments { get; set; } = new List<VbVanBanModel>();
        public List<VbLoaiVanBanModel> ListCategories { get; set; } = new List<VbLoaiVanBanModel>();
    }
}
