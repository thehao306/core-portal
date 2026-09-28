using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao
{
    public class QLTBThongBaoModel : BaseModel
    {
        public int ThongBaoId { get; set; } = 0;
        [CustomRequired][CustomDisplayName("QLTBThongBao_Tieude")] public string TieuDe { get; set; }
        [CustomRequired][CustomDisplayName("QLTBThongBao_TrichDanThongBao")] public string TrichDan { get; set; }
        [CustomRequired][CustomDisplayName("Message_Label_Message")] public string NoiDung { get; set; }
        [CustomDisplayName("Button_Active")] public bool KichHoat { get; set; } = false;
        [CustomDisplayName("Title_BaiViet_NgayTao")] public DateTime NgayTao { get; set; }
        [CustomDisplayName("NgayCapNhat")] public DateTime NgayCapNhat { get; set; }
    }
}