using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    /// <summary>
    /// Model tin bài
    /// </summary>
    public class QTTBNewsModel : BaseModel
    {
        public int ID { get; set; } = 0;
        [CustomDisplayName("Title_ChuyenMuc")]
        [CustomRequired]
        public string CatID { get; set; } = "";
        public string LinkAudioTTS { get; set; }
        public string CatName { get; set; }
        [CustomDisplayName("Title_BaiViet_Tieude")]
        [CustomRequired]
        public string Headline { get; set; } = "";
        public string HeadlineSub { get; set; }
        public string HeadlineKhongDau { get; set; }
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string NameImage { get; set; } = "";
        public HttpPostedFileBase ImageFileBase { get; set; }
        public string ImageFbUrl { get; set; } = "";
        public HttpPostedFileBase ImageFbFileBase { get; set; }
        public string Source { get; set; }
        public bool AllowComment { get; set; }
        public bool Published { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int? CreateID { get; set; }
        public DateTime? ModifyDate { get; set; }
        public int ModifyID { get; set; }
        public int TotalView { get; set; }
        public string Content { get; set; }
        public string KeyWords { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Feature { get; set; } = 0;

        [CustomDisplayName("TG_TacGia")]
        [CustomRequired]
        public string Writer { get; set; } // đã bao gồm đơn vị công tác 

        public string DonVi { get; set; } // chỉ dùng khi không có tác giả

        [Range(0, 1000)]
        [CustomDisplayName("QuanTriTinBai_HeSoNhuanBut")]
        [CustomRequired]
        public int FromOuter { get; set; } = 100; // dùng làm [Hệ số nhuận bút] (đơn vị phần trăm)

        public bool PostFace { get; set; }
        public bool AllowShare { get; set; } = false;
        public string ImageDesc { get; set; }
        public int StatusType { get; set; }
        [CustomDisplayName("Title_BaiViet_ThoiHanDang")]
        public DateTime? ScheduleDate { get; set; }
        public bool IsSetAlarm { get; set; } = false;
        public string UniqueKey { get; set; }

        [CustomDisplayName("TheLoaiTinBai")]
        [CustomRequired]
        public string TheLoai_ID { get; set; }
        public string TheLoai_Name { get; set; }
        public new int? TotalRow { get; set; } = 0;
        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
        public List<QTTBTacGiaModel> ListTacGias { get; set; }
        public List<QTTBQuanLyTagModel> ListTags { get; set; }
        public List<TagsType> ListTagSelected { get; set; }
        public List<TheLoaiTinBaiModel> ListTheLoaiTinBais { get; set; }
                public List<string> SelectedTagIds { get; set; }
        public List<string> SelectedCatIds { get; set; } = new List<string>();
        public string CatIDsCsv { get; set; } = "";
        public List<string> SelectedTheLoaiIds { get; set; } = new List<string>();
        public string TheLoaiIDsCsv { get; set; } = "";
        public string PortalIDsCsv { get; set; } = "0";
        public string PortalNames { get; set; } = "";
        public int MultiPortal_ScopeMode { get; set; } = 1;
        public string MultiPortal_PortalIds { get; set; } = "0";
        public List<QTTBMucLucModel> ListMucLucs { get; set; }
        public string Tags { get; set; }
        // dung de lay du lieu tu trng bao khanh hoa
        //[CustomDisplayName("Doc_Label_Path")]
        //public string urlBaoKhanhHoa { get; set; } = string.Empty; // URL để lấy tin bài

        public List<QTTBNewsModel> ListRelatedArticles { get; set; }
        public List<QTTBNewsModel> ListTinCuHons { get; set; }
        public int SoLuotDanhGia { get; set; }// = 0;
        public int TongDiem { get; set; }// = 0;
        public float DiemTrungBinh { get; set; }// = 0;

        // link đến chi tiết bài viết
        private string _DetailLink = "";
        public string FromTable { get; set; } //tinbai/tintaichinh/disanvanhoa
        public string DetailLink
        {
            get
            {
                if (_DetailLink == null || _DetailLink.Trim() == "")
                {
                    var culture = Thread.CurrentThread.CurrentCulture.Name.ToLower();
                    if (FromTable == "disanvanhoa")
                    {
                        _DetailLink = $"{culture}/disan-vanhoa/disanvanhoa/" + EString.ConvertToUnSign(this.Headline.Replace(" ", "-")) + "-" + this.ID;
                    }
                    else if (FromTable == "tintaichinh")
                    {
                        _DetailLink = $"{culture}/tin-tai-chinh/tintaichinh/" + EString.ConvertToUnSign(this.Headline.Replace(" ", "-")) + "-" + this.ID;
                    }
                    else
                    {
                        _DetailLink = $"{culture}/tin-bai/" + this.CatID + "/" + EString.ConvertToUnSign(this.Headline.Replace(" ", "-")) + "-" + this.ID;
                    }

                    _DetailLink = _DetailLink.Replace("\\", "").Replace("\"", "");
                }
                return _DetailLink;
            }
            set
            {
                _DetailLink = value;
            }
        }
        public bool Infographic { get; set; } = false;
        public bool ToiUuAnhDaiDien { get; set; } = true;

        public int NewsType { get; set; }
        public string DescriptionSub { get; set; }

        [CustomDisplayName("HeadMenu_LanguageKey")]
        public string LanguageKey { get; set; } = "vi-VN";

        public string FileDinhKem_Extensions { get; set; } = ".pdf, .doc, .docx"; 
        public HttpPostedFileBase FileDinhKem { get; set; }
        public string FileAttach { get; set; }

    }

    public class YearNewsModel : BaseModel
    {
        public int Year { get; set; }
        public int Total { get; set; }
    }

    /// <summary>
    /// Model tìm kiếm bài viêt (Tin bài)
    /// </summary>
    public class QTTBNewsSearchMdoel : BaseModel
    {
        public string CatID { get; set; }
        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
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
            new SelectListItem { Text = "Tiếng Việt", Value = "vi-vn" },
            new SelectListItem { Text = "Tiếng Anh", Value = "en-us" }
        };

        public int NewsType { get; set; }
        public List<SelectListItem> ListNewsType { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem { Text = "Tin tức", Value = "0" },
            new SelectListItem { Text = "Tin tuyên truyền quảng bá", Value = "1" },
            new SelectListItem { Text = "Tin thông báo", Value = "2" }
        };
    }

    public class QTTBTinBaiMoiByCatModel
    {
        public int ID { get; set; }
        public string CatID { get; set; }
        public string Headline { get; set; }
        public string HeadlineSub { get; set; }
        public string Description { get; set; }
        public string DescriptionSub { get; set; }
        public string ImageUrl { get; set; }
        public string CatName { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string LanguageKey { get; set; } = "vi-VN";
    }

    public class QTTBLayTinBaiMdoel
    {
        [CustomRequired]
        public string PhuongThucLayTinBai { get; set; }
        public List<string> PhuongThucLayTinBais { get; set; }
        public string urlTinBai { get; set; }
        [CustomRequired]
        public string fileName { get; set; }
    }

    public class TextToSpeechModel
    {
        public string async { get; set; }
    }

    public class ArticleModel
    {
        public int ID { get; set; } = 0;
        public string CatID { get; set; } = "";
        public string LinkAudioTTS { get; set; }
        public string CatName { get; set; }
        public string CatTitle { get; set; } = "";
        public string Headline { get; set; } = "";
        public string HeadlineSub { get; set; }
        public string HeadlineKhongDau { get; set; }
        public string Description { get; set; } = "";
        public string LoaiDiSanVH_IDs { get; set; }
        public string TenLoaiDiSanVH { get; set; }
        public int CapDiTich_ID { get; set; }
        public string TenCapDiTich { get; set; }
        public int DiaBan_ID { get; set; }
        public string DiaBan_IDs { get; set; }
        public string TenDiaBan { get; set; }
        public string BreadCumUrl { get; set; }
        public string ImageUrl { get; set; } = "";
        public string NameImage { get; set; } = "";
        public HttpPostedFileBase ImageFileBase { get; set; }
        public string ImageFbUrl { get; set; } = "";
        public HttpPostedFileBase ImageFbFileBase { get; set; }
        public string Source { get; set; }
        public bool AllowComment { get; set; }
        public bool Published { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int? CreateID { get; set; }
        public DateTime? ModifyDate { get; set; }
        public int ModifyID { get; set; }
        public int TotalView { get; set; }
        public string Content { get; set; }
        public string KeyWords { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Feature { get; set; } = 0;
        public string Writer { get; set; }
        public string DonVi { get; set; }
        public int FromOuter { get; set; } = 100; // dùng làm [Hệ số nhuận bút] (đơn vị phần trăm)
        public bool PostFace { get; set; }
        public bool AllowShare { get; set; } = false;
        public string ImageDesc { get; set; }
        public int StatusType { get; set; }
        [CustomDisplayName("Title_BaiViet_ThoiHanDang")]
        public DateTime? ScheduleDate { get; set; }
        public bool IsSetAlarm { get; set; } = false;
        public string UniqueKey { get; set; }

        [CustomDisplayName("TheLoaiTinBai_Title")]
        [CustomRequired]
        public string TheLoai_ID { get; set; }
        public string TheLoai_Name { get; set; }
        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
        public List<QTTBTacGiaModel> ListTacGias { get; set; }
        public List<QTTBQuanLyTagModel> ListTags { get; set; }
        public List<TagsType> ListTagSelected { get; set; }
        public List<TheLoaiTinBaiModel> ListTheLoaiTinBais { get; set; }
                public List<string> SelectedTagIds { get; set; }
        public List<string> SelectedCatIds { get; set; } = new List<string>();
        public string CatIDsCsv { get; set; } = "";
        public List<string> SelectedTheLoaiIds { get; set; } = new List<string>();
        public string TheLoaiIDsCsv { get; set; } = "";
        public string PortalIDsCsv { get; set; } = "0";
        public string PortalNames { get; set; } = "";
        public int MultiPortal_ScopeMode { get; set; } = 1;
        public string MultiPortal_PortalIds { get; set; } = "0";
        public List<QTTBMucLucModel> ListMucLucs { get; set; }
        public string Tags { get; set; }
        public List<QTTBNewsModel> ListRelatedArticles { get; set; }
        public List<QTTBNewsModel> ListTinCuHons { get; set; }
        public int SoLuotDanhGia { get; set; }// = 0;
        public int TongDiem { get; set; }// = 0;
        public float DiemTrungBinh { get; set; }// = 0;

        // link đến chi tiết bài viết
        private string _DetailLink = "";
        public string DetailLink
        {
            get
            {
                if (_DetailLink == null || _DetailLink.Trim() == "")
                {
                    //_DetailLink = "/tin-bai/" + this.CatID + "/" + EString.ConvertToUnSign(this.Headline.Replace(" ", "-")) + "-" + this.ID;
                    var culture = Thread.CurrentThread.CurrentCulture.Name.ToLower();
                    _DetailLink = $"{culture}/tin-bai/" + this.CatID + "/" + EString.ConvertToUnSign(this.Headline.Replace(" ", "-")) + "-" + this.ID;
                    _DetailLink = _DetailLink.Replace("\\", "").Replace("\"", "");
                }
                return _DetailLink;
            }
            set
            {
                _DetailLink = value;
            }
        }
        public bool Infographic { get; set; } = false;
        public bool ToiUuAnhDaiDien { get; set; } = true;

        public string FileAttach { get; set; }
        public string FileAudioTMDiTich { get; set; }
        public string FileAudioTMDSVH { get; set; }

        public int? Album_ID { get; set; }
        public string AlbumImagesXml { get; set; }

        public List<ImageSlideItem> AlbumImages
        {
            get
            {
                var list = new List<ImageSlideItem>();
                if (string.IsNullOrEmpty(AlbumImagesXml)) return list;

                try
                {
                    // Parse XML string
                    XDocument doc = XDocument.Parse(AlbumImagesXml);
                    list = doc.Descendants("Image")
                              .Select(x => new ImageSlideItem
                              {
                                  ID = int.Parse(x.Element("ID")?.Value ?? "0"),
                                  Url = x.Element("Url")?.Value ?? "",
                                  Caption = x.Element("Caption")?.Value ?? ""
                              }).ToList();
                }
                catch { }

                return list;
            }
        }
    }

    public class ImageSlideItem
    {
        public int ID { get; set; }
        public string Url { get; set; }
        public string Caption { get; set; }
    }
}