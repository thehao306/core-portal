using System.ComponentModel.DataAnnotations;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class Cate_LoaiTaiChinhModel : BaseModel
    {
        public int LoaiTaiChinh_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("MaLoaiTaiChinh_Label")]
        public string MaLoaiTaiChinh { get; set; }
        [CustomRequired]
        [CustomDisplayName("TenLoaiTaiChinh_Label")]
        public string TenLoaiTaiChinh { get; set; }
        [CustomDisplayName("ThuTuLoaiTaiChinh_Label")]
        [Range(1, int.MaxValue, ErrorMessage = "Thứ tự phải lớn hơn hoặc bằng 1")]
        public int ThuTu { get; set; }
        [CustomDisplayName("HienThiLoaiTaiChinh_Label")]
        public bool HienThi { get; set; }
    }
}
