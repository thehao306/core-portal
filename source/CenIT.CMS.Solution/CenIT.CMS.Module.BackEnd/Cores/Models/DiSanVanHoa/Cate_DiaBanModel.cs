using TSFramework.App.Attributes;
using TSFramework.App.Models;


namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class Cate_DiaBanModel : BaseModel
    {
        public int DiaBan_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("TenDiaBan_Label")]
        public string TenDiaBan { get; set; }
        [CustomDisplayName("MaDiaBan_Label")]
        public string MaDiaBan { get; set; }
        [CustomDisplayName("HienThiDiaBan_Label")]
        public bool HienThi { get; set; }
    }
}
