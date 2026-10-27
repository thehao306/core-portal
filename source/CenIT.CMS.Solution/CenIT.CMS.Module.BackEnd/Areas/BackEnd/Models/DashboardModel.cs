using CenIT.CMS.Module.BackEnd.Cores.Models.Home;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using System;
using System.Collections.Generic;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models
{
    public class DashboardModel
    {
        public DateTime Thang { get; set; } = DateTime.Today;
        public DateTime? DateStart { get; set; } = null;
        public DateTime? DateEnd { get; set; } = null;
        public string Writer { get; set; } = null;

        // bonus

        public List<TK_Author_CalMoneyModel> ListAuthors = new List<TK_Author_CalMoneyModel>();
        public List<TK_Category_CalNewsModel> ListCategorys = new List<TK_Category_CalNewsModel>();
        public List<TK_LoaiVanBan_CalVanBansModel> ListLoaiVanBans = new List<TK_LoaiVanBan_CalVanBansModel>();

        public List<SysMenuViewModel> MenuGroups { get; set; } = new List<SysMenuViewModel>();
    }

    /*
    public class DashboardDisanModel
    {
        public DateTime Thang { get; set; }

        public int TongSoDiSan { get; set; }
        public List<ThongKeItem> DiSanTheoCap { get; set; } // Ví dụ: Cấp Tỉnh, Quốc gia...
        public List<ThongKeItem> DiSanTheoloai { get; set; } // Ví dụ: Van hoa, Phi Van Hoa
        public int TongDangKyNam { get; set; }
        public List<ThongKeItem> DangKyNamTheoTrangThai { get; set; } 
        public int TongDangKyThang { get; set; }
        public List<ThongKeItem> DangKyThangTheoTrangThai { get; set; }
    }

    public class ThongKeItem
    {
        public string Ten { get; set; }
        public int SoLuong { get; set; }
        public int? SoLuongDangKy { get; set; }
    }
    */
}