using System;
using System.Collections.Generic;
using System.Configuration;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan
{
    public class VbVanBanModel : BaseModel
    {
        public int VBID { get; set; }

        [CustomDisplayName("Title_VanBan_TrichYeu")]
        [CustomRequired]
        public string TieuDe { get; set; }
        public string TieuDeSub { get; set; }

        [CustomDisplayName("Title_VanBan_TomTat")]
        public string TomTat { get; set; }

        [CustomDisplayName("Title_VanBan_NoiDung")]
        public string NoiDung { get; set; }

        [CustomDisplayName("Title_VanBan_TuKhoa")]
        public string TuKhoa { get; set; }

        [CustomDisplayName("Title_VanBan_SoKyHieu")]
        [CustomRequired]
        public string SoKyHieu { get; set; }

        [CustomDisplayName("Title_VanBan_NgayPhatHanh")]
        [CustomRequired]
        public DateTime NgayPhatHanh { get; set; } = DateTime.Today;

        public int NguoiTao { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public int NguoiCapNhat { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        //public string TheLoaiID { get; set; } // không dùng nữa

        [CustomDisplayName("LoaiVanBan_Title")]
        [CustomRequired]
        public int LoaiVanBanID { get; set; }

        [CustomDisplayName("NoiBanHanh_Title")]
        [CustomRequired]
        public int NoiBanHanh { get; set; }

        [CustomDisplayName("NgayHetHieuLuc_Title")]
        public DateTime? NgayHetHieuLuc { get; set; }

        public string TenLoaiVanBan { get; set; }
        public string TenNoiBanHanh { get; set; }
        [CustomDisplayName("ChuyenMuc_Title")]
        public int? ChuyenMucID { get; set; }
        public string TenChuyenMuc { get; set; }

        // bonus

        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionVanBan"] ?? ".pdf,.txt,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.zip,.rar,.jpg,.jpeg,.png,.gif,.mp3,.mp4");

        [CustomDisplayName("LinhVuc_Title")]
        public List<string> SelectedLinhVucIds { get; set; }
        public string LinhVucs { get; set; }        // chuỗi các id: " 6, 7, 11"
        public string TenLinhVucs { get; set; }     // chuỗi các tên: " Đầu tư, Môi trường"

        public List<VbLoaiVanBanModel> ListLoaiVanBans { get; set; } = new List<VbLoaiVanBanModel>();
        public List<VbNoiBanHanhModel> ListNoiBanHanhs { get; set; } = new List<VbNoiBanHanhModel>();
        public List<VbLinhVucModel> ListLinhVucs { get; set; } = new List<VbLinhVucModel>();
        public List<VbChuyenMucModel> ListChuyenMucs { get; set; } = new List<VbChuyenMucModel>();
        public List<VbFileUploadModel> ListFileUploads { get; set; } = new List<VbFileUploadModel>();
        [CustomDisplayName("HeadMenu_LanguageKey")]
        public string LanguageKey { get; set; } = "vi-VN";
    }

    public class VbVanBanMoiModel
    {
        public int VBID { get; set; }
        public string SoKyHieu { get; set; }
        public string TieuDe { get; set; }
        public DateTime NgayPhatHanh { get; set; }
        public long LuotXem { get; set; }
        public long LuotTai { get; set; }
        public string LanguageKey { get;set; }
    }

    public class VbDetailVanBanMoiModel
    {
        public VbVanBanModel Detail { get; set; } = new VbVanBanModel();
        public List<VbVanBanModel> ListVanBan { get; set; }
    }
}