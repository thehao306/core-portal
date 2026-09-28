using System;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class DSVH_CauHinhDangKyModel : BaseModel
    {
        public int CauHinh_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("CauHinhDangKy_NgayDangKy_Label")]
        public DateTime? NgayDangKy { get; set; }
        [CustomRequired]
        [CustomDisplayName("CauHinhDangKy_SoLuong_Label")]
        public int SoLuong { get; set; }
    }
}
