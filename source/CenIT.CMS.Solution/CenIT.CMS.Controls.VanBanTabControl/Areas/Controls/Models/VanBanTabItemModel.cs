using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using Newtonsoft.Json;

namespace CenIT.CMS.Controls.VanBanTabControl.Areas.Controls.Models
{
    [Serializable]
    public class VanBanTabItemModel
    {
        public int ChuyenMucID { get; set; } = 0;
        public string TenTabVN { get; set; } = "";
        public string TenTabEN { get; set; } = "";
        public bool IsShow { get; set; } = true;

        [JsonIgnore]
        public List<VbVanBanModel> ListVanBan { get; set; } = new List<VbVanBanModel>();
    }
}
