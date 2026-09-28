using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan
{
    // sql-table: VB_FileUploads
    public class VbFileUploadModel : BaseModel
    {
        public int FileID { get; set; }

        [CustomDisplayName("TenFile")]
        [CustomRequired]
        public string Ten { get; set; }

        public byte[] NoiDung { get; set; }

        public string KieuFile { get; set; }
        public string NoiDungBase64 { get; set; }

        public int VBID { get; set; }
    }
}