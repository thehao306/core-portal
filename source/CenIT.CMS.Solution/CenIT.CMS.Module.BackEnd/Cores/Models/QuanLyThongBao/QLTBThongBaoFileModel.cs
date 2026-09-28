using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao
{
    public class QLTBThongBaoFileModel : BaseModel
    {
        public int FileId { get; set; }
        public string TenFile { get; set; }
        public byte[] NoiDung { get; set; }
        public string KieuFile { get; set; }
        public int ThongBaoId { get; set; }
    }
    public class QLTBThongBaoFile_UploadModel
    {
        public int ThongBaoId { get; set; }
        public string UploadExtensions { get; set; } = ".pdf,.txt,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.zip,.rar,.jpg,.jpeg,.png,.gif,.mp3,.mp4";
        public List<QLTBThongBaoFileModel> ListFileUploads { get; set; } = new List<QLTBThongBaoFileModel>();
    }
}