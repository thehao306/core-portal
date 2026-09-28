using System.ComponentModel.DataAnnotations;
using TSFramework.App.Attributes;
using TSFramework.App.Models;


namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class Cate_LoaiHinhDiTichModel : BaseModel
    {
        public int LoaiDiSanVH_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("TenLoaiHinhDiTich_Label")]
        public string TenLoaiDiSanVH { get; set; }

        [CustomDisplayName("MaLoaiHinhDiTich_Label")]
        public string MaLoaiDiSanVH { get; set; }

        [CustomDisplayName("ThuTuLoaiHinhDiTich_Label")]
        [Range(1, int.MaxValue, ErrorMessage = "Thứ tự phải lớn hơn hoặc bằng 1")]
        public int ThuTu { get; set; }

        [CustomDisplayName("SuDungLoaiHinhDiTich_Label")]
        public bool SuDung { get; set; }
    }
}
