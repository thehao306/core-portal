using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.XemLuotTruyCap
{
    public class LuotTruyCapModel:BaseModel
    {
        public int HienTai { get; set; }
        public int TrongNgay { get; set; }
        public int TrongThang { get; set; }
        public int TongCong { get; set; }
    }
}