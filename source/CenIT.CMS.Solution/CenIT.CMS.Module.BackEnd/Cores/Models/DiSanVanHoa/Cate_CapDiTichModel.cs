using System.ComponentModel.DataAnnotations;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class Cate_CapDiTichModel : BaseModel
    {
        public int CapDiTich_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("TenCapDiTich_Label")]
        public string TenCapDiTich { get; set; }
        [CustomDisplayName("MaCapDiTich_Label")]
        public string MaCapDiTich { get; set; }
        [CustomDisplayName("ThuTuCapDiTich_Label")]
        [Range(1, int.MaxValue, ErrorMessage = "Thứ tự phải lớn hơn hoặc bằng 1")]
        public int ThuTu { get; set; }
        [CustomDisplayName("SuDungCapDiTich_Label")]
        public bool SuDung { get; set; }
    }
}
