using System;

namespace CenIT.CMS.Controls.VanBanTraCuuControl.Areas.Controls.Models
{
    [Serializable]
    public class VanBanTraCuuItemModel
    {
        public string TenTabVN { get; set; } = "";
        public string TenTabEN { get; set; } = "";
        public string LoaiVanBanID { get; set; } = "0";
        public string Url { get; set; } = "";
    }
}