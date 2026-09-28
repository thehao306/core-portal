using System.Collections.Generic;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBTacGiaModel : BaseModel
    {
        public int? TacGia_ID { get; set; }

        [CustomRequired]
        [CustomDisplayName("TG_TacGia")]
        public string TenTacGia { get; set; }

        [CustomDisplayName("TG_ButDanh")]
        public string ButDanh { get; set; } = ""; // dùng làm [Huyện thành]

        [CustomDisplayName("TG_Phone")]
        public string Phone { get; set; } = "";

        [CustomDisplayName("TG_Email")]
        public string Email { get; set; } = "";

        [CustomDisplayName("TG_GhiChu")]
        public string GhiChu { get; set; } = "";  // dùng làm [Đơn vị cấp xã]

        public bool IsLock { get; set; } = false;
        public bool IsCalMoney { get; set; } = false;
        public new int? TotalRow { get; set; } = 0;
        public List<QTTBTacGiaGetMoneyModel> lst_TacGias = new List<QTTBTacGiaGetMoneyModel>();
    }

    public class QTTBTacGiaGetMoneyModel : BaseModel
    {

        public int TacGia_ID { get; set; }
        public string TenTacGia { get; set; }
    }
}