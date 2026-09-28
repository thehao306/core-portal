using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai
{
    public class TheLoaiTinBaiModel: BaseModel
    {
        public int TheLoai_ID { get; set; }
        [CustomDisplayName("TheLoaiTinBai_Label_Code")]
        [CustomRequired]
        public string KyHieu { get; set; }
        [CustomDisplayName("TheLoaiTinBai_Label_Money")]
        [CustomRequired]
        public double? NhuanBut { get; set; }
        [CustomDisplayName("TheLoaiTinBai_Label_DateStart")]
        public DateTime? NgayApDung { get; set; } = DateTime.Now;
        [CustomDisplayName("TheLoaiTinBai_Label_Name")]
        [CustomRequired]
        public string TenTheLoai { get; set; }
        public string NguoiTao { get; set; }
        public DateTime? NgayTao { get; set; }
        public string NguoiCapNhat { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}