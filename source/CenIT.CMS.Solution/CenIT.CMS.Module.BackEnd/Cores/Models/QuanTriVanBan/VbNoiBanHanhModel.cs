using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan
{
    public class VbNoiBanHanhModel //: BaseModel
    {
        public int ID { get; set; }

        [CustomDisplayName("NoiBanHanh_Label_Name")]
        [CustomRequired]
        public string Ten { get; set; }

        [CustomDisplayName("Menu_Label_Position")]
        [CustomRequired]
        public int ViTri { get; set; }

        public int? TotalRow { get; set; } = 0;
    }
}