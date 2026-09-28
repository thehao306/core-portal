using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class Cate_TinTaiChinhModel : BaseModel
    {
        public int TinTaiChinh_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("LoaiTaiChinh_Title")]
        public int LoaiTaiChinh_ID { get; set; }
        public string MaLoaiTaiChinh { get; set; }
        [CustomRequired]
        [CustomDisplayName("TinTaiChinh_TieuDe_Label")]
        public string TieuDe { get; set; }
        [CustomDisplayName("TinTaiChinh_TrichDan_Label")]
        public string TrichDan { get; set; }
        [CustomDisplayName("TinTaiChinh_Content_Label")]
        public string Content { get; set; }
        [CustomDisplayName("TinTaiChinh_TuKhoa_Label")]
        public string TuKhoa { get; set; }
        [CustomDisplayName("TinTaiChinh_FileOrLink_Label")]
        public int FileOrLink { get; set; }
        public HttpPostedFileBase FileDinhKem { get; set; }
        [CustomDisplayName("TinTaiChinh_UrlFileOrLink_Label")]
        public string UrlFileOrLink { get; set; }
        [CustomDisplayName("TinTaiChinh_HideFileOrLink_Label")]
        public bool HideFileOrLink { get; set; }
        public string TenLoaiTaiChinh { get; set; }
        public List<SelectListItem> ListLoaiTaiChinh { get; set; }
        [CustomRequired]
        [CustomDisplayName("HeadMenu_LanguageKey")]
        public string LanguageKey { get; set; } = "vi-VN";
        public DateTime NgayTao { get; set; }
        [CustomDisplayName("Title_BaiViet_ThoiHanDang")]
        public DateTime NgayCongKhai { get; set; }

        public string NguoiTao { get; set; }
    }
}
