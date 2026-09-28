using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.InNo
{
    public class INNO_DangKyDuAnModel : BaseModel
    {
        public int DangKyDuAn_ID { get; set; }
       // [CustomRequired]
        //[CustomDisplayName("DangKyDuAn_TenDuAn_Label")]
        public string TenDuAn { get; set; }
        //[CustomRequired]
        //[CustomDisplayName("DangKyDuAn_TenNguoiDangKy_Label")]
        public string TenNguoiDangKy { get; set; }
        //[CustomRequired]

        //[CustomDisplayName("DangKyDuAn_SoDienThoai_Label")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải đủ 10 số")]
        public string SdtNguoiDangKy { get; set; }
        
        public DateTime NgayTao { get; set; }

      //  [CustomRequired]
        [DataType(DataType.EmailAddress)]
        //[CustomDisplayName("DangKyDuAn_Email_Label")]
        public string Email { get; set; }
        
        //[CustomDisplayName("DangKyDuAn_NgayHen_Label")]
        public DateTime? NgayHen { get; set; }

        public string NoiDungDinhHuong { get; set; }

        public string NguoiTao { get; set; }

        public string CaptchaInputText { get; set; }
        
        public string title { get; set; }
        public string HostUrl { get; set; }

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
