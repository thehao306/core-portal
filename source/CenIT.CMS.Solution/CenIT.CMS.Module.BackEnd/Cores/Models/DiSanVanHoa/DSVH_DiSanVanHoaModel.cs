using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class DSVH_DiSanVanHoaModel : BaseSearchModel
    {
        //ID 
        public int ID { get; set; }
        //Feature 
        public int Feature { get; set; }
        //LanguageKey 
        [CustomRequired]
        [CustomDisplayName("HeadMenu_LanguageKey")]
        public string LanguageKey { get; set; } = "vi-VN";
        //Album_ID 
        [CustomDisplayName("Album_Title")]
        public int Album_ID { get; set; }

        public List<Media_AlbumModel> Albums { get; set; }
        public bool IsSaveLocalTMDSVH { get; set; }
        public HttpPostedFileBase AudioFileBaseTMDSVH { get; set; }
        public string UploadExtensionsTMDSVH { get; set; } = (ConfigurationManager.AppSettings["ExtensionAudio"] ?? ".mp3");
        public string FileNameTMDSVH { get; set; }

        public string DuongDanAudioTMDSVH { get; set; }

        public bool IsSaveLocalTMDT { get; set; }
        public HttpPostedFileBase AudioFileBaseTMDT { get; set; }
        public string UploadExtensionsTMDT { get; set; } = (ConfigurationManager.AppSettings["ExtensionAudio"] ?? ".mp3");
        public string FileNameTMDT { get; set; }

        public string DuongDanAudioTMDT { get; set; }

        public string PathURL { get; set; }

        //Reason 
        public string Reason { get; set; }
        //CapDiTich_ID 
        [CustomRequired]
        [CustomDisplayName("TenCapDiTich_Label")]
        public int CapDiTich_ID { get; set; }

        public string TenCapDiTich { get; set; }
        public string TenDiaBan { get; set; }
        //DiaBan_ID 
        [CustomDisplayName("TenDiaBan_Label")]
        public int DiaBan_ID { get; set; }
        //LoaiDiSanVH_IDs 
        [CustomRequired]
        [CustomDisplayName("TenLoaiHinhDiTich_Label")]
        public string LoaiDiSanVH_IDs { get; set; }
        [CustomRequired]
        [CustomDisplayName("TenDiaBan_Label")]
        public string DiaBan_IDs { get; set; }
        //FileAudioTMDSVH 
        public string FileAudioTMDSVH { get; set; }
        //FileAudioTMDiTich 
        public string FileAudioTMDiTich { get; set; }
        //Writer 
        public string Writer { get; set; }
        //DonVi 
        public string DonVi { get; set; }
        //FromOuter 
        public int FromOuter { get; set; }
        //PostFace 
        public bool PostFace { get; set; }
        //AllowShare 
        public bool AllowShare { get; set; }
        //ImageDesc 
        public string ImageDesc { get; set; }
        //StatusType 
        public int StatusType { get; set; }
        //ScheduleDate 
        [CustomDisplayName("Title_BaiViet_ThoiHanDang")]
        public DateTime? ScheduleDate { get; set; }
        //IsSetAlarm 
        public bool IsSetAlarm { get; set; }
        //UniqueKey 
        public string UniqueKey { get; set; }
        //TheLoai_ID 
        public string TheLoai_ID { get; set; }
        public string TheLoai_Name { get; set; }
        //ImageFbUrl 
        public string ImageFbUrl { get; set; }
        //Infographic 
        public bool Infographic { get; set; }
        //ToiUuAnhDaiDien 
        public bool ToiUuAnhDaiDien { get; set; }
        //CatID 
        [CustomDisplayName("QuanTriTinBai_CatName")]
        public string CatID { get; set; }

        [CustomDisplayName("QuanTriTinBai_CatName")]
        public string CatName { get; set; }

        //Headline 
        [CustomRequired]
        [CustomDisplayName("Banner_Title")]
        public string Headline { get; set; }
        //Description 
        public string Description { get; set; }
        //ImageUrl 
        public string ImageUrl { get; set; }
        //Source 
        public string Source { get; set; }
        //AllowComment 
        public bool AllowComment { get; set; }
        //Published 
        public bool Published { get; set; }
        //CreatedDate 
        public DateTime? CreatedDate { get; set; }
        //CreateID 
        public int CreateID { get; set; }
        //ModifyDate 
        public DateTime? ModifyDate { get; set; }
        //ModifyID 
        public int ModifyID { get; set; }
        //TotalView 
        public int TotalView { get; set; }
        //Content 
        public string Content { get; set; }
        //KeyWords 
        public string KeyWords { get; set; }
        //StartDate 
        public DateTime StartDate { get; set; }
        //EndDate 
        public DateTime EndDate { get; set; }

        public string HeadlineKhongDau { get; set; }

        public string Tags { get; set; }

        public List<string> SelectedTagIds { get; set; }
        public List<QTTBMucLucModel> ListMucLucs { get; set; }
        public HttpPostedFileBase ImageFbFileBase { get; set; }
        public HttpPostedFileBase ImageFileBase { get; set; }

        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
        public List<QTTBTacGiaModel> ListTacGias { get; set; }
        public List<QTTBQuanLyTagModel> ListTags { get; set; }
        public List<TheLoaiTinBaiModel> ListTheLoaiTinBais { get; set; }

        public List<Cate_CapDiTichModel> ListCapDiTichs { get; set; }

        public List<Cate_LoaiHinhDiTichModel> ListLoaiDiTichs { get; set; }

        public List<Cate_DiaBanModel> ListDiaBans { get; set; }

        public HttpPostedFileBase FileDinhKem { get; set; }
        public string FileAttach { get; set; }
    }

    /// <summary>
    /// Model tìm kiếm bài viêt (Tin bài)
    /// </summary>
    public class DSVH_DiSanVanHoaSearchModel : BaseModel
    {
        public string CatID { get; set; }
        public string CapDiTich_ID { get; set; }
        public string DiaBan_ID { get; set; }
        public string LoaiDiTich_ID { get; set; }
        public List<Cate_CapDiTichModel> ListCapDiTichs { get; set; }
        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
        public List<Cate_DiaBanModel> ListDiaBans { get; set; }

        public List<Cate_LoaiHinhDiTichModel> ListLoaiDiTichs { get; set; }
        public string TieuDe { get; set; }
        public string TuKhoa { get; set; }
        public DateTime? FromNgayTao { get; set; }
        public DateTime? ToNgayTao { get; set; }
        public DateTime? FromNgayDang { get; set; }
        public DateTime? ToNgayDang { get; set; }
        public int TrangThai { get; set; } = -1;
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
    }

    public class DSVH_DiSanVanHoaByCapDiTichModel
    {
        public int ID { get; set; }
        public int CapDiTich_ID { get; set; }
        public string Headline { get; set; }
        public string HeadlineSub { get; set; }
        public string Description { get; set; }
        public string DescriptionSub { get; set; }
        public string ImageUrl { get; set; }
        public string TenCapDiTich { get; set; }
        public DateTime ScheduleDate { get; set; }
    }

    public class DSVH_DiSanVanHoaSearchAllModel
    {
        public int Nam { get; set; }
        public int DiaBan_ID { get; set; }
        public int CapDiTich_ID { get; set; }
        public int LoaiDiTich_ID { get; set; }
        public string TuKhoa { get; set; }
        public DateTime? DateStart { get; set; } = DateTime.Today;
        public DateTime? DateEnd { get; set; } = DateTime.Today;

        public List<Cate_DiaBanModel> ListDiaBans { get; set; }
        public List<Cate_LoaiHinhDiTichModel> ListLoaiHinhDiTichs { get; set; }
        public List<Cate_CapDiTichModel> ListCapDiTichs { get; set; }
    }

}