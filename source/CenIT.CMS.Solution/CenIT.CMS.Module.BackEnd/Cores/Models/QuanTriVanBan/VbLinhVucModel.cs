using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan
{
    public class VbLinhVucModel
    {
        public int TheLoaiID { get; set; } // chính là LinhVucID

        [CustomDisplayName("LinhVuc_Label_Name")]
        [CustomRequired]
        public string Ten { get; set; }

        [CustomDisplayName("Menu_Label_Position")]
        [CustomRequired]
        public int ViTri { get; set; }

        public int? TotalRow { get; set; } = 0;
    }
}