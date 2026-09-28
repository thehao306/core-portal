using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class DSVH_DangKyThamQuanModel : BaseModel
    {
        public int DangKyThamQuan_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("DangKyThamQuan_TenTruong_Label")]
        public string TenTruong { get; set; }
        [CustomRequired]
        [CustomDisplayName("DangKyThamQuan_TenNguoiLienHe_Label")]
        public string TenNguoiLienHe { get; set; }
        [CustomRequired]

        [CustomDisplayName("DangKyThamQuan_SoDienThoai_Label")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải đủ 10 số")]
        public string SdtNguoiLienHe { get; set; }
        [CustomRequired]
        [CustomDisplayName("DangKyThamQuan_SoLuong_Label")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int SoLuong { get; set; }
        public HttpPostedFileBase FileCongVan { get; set; }
        [CustomDisplayName("DangKyThamQuan_UrlCongVan_Label")]
        public string UrlCongVan { get; set; }
        public DateTime NgayTao { get; set; }
        [CustomRequired]
        [CustomDisplayName("DangKyThamQuan_NgayDangKy_Label")]
        public DateTime? NgayDangKy { get; set; }
        [CustomRequired]
        [CustomDisplayName("DangKyThamQuan_ThoiGian_Label")]
        public string ThoiGian {  get; set; }
        [CustomRequired]
        [CustomDisplayName("DangKyThamQuan_DiaDiemThamQuan_Label")]
        public string DiemThamQuanIDs { get; set; }
        public string DiaDiemThamQuanTexts { get; set; }
        public string NguoiTao { get; set; }
        public bool DaDuyet { get; set; }
        [CustomDisplayName("DangKyThamQuan_DangKyThuyetMinh_Label")]
        public bool DangKyThuyetMinh {  get; set; }
        public string CaptchaInputText { get; set; }
        public string title { get; set; }
        public string HostUrl { get; set; }
        public int SoLuongDaDangKy {  set; get; }
        public int SoLuongChoPhepDangKy { set; get; } = int.Parse(ConfigurationManager.AppSettings["Maximum_Approved_Per_Day"] ?? "200");
        public int SoNgayChoPhepDangKyTruoc { set; get; } = int.Parse(ConfigurationManager.AppSettings["SoNgayChoPhepDangKyTruoc"] ?? "15");
        public List<DiaDiemThamQuanModel> diaDiemThamQuanModels { get; set; } = new List<DiaDiemThamQuanModel>();

    }

    public class SearchDangKyThamQuanModel
    {
        public string TuKhoa { get; set; }

        public string Status { get; set; }

        public List<SelectListItem> lstStatus { get; set; } = new List<SelectListItem>()
        {
             new SelectListItem
            {
                Text = "Đã duyệt",
                Value = "1"
            },
                new SelectListItem
            {
                Text = "Chưa duyệt",
                Value = "0"
            }
        };

    }

    public class DiaDiemThamQuanModel
    {
        public int ID { get; set; }
        
        public string Ten { get; set; }
    }
}
